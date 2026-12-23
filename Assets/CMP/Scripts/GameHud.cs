using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameHud : MonoBehaviour
    {
        public Button RestartButton;
        public Button MainMenuButton;
        public Button SettingsButton;
        public TMP_Text ReadyText;
        public TMP_Text LevelText;

        private void Awake()
        {
            LevelText.text = $"LEVEL {LevelProgress.CurrentLevel}";
            RestartButton.onClick.AddListener(Navigation.RestartLevel);
            MainMenuButton.onClick.AddListener(Navigation.OpenMainMenu);
            SettingsButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.SettingsScreenPrefab));
        }
    }
}
