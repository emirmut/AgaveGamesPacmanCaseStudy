using UnityEngine;

namespace CMP.Scripts
{
    public class AssetDatabase
    {
        public static readonly AssetDatabase Instance = new();

        public Pacman PacmanPrefab = Resources.Load<Pacman>("Pacman");
        public InputManager InputManagerPrefab = Resources.Load<InputManager>("InputManager");
        public AudioManager AudioManagerPrefab = Resources.Load<AudioManager>("AudioManager");
        public ScreenFader ScreenFaderPrefab = Resources.Load<ScreenFader>("ScreenFader");
        public SettingsScreen SettingsScreenPrefab = Resources.Load<SettingsScreen>("SettingsScreen");
        public GameHud GameHudPrefab = Resources.Load<GameHud>("GameHud");
        public GameOverScreen GameOverScreenPrefab = Resources.Load<GameOverScreen>("GameOverScreen");
        public LevelCompletedScreen LevelCompletedScreenPrefab = Resources.Load<LevelCompletedScreen>("LevelCompletedScreen");
        public LevelSelectScreen LevelSelectScreenPrefab = Resources.Load<LevelSelectScreen>("LevelSelectScreen");
        public LevelBackground LevelBackgroundPrefab = Resources.Load<LevelBackground>("LevelBackground");
        public GameObject ConfettiPrefab = Resources.Load<GameObject>("Confetti");
        public GameObject CoinPrefab = Resources.Load<GameObject>("Coin");
        public Ghost Ghost = Resources.Load<Ghost>("Ghost");
        public MapVisualSettings MapVisualSettings = Resources.Load<MapVisualSettings>("MapVisualSettings");

        // Loaded when needed, so only one level's background image is in memory.
        public GridData LoadLevel(int level)
        {
            return Resources.Load<GridData>($"Levels/Level{level}");
        }
    }
}