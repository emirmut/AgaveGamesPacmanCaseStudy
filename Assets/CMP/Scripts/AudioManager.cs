using UnityEngine;

namespace CMP.Scripts
{
    public class AudioManager : MonoBehaviour
    {
        public AudioSource MusicSource;
        public AudioSource SfxSource;

        [Header("Music")]
        public AudioClip MainMenuMusic;
        public AudioClip BeforeLevelStartMusic;
        public AudioClip[] LevelMusics;
        public AudioClip ChaseMusic;

        [Header("SFX")]
        public AudioClip ButtonClickSfx;
        public AudioClip DeathSfx;
        public AudioClip LevelCompletedSfx;

        private const string MusicVolumeKey = "MusicVolume";
        private const string SfxVolumeKey = "SfxVolume";

        private static AudioManager _instance;

        // Created on first use and kept between scenes, so sounds continue while a scene loads.
        public static AudioManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Instantiate(AssetDatabase.Instance.AudioManagerPrefab);
                    DontDestroyOnLoad(_instance.gameObject);
                }

                return _instance;
            }
        }

        public float MusicVolume
        {
            get => MusicSource.volume;
            set
            {
                MusicSource.volume = value;
                PlayerPrefs.SetFloat(MusicVolumeKey, value);
            }
        }

        public float SfxVolume
        {
            get => SfxSource.volume;
            set
            {
                SfxSource.volume = value;
                PlayerPrefs.SetFloat(SfxVolumeKey, value);
            }
        }

        private void Awake()
        {
            MusicSource.volume = PlayerPrefs.GetFloat(MusicVolumeKey, GameSettings.DefaultMusicVolume);
            SfxSource.volume = PlayerPrefs.GetFloat(SfxVolumeKey, GameSettings.DefaultSfxVolume);
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            MusicSource.clip = clip;
            MusicSource.loop = loop;
            MusicSource.Play();
        }

        public void StopMusic()
        {
            MusicSource.Stop();
        }

        public void PlaySfx(AudioClip clip)
        {
            SfxSource.PlayOneShot(clip);
        }
    }
}
