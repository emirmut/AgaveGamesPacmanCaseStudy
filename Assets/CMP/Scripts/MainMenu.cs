using UnityEngine;
using UnityEngine.SceneManagement;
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
            PlayButton.onClick.AddListener(() => SceneManager.LoadScene(GameSettings.GameplaySceneName));
            SettingsButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.SettingsScreenPrefab));
            QuitButton.onClick.AddListener(GameManager.Quit);

            // Level selection does not exist yet.
            SelectLevelButton.interactable = false;
        }

        private void Start()
        {
            AudioManager.Instance.PlayMusic(AudioManager.Instance.MainMenuMusic);
        }
    }
}
