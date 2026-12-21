using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.GameRoot
{
    public class SceneLoaderService : MonoBehaviour, ISceneLoaderService
    {
        [SerializeField] private SceneTransitionController transitionController;
        private bool _isLoading = false;
        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneRoutine(sceneName));
        }
        public void LoadLevel(int level) {
            LoadScene($"Level{level}");
        }
        public IEnumerator LoadSceneRoutine(string sceneName)
        {
            if (_isLoading)
                yield break;
            _isLoading = true;
            yield return transitionController.FadeOut();
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            while (!operation.isDone)
                yield return null;
            yield return transitionController.FadeIn();
            _isLoading = false;
        }
    }
}

