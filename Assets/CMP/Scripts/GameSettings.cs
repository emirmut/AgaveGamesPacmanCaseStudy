namespace CMP.Scripts
{
    public static class GameSettings
    {
        public const float AiMovementDuration = 0.28f; // increase this if pacman gets caught easily
        public const float PacmanMovementDuration = 0.25f;
        public const int AiCharacterCount = 3;
        // Seconds each ghost waits in the house; needs one entry per ghost.
        public static readonly float[] AiJoinDelays = { 3f, 6f, 9f };
        // How many cells ahead a ghost can see Pacman.
        public const int AiSightDistance = 5;
        public static float CatchDistance = 1f;
        // Seconds from being caught to the game over screen; leaves time for the fail animation.
        public const float GameOverScreenDelay = 1f;
        // Seconds from eating the last coin to the level completed screen.
        public const float LevelCompletedScreenDelay = 1f;
        // Each level needs its own grid in Resources/Levels and music in the AudioManager prefab.
        public const int LevelCount = 5;
        public static readonly Direction[] DirectionsToCheck =
            { Direction.Left, Direction.Right, Direction.Up, Direction.Down };

        public static float CameraPadding = 1f;
        // Moves the camera up, leaving room above the map for the buttons.
        public const float CameraVerticalOffset = 1.6f;

        public const string MainMenuSceneName = "MainMenuScene";
        public const string GameplaySceneName = "GameplayScene";
        public const float DefaultMusicVolume = 0.15f;
        public const float DefaultSfxVolume = 1f;
    }
}