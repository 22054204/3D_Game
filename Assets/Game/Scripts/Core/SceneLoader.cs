using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectFreedom.Core
{
    public class SceneLoader : MonoBehaviour
    {
        public bool IsLoading { get; private set; }
        public float Progress { get; private set; }

        public event Action<string> OnLoadStarted;
        public event Action<string> OnLoadCompleted;

        public void LoadSceneAsync(string sceneName, Action onLoaded = null)
        {
            if (IsLoading || string.IsNullOrWhiteSpace(sceneName)) return;
            StartCoroutine(LoadRoutine(sceneName, onLoaded));
        }

        private IEnumerator LoadRoutine(string sceneName, Action onLoaded)
        {
            IsLoading = true;
            Progress = 0f;
            Time.timeScale = 1f;
            OnLoadStarted?.Invoke(sceneName);

            var op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                Debug.LogError($"[SceneLoader] Failed to start loading scene '{sceneName}'. Ensure it is added to Build Settings.");
                IsLoading = false;
                yield break;
            }

            while (!op.isDone)
            {
                Progress = Mathf.Clamp01(op.progress / 0.9f);
                yield return null;
            }

            Progress = 1f;
            IsLoading = false;
            OnLoadCompleted?.Invoke(sceneName);
            onLoaded?.Invoke();
        }
    }
}
