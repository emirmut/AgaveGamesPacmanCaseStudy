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

        public static Difficulty Current
        {
            get => (Difficulty)PlayerPrefs.GetInt(DifficultyKey, (int)Difficulty.Normal);
            set => PlayerPrefs.SetInt(DifficultyKey, (int)value);
        }

        public static float AiMovementDuration => GameSettings.AiMovementDurations[(int)Current];
    }
}
