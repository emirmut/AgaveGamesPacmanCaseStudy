using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameOverScreen : MonoBehaviour
    {
        public Button RestartButton;

        private void Awake()
        {
            RestartButton.onClick.AddListener(Restart);
        }

        private void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
