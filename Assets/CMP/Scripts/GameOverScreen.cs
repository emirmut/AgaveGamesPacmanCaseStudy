using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameOverScreen : MonoBehaviour
    {
        public Button RestartButton;
        public Button QuitButton;

        private void Awake()
        {
            RestartButton.onClick.AddListener(GameManager.Restart);
            QuitButton.onClick.AddListener(GameManager.Quit);
        }
    }
}
