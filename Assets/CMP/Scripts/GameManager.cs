using System.Collections;
using System.Collections.Generic;
using CMP.Scripts.AiStates;
using UnityEngine;

namespace CMP.Scripts
{
    public enum GameMode
    {
        Scatter,
        Chase,
        GameOver,
        LevelCompleted,
    }

    // Creates the current level and applies the rules: eating coins, being caught, winning and losing.
    public class GameManager : MonoBehaviour
    {
        private Pacman _pacman;
        private InputManager _inputManager;
        private GameHud _gameHud;
        private readonly List<Ghost> _ghosts = new();
        private readonly Dictionary<Vector2Int, GameObject> _coins = new();
        private float _lastSeenTime;

        public GameMode GameMode { get; private set; } = GameMode.Scatter;

        private void Start()
        {
            var assets = AssetDatabase.Instance;
            var gridData = assets.LoadLevel(LevelProgress.CurrentLevel);
            LevelView.Create(gridData);

            _inputManager = Instantiate(assets.InputManagerPrefab);
            _gameHud = Instantiate(assets.GameHudPrefab);
            _pacman = Instantiate(assets.PacmanPrefab);
            _pacman.Initialize(gridData, _inputManager);
            CreateCoins(gridData);
            CreateGhosts(gridData);

            StartCoroutine(StartLevel());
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
                LoseLevel();
            }
            else if (GameMode == GameMode.Chase && Time.time - _lastSeenTime >= GameSettings.ChaseGiveUpTime)
            {
                StopChase();
            }
        }

        // Called by any ghost that sees Pacman, on every frame that it does.
        public void ReportPacmanSeen()
        {
            _lastSeenTime = Time.time;
            if (GameMode == GameMode.Scatter)
            {
                GameMode = GameMode.Chase;
                AudioManager.Instance.PlayMusic(AudioManager.Instance.ChaseMusic);
            }
        }

        private void StopChase()
        {
            GameMode = GameMode.Scatter;
            PlayLevelMusic();
        }

        private static void PlayLevelMusic()
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.LevelMusics[LevelProgress.CurrentLevel - 1]);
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

        private IEnumerator StartLevel()
        {
            var audioManager = AudioManager.Instance;
            if (!Navigation.IsRestart)
            {
                // Everyone waits until the opening music has finished.
                SetCharactersEnabled(false);
                audioManager.PlayMusic(audioManager.BeforeLevelStartMusic, false);
                yield return new WaitForSecondsRealtime(audioManager.BeforeLevelStartMusic.length);
            }

            _gameHud.ReadyText.enabled = false;
            SetCharactersEnabled(true);
            PlayLevelMusic();
        }

        private void SetCharactersEnabled(bool isEnabled)
        {
            _pacman.enabled = isEnabled;
            foreach (var ghost in _ghosts)
            {
                ghost.enabled = isEnabled;
            }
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

        private void LoseLevel()
        {
            EndLevel(GameMode.GameOver, AudioManager.Instance.DeathSfx);
            _pacman.Vanish();
            StartCoroutine(ShowScreen(AssetDatabase.Instance.GameOverScreenPrefab, GameSettings.GameOverScreenDelay));
        }

        private void CompleteLevel()
        {
            EndLevel(GameMode.LevelCompleted, AudioManager.Instance.LevelCompletedSfx);
            LevelProgress.CompleteCurrentLevel();

            // These would be drawn over the confetti.
            _gameHud.gameObject.SetActive(false);
            _inputManager.gameObject.SetActive(false);
            Instantiate(AssetDatabase.Instance.ConfettiPrefab);
            StartCoroutine(ShowScreen(AssetDatabase.Instance.LevelCompletedScreenPrefab,
                GameSettings.LevelCompletedScreenDelay));
        }

        private void EndLevel(GameMode result, AudioClip sound)
        {
            GameMode = result;
            SetCharactersEnabled(false);
            AudioManager.Instance.StopMusic();
            AudioManager.Instance.PlaySfx(sound);
        }

        private static IEnumerator ShowScreen(MonoBehaviour screenPrefab, float delay)
        {
            yield return new WaitForSeconds(delay);
            Instantiate(screenPrefab);
        }
    }
}
