using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Project.Scripts.GameRoot
{
    public class SceneLoaderService : MonoBehaviour, ISceneLoaderService
    {
        private bool _isLoaded = false;
        public void LoadScene(string sceneName)
        {
            StartCoroutine(LoadSceneRoutine(sceneName));
        }
        public IEnumerator LoadSceneRoutine(string sceneName)
        {
            _isLoaded = true;
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            while (!operation.isDone)
            {
                yield return null;
            }
            _isLoaded = false;
        }
    }
}

