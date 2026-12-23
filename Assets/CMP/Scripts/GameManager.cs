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
    }

    // Creates the level and applies the rules: starting the chase, being caught and losing.
    public class GameManager : MonoBehaviour
    {
        private Pacman _pacman;
        private readonly List<Ghost> _ghosts = new();

        public GameMode GameMode { get; private set; } = GameMode.Scatter;

        private void Start()
        {
            var assets = AssetDatabase.Instance;
            LevelView.Create(assets.GridData);

            var inputManager = Instantiate(assets.InputManagerPrefab);
            _pacman = Instantiate(assets.PacmanPrefab);
            _pacman.Initialize(assets.GridData, inputManager);
            CreateGhosts(assets.GridData);
        }

        private void Update()
        {
            if (GameMode != GameMode.GameOver && IsPacmanCaught())
            {
                EndGame();
            }
        }

        public void StartChase()
        {
            GameMode = GameMode.Chase;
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
            _pacman.Fail();
            foreach (var ghost in _ghosts)
            {
                ghost.enabled = false;
            }

            Invoke(nameof(ShowGameOverScreen), GameSettings.GameOverScreenDelay);
        }

        private void ShowGameOverScreen()
        {
            Instantiate(AssetDatabase.Instance.GameOverScreenPrefab);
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
    }
}