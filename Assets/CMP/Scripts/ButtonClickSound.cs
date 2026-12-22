using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    [RequireComponent(typeof(Button))]
    public class ButtonClickSound : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySfx(AudioManager.Instance.ButtonClickSfx);
            });
        }
    }
}
