using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class MainMenu : MonoBehaviour
    {
        public Button PlayButton;
        public Button SelectLevelButton;
        public Button SettingsButton;
        public Button QuitButton;

        private void Awake()
        {
            PlayButton.onClick.AddListener(() => GameManager.OpenLevel(LevelProgress.HighestUnlockedLevel));
            SelectLevelButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.LevelSelectScreenPrefab));
            SettingsButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.SettingsScreenPrefab));
            QuitButton.onClick.AddListener(GameManager.Quit);
        }

        private void Start()
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MainMenuMusic);
        }
    }
}
