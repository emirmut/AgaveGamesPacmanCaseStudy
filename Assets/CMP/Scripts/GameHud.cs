using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class GameHud : MonoBehaviour
    {
        public Button RestartButton;
        public Button SettingsButton;
        public TMP_Text ReadyText;

        private void Awake()
        {
            RestartButton.onClick.AddListener(GameManager.Restart);
            SettingsButton.onClick.AddListener(() => Instantiate(AssetDatabase.Instance.SettingsScreenPrefab));
        }
    }
}
