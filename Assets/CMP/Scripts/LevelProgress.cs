using UnityEngine;

namespace CMP.Scripts
{
    // Level numbers start at 1. Progress is saved, so it is kept after closing the game.
    public static class LevelProgress
    {
        private const string CompletedLevelKey = "CompletedLevel";

        public static int CurrentLevel { get; set; } = 1;

        public static bool IsLastLevel => CurrentLevel == GameSettings.LevelCount;

        public static int HighestUnlockedLevel => Mathf.Min(CompletedLevel + 1, GameSettings.LevelCount);

        // Levels are completed in order, so the highest one is all that has to be saved.
        private static int CompletedLevel => PlayerPrefs.GetInt(CompletedLevelKey, 0);

        public static bool IsUnlocked(int level)
        {
            return level <= HighestUnlockedLevel;
        }

        public static void CompleteCurrentLevel()
        {
            PlayerPrefs.SetInt(CompletedLevelKey, Mathf.Max(CompletedLevel, CurrentLevel));
            PlayerPrefs.Save();
        }
    }
}
