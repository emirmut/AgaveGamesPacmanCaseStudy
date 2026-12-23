using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CMP.Scripts
{
    public class ScreenFader : MonoBehaviour
    {
        public CanvasGroup CanvasGroup;

        private const float MaxFrameTime = 0.05f;

        private static ScreenFader _instance;

        // Created on first use and kept between scenes, so it can cover the change of scene.
        public static ScreenFader Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = Instantiate(AssetDatabase.Instance.ScreenFaderPrefab);
                    DontDestroyOnLoad(_instance.gameObject);
                }

                return _instance;
            }
        }

        public void LoadScene(string sceneName)
        {
            StartCoroutine(FadeToScene(sceneName));
        }

        private IEnumerator FadeToScene(string sceneName)
        {
            // Stops buttons from being pressed during the fade.
            CanvasGroup.blocksRaycasts = true;
            yield return Fade(1f);
            yield return SceneManager.LoadSceneAsync(sceneName);
            yield return Fade(0f);
            CanvasGroup.blocksRaycasts = false;
        }

        private IEnumerator Fade(float alpha)
        {
            while (!Mathf.Approximately(CanvasGroup.alpha, alpha))
            {
                yield return null;

                // Loading a scene causes a long frame, which would otherwise skip the whole fade.
                var deltaTime = Mathf.Min(Time.unscaledDeltaTime, MaxFrameTime);
                CanvasGroup.alpha = Mathf.MoveTowards(CanvasGroup.alpha, alpha, deltaTime / GameSettings.FadeDuration);
            }
        }
    }
}
