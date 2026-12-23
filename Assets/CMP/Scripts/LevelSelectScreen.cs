using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class LevelSelectScreen : MonoBehaviour
    {
        // In level order.
        public Button[] LevelButtons;
        public Button BackButton;

        private void Awake()
        {
            for (var i = 0; i < LevelButtons.Length; i++)
            {
                var level = i + 1;
                LevelButtons[i].interactable = LevelProgress.IsUnlocked(level);
                LevelButtons[i].onClick.AddListener(() => GameManager.OpenLevel(level));
            }

            BackButton.onClick.AddListener(() => Destroy(gameObject));
        }
    }
}
