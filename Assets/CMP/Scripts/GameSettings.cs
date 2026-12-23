namespace CMP.Scripts
{
    public static class GameSettings
    {
        // Seconds per cell for the ghosts on Easy, Normal and Hard; increase these if pacman gets caught easily.
        public static readonly float[] AiMovementDurations = { 0.34f, 0.30f, 0.26f };
        public const float PacmanMovementDuration = 0.25f;
        public const int AiCharacterCount = 3;
        // Seconds each ghost waits in the house; needs one entry per ghost.
        public static readonly float[] AiJoinDelays = { 3f, 6f, 9f };
        // How many cells ahead a ghost can see Pacman.
        public const int AiSightDistance = 5;
        // Seconds without any ghost seeing Pacman before they stop chasing him.
        public const float ChaseGiveUpTime = 2f;
        public const float CatchDistance = 1f;
        // Seconds from being caught to the game over screen; leaves time for Pacman to vanish.
        public const float GameOverScreenDelay = 1.5f;
        // Seconds for Pacman to fade out after being caught.
        public const float VanishDuration = 0.5f;
        // Seconds from eating the last coin to the level completed screen.
        public const float LevelCompletedScreenDelay = 1f;
        // Each level needs its own grid in Resources/Levels and music in the AudioManager prefab.
        public const int LevelCount = 5;
        public static readonly Direction[] DirectionsToCheck =
            { Direction.Left, Direction.Right, Direction.Up, Direction.Down };

        public const float CameraPadding = 1f;
        // Moves the camera up, leaving room above the map for the buttons.
        public const float CameraVerticalOffset = 1.6f;

        public const string MainMenuSceneName = "MainMenuScene";
        public const string GameplaySceneName = "GameplayScene";
        // Seconds to fade to black, and again to fade back in.
        public const float FadeDuration = 0.4f;
        public const float DefaultMusicVolume = 0.15f;
        public const float DefaultSfxVolume = 1f;
    }
}