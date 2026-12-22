using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class SettingsScreen : MonoBehaviour
    {
        public Slider MusicSlider;
        public Slider SfxSlider;
        public Button BackButton;

        private void Awake()
        {
            // Pauses the game while the settings are open.
            Time.timeScale = 0f;

            MusicSlider.value = AudioManager.Instance.MusicVolume;
            SfxSlider.value = AudioManager.Instance.SfxVolume;

            MusicSlider.onValueChanged.AddListener(volume => AudioManager.Instance.MusicVolume = volume);
            SfxSlider.onValueChanged.AddListener(ChangeSfxVolume);
            BackButton.onClick.AddListener(() => Destroy(gameObject));
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            PlayerPrefs.Save();
        }

        private void ChangeSfxVolume(float volume)
        {
            AudioManager.Instance.SfxVolume = volume;

            // Lets the player hear the new level without overlapping sounds while dragging.
            if (!AudioManager.Instance.SfxSource.isPlaying)
            {
                AudioManager.Instance.PlaySfx(AudioManager.Instance.ButtonClickSfx);
            }
        }
    }
}
