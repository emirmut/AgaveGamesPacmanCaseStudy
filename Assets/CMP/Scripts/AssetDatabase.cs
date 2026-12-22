using UnityEngine;

namespace CMP.Scripts
{
    public class AssetDatabase
    {
        public static AssetDatabase Instance = new();

        public Pacman PacmanPrefab = Resources.Load<Pacman>("Pacman");
        public InputManager InputManagerPrefab = Resources.Load<InputManager>("InputManager");
        public AudioManager AudioManagerPrefab = Resources.Load<AudioManager>("AudioManager");
        public SettingsScreen SettingsScreenPrefab = Resources.Load<SettingsScreen>("SettingsScreen");
        public GameHud GameHudPrefab = Resources.Load<GameHud>("GameHud");
        public GameOverScreen GameOverScreenPrefab = Resources.Load<GameOverScreen>("GameOverScreen");
        public GridData GridData = Resources.Load<GridData>("GridData");
        public Ghost Ghost = Resources.Load<Ghost>("Ghost");
        public MapVisualSettings MapVisualSettings = Resources.Load<MapVisualSettings>("MapVisualSettings");
        
    }
}