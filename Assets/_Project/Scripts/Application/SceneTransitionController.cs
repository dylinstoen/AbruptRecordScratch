using System.Collections;
using UnityEngine;

namespace _Project.Scripts.GameRoot {
    public class SceneTransitionController : MonoBehaviour {
        [SerializeField] private CanvasGroup fadeCanvasGroup;
        [SerializeField] private float fadeDuration = 0.35f;

        public IEnumerator FadeOut() {
            fadeCanvasGroup.blocksRaycasts = true;
            yield return Fade(fadeCanvasGroup.alpha, 1f);
        }
        public IEnumerator FadeIn() {
            yield return Fade(fadeCanvasGroup.alpha, 0f);
            fadeCanvasGroup.blocksRaycasts = false;
        }
        private IEnumerator Fade(float from, float to) {
            float elapsed = 0f;
            while (elapsed < fadeDuration) {
                elapsed += Time.unscaledDeltaTime;
                float t = elapsed / fadeDuration;
                fadeCanvasGroup.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            fadeCanvasGroup.alpha = to;
        }
    }
}

