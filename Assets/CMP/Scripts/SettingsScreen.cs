using UnityEngine;
using UnityEngine.UI;

namespace CMP.Scripts
{
    public class SettingsScreen : MonoBehaviour
    {
        public Slider MusicSlider;
        public Slider SfxSlider;
        // In the order of the Difficulty enum.
        public Button[] DifficultyButtons;
        public Color SelectedColor;
        public Color UnselectedColor;
        public Button BackButton;

        private void Awake()
        {
            // Pauses the game while the settings are open.
            Time.timeScale = 0f;

            MusicSlider.value = AudioManager.Instance.MusicVolume;
            SfxSlider.value = AudioManager.Instance.SfxVolume;

            MusicSlider.onValueChanged.AddListener(volume => AudioManager.Instance.MusicVolume = volume);
            SfxSlider.onValueChanged.AddListener(ChangeSfxVolume);
            for (var i = 0; i < DifficultyButtons.Length; i++)
            {
                var difficulty = (Difficulty)i;
                DifficultyButtons[i].onClick.AddListener(() => ChangeDifficulty(difficulty));
            }

            ShowSelectedDifficulty();
            BackButton.onClick.AddListener(() => Destroy(gameObject));
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
            PlayerPrefs.Save();
        }

        private void ChangeDifficulty(Difficulty difficulty)
        {
            DifficultySetting.Current = difficulty;
            ShowSelectedDifficulty();
        }

        private void ShowSelectedDifficulty()
        {
            for (var i = 0; i < DifficultyButtons.Length; i++)
            {
                var isSelected = i == (int)DifficultySetting.Current;
                DifficultyButtons[i].image.color = isSelected ? SelectedColor : UnselectedColor;
            }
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
