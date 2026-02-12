using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BockBock.Core.SceneManagement
{
    public class SceneTransition : MonoBehaviour
    {
        public static SceneTransition Instance { get; private set; }

        [SerializeField] private float defaultFadeOut = 0.35f;
        [SerializeField] private float defaultFadeIn = 0.25f;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void Load(string sceneName) => StartCoroutine(LoadRoutine(sceneName, defaultFadeOut, defaultFadeIn));
        public void Load(string sceneName, float fadeOut, float fadeIn) => StartCoroutine(LoadRoutine(sceneName, fadeOut, fadeIn));

        private IEnumerator LoadRoutine(string sceneName, float fadeOut, float fadeIn)
        {
            // Ensure fader exists
            var fader = ScreenFader.Instance;
            if (fader != null)
                yield return fader.FadeOut(fadeOut);

            var op = SceneManager.LoadSceneAsync(sceneName);
            while (!op.isDone)
                yield return null;

            if (fader != null)
                yield return fader.FadeIn(fadeIn);
        }
    }
}
