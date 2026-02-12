using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BockBock.Core.SceneManagement
{
    public class ScreenFader : MonoBehaviour
    {
        public static ScreenFader Instance { get; private set; }

        [SerializeField] private Canvas canvas;
        [SerializeField] private Image fadeImage;

        private Coroutine running;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (transform.parent != null) transform.SetParent(null, worldPositionStays: false);

            DontDestroyOnLoad(gameObject);

            if (canvas == null) canvas = GetComponentInChildren<Canvas>(true);
            if (fadeImage == null) fadeImage = GetComponentInChildren<Image>(true);

            if (fadeImage != null)
            {
                fadeImage.raycastTarget = true; // blocks clicks during fade
                SetAlpha(0f);
            }
        }

        public void SetAlpha(float a)
        {
            if (fadeImage == null) return;
            var c = fadeImage.color;
            c.a = Mathf.Clamp01(a);
            fadeImage.color = c;
        }

        public Coroutine FadeOut(float duration) => FadeTo(1f, duration);
        public Coroutine FadeIn(float duration) => FadeTo(0f, duration);

        public Coroutine FadeTo(float targetAlpha, float duration)
        {
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(FadeRoutine(targetAlpha, duration));
            return running;
        }

        private IEnumerator FadeRoutine(float targetAlpha, float duration)
        {
            if (fadeImage == null) yield break;

            float startAlpha = fadeImage.color.a;
            float t = 0f;

            if (duration <= 0f)
            {
                SetAlpha(targetAlpha);
                yield break;
            }

            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / duration);
                SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, k));
                yield return null;
            }

            SetAlpha(targetAlpha);
        }
    }
}
