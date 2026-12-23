using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameOverScreen : MonoBehaviour
    {
        public Button RestartButton;
        public Button MainMenuButton;
        public Button QuitButton;

        private void Awake()
        {
            RestartButton.onClick.AddListener(Navigation.RestartLevel);
            MainMenuButton.onClick.AddListener(Navigation.OpenMainMenu);
            QuitButton.onClick.AddListener(Navigation.Quit);
        }
    }
}
