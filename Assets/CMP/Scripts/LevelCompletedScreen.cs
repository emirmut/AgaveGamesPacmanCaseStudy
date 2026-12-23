using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class LevelCompletedScreen : MonoBehaviour
    {
        public TMP_Text Title;
        public Button NextLevelButton;
        public Button LevelSelectButton;
        public Button MainMenuButton;
        public Button QuitButton;

        private void Awake()
        {
            if (LevelProgress.IsLastLevel)
            {
                Title.text = "ALL LEVELS\nCOMPLETED";
                NextLevelButton.interactable = false;
            }

            NextLevelButton.onClick.AddListener(() => GameManager.OpenLevel(LevelProgress.CurrentLevel + 1));
            LevelSelectButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.LevelSelectScreenPrefab));
            MainMenuButton.onClick.AddListener(GameManager.OpenMainMenu);
            QuitButton.onClick.AddListener(GameManager.Quit);
        }
    }
}
