using System.Collections;
using System.Collections.Generic;
using CMP.Scripts.AiStates;
using CMP.Scripts.Helper;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CMP.Scripts
{
    public enum GameMode
    {
        Scatter,
        Chase,
        GameOver,
        LevelCompleted,
    }

    public class GameManager : MonoBehaviour
    {
        // Static, so it survives reloading the scene.
        private static bool _isRestarting;

        private Pacman _pacman;
        private InputManager _inputManager;
        private GameHud _gameHud;
        private readonly List<Ghost> _ghosts = new();
        private readonly Dictionary<Vector2Int, GameObject> _coins = new();

        public GameMode GameMode { get; private set; } = GameMode.Scatter;

        private void Start()
        {
            var gridData = AssetDatabase.Instance.Levels[LevelProgress.CurrentLevel - 1];
            _pacman = Instantiate(AssetDatabase.Instance.PacmanPrefab);
            _inputManager = Instantiate(AssetDatabase.Instance.InputManagerPrefab);
            _pacman.Initialize(gridData, _inputManager);
            _gameHud = Instantiate(AssetDatabase.Instance.GameHudPrefab);
            CreateCoins(gridData);
            CreateGhosts(gridData);
            CreateMap(gridData);
            CreateBackground(gridData);
            AdjustCamera(gridData);
            StartCoroutine(StartLevel());
        }

        private IEnumerator StartLevel()
        {
            if (!_isRestarting)
            {
                // Everyone waits until the opening music has finished.
                var openingMusic = AudioManager.Instance.BeforeLevelStartMusic;
                SetCharactersEnabled(false);
                AudioManager.Instance.PlayMusic(openingMusic, false);
                yield return new WaitForSecondsRealtime(openingMusic.length);
            }

            _isRestarting = false;
            _gameHud.ReadyText.enabled = false;
            SetCharactersEnabled(true);
            AudioManager.Instance.PlayMusic(AudioManager.Instance.LevelMusics[LevelProgress.CurrentLevel - 1]);
        }

        private void SetCharactersEnabled(bool isEnabled)
        {
            _pacman.enabled = isEnabled;
            foreach (var ghost in _ghosts)
            {
                ghost.enabled = isEnabled;
            }
        }

        private void Update()
        {
            if (GameMode is GameMode.GameOver or GameMode.LevelCompleted)
            {
                return;
            }

            EatCoin();
            if (_coins.Count == 0)
            {
                CompleteLevel();
            }
            else if (IsPacmanCaught())
            {
                EndGame();
            }
        }

        public static void Restart()
        {
            _isRestarting = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public static void OpenLevel(int level)
        {
            LevelProgress.CurrentLevel = level;
            ScreenFader.Instance.LoadScene(GameSettings.GameplaySceneName);
        }

        public static void OpenMainMenu()
        {
            SceneManager.LoadScene(GameSettings.MainMenuSceneName);
        }

        public static void Quit()
        {
#if UNITY_EDITOR
            // Application.Quit does nothing in the Editor.
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void StartChase()
        {
            if (GameMode != GameMode.Scatter)
            {
                return;
            }

            GameMode = GameMode.Chase;
            AudioManager.Instance.PlayMusic(AudioManager.Instance.ChaseMusic);
        }

        private void EatCoin()
        {
            if (_coins.Remove(_pacman.CurrentCell, out var coin))
            {
                Destroy(coin);
            }
        }

        private bool IsPacmanCaught()
        {
            foreach (var ghost in _ghosts)
            {
                var distance = Vector2.Distance(ghost.transform.position, _pacman.transform.position);
                if (distance < GameSettings.CatchDistance)
                {
                    return true;
                }
            }

            return false;
        }

        private void EndGame()
        {
            GameMode = GameMode.GameOver;
            SetCharactersEnabled(false);
            _pacman.Fail();
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySfx(AudioManager.Instance.DeathSfx);
            Invoke(nameof(ShowGameOverScreen), GameSettings.GameOverScreenDelay);
        }

        private void CompleteLevel()
        {
            GameMode = GameMode.LevelCompleted;
            SetCharactersEnabled(false);
            LevelProgress.CompleteCurrentLevel();

            // These would be drawn over the confetti.
            _gameHud.gameObject.SetActive(false);
            _inputManager.gameObject.SetActive(false);
            Instantiate(AssetDatabase.Instance.ConfettiPrefab);

            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySfx(AudioManager.Instance.LevelCompletedSfx);
            Invoke(nameof(ShowLevelCompletedScreen), GameSettings.LevelCompletedScreenDelay);
        }

        private void ShowLevelCompletedScreen()
        {
            Instantiate(AssetDatabase.Instance.LevelCompletedScreenPrefab);
        }

        private void ShowGameOverScreen()
        {
            Instantiate(AssetDatabase.Instance.GameOverScreenPrefab);
        }

        private void CreateCoins(GridData gridData)
        {
            var parent = new GameObject("Coins").transform;
            foreach (var cell in gridData.GetReachableCells(_pacman.CurrentCell))
            {
                var coin = Instantiate(AssetDatabase.Instance.CoinPrefab, (Vector2)cell, Quaternion.identity, parent);
                _coins.Add(cell, coin);
            }
        }

        private void CreateGhosts(GridData gridData)
        {
            var spawnCells = gridData.GetCoordsOfCellType(CellType.AiSpawnZone);
            for (var i = 0; i < GameSettings.AiCharacterCount; i++)
            {
                var ghost = Instantiate(AssetDatabase.Instance.Ghost);
                var blackboard = new GhostBlackboard
                {
                    Ghost = ghost,
                    Pacman = _pacman,
                    GridData = gridData,
                    GameManager = this,
                    JoinDelay = GameSettings.AiJoinDelays[i],
                };

                // Ghosts share cells if there are more of them than spawn cells.
                ghost.Initialize(blackboard, spawnCells[i % spawnCells.Count]);
                _ghosts.Add(ghost);
            }
        }

        private void CreateBackground(GridData gridData)
        {
            var brightness = AssetDatabase.Instance.MapVisualSettings.backgroundImageBrightness;
            Instantiate(AssetDatabase.Instance.LevelBackgroundPrefab).Initialize(gridData.BackgroundImage, brightness);
        }

        private void CreateMap(GridData gridData)
        {
            var targetTexture = MapTextureGenerator.Generate(gridData, AssetDatabase.Instance.MapVisualSettings);
            var textureObject = new GameObject("MapTexture");
            textureObject.transform.position = new Vector3(-0.5f, -0.5f, 0f);
            var targetSprite = Sprite.Create(targetTexture, new Rect(0f, 0f, targetTexture.width, targetTexture.height),
                Vector2.zero,AssetDatabase.Instance.MapVisualSettings.pixelsPerCell);
            var spriteRenderer = textureObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = targetSprite;
            spriteRenderer.sortingOrder = -2;
        }
        
        private void AdjustCamera(GridData gridData)
        {
            var mainCamera = Camera.main;
            mainCamera.orthographicSize = gridData.Height + GameSettings.CameraPadding;
            mainCamera.transform.position = new Vector3(gridData.Width / 2f - 0.5f, GameSettings.CameraVerticalOffset, -10f);
        }
    }
}