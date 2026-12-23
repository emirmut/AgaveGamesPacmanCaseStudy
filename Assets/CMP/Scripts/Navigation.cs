using UnityEngine.SceneManagement;

namespace CMP.Scripts
{
    // Every way to move between the menu and the levels, or out of the game.
    public static class Navigation
    {
        // A restarted level begins at once, without the opening music.
        public static bool IsRestart { get; private set; }

        public static void OpenLevel(int level)
        {
            IsRestart = false;
            LevelProgress.CurrentLevel = level;
            ScreenFader.Instance.LoadScene(GameSettings.GameplaySceneName);
        }

        public static void RestartLevel()
        {
            IsRestart = true;
            SceneManager.LoadScene(GameSettings.GameplaySceneName);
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
            UnityEngine.Application.Quit();
#endif
        }
    }
}
