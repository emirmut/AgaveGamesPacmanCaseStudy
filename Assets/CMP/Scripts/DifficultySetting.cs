using UnityEngine;

namespace CMP.Scripts
{
    // Saved by number, so only append new members.
    public enum Difficulty
    {
        Easy,
        Normal,
        Hard,
    }

    public static class DifficultySetting
    {
        private const string DifficultyKey = "Difficulty";

        // Kept here because the ghosts need it every frame, and reading PlayerPrefs is slow.
        private static Difficulty _current = (Difficulty)PlayerPrefs.GetInt(DifficultyKey, (int)Difficulty.Normal);

        public static Difficulty Current
        {
            get => _current;
            set
            {
                _current = value;
                PlayerPrefs.SetInt(DifficultyKey, (int)value);
            }
        }

        public static float AiMovementDuration => GameSettings.AiMovementDurations[(int)_current];
    }
}
