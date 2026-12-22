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
            RestartButton.onClick.AddListener(GameManager.Restart);
            MainMenuButton.onClick.AddListener(GameManager.OpenMainMenu);
            QuitButton.onClick.AddListener(GameManager.Quit);
        }
    }
}
