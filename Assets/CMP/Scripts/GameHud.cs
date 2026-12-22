using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameHud : MonoBehaviour
    {
        public Button RestartButton;

        private void Awake()
        {
            RestartButton.onClick.AddListener(GameManager.Restart);
        }
    }
}
