using System;
using System.Collections;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Scene transitions with a fade. Unity's own scene manager is referred to
    /// by its full name to avoid the clash with this class.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SceneManager : ManagerBase<SceneManager>
    {
        public bool IsLoading { get; private set; }
        public string CurrentScene => UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        public event Action<string> SceneLoaded;

        private void Start()
        {
            // The first scene opens without a transition: reveal it.
            if (UIManager.Exists)
            {
                StartCoroutine(UIManager.Instance.FadeIn());
            }
        }

        public void LoadScene(string sceneName)
        {
            if (IsLoading)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[Lexoria] Scene '{sceneName}' is not in Build Settings. Run Lexoria > Build Project.");
                return;
            }

            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            IsLoading = true;
            if (InputManager.Exists)
            {
                InputManager.Instance.GameplayEnabled = false;
            }

            if (UIManager.Exists)
            {
                yield return UIManager.Instance.FadeOut();
            }

            Time.timeScale = 1f;
            AsyncOperation operation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName, UnityEngine.SceneManagement.LoadSceneMode.Single);
            while (operation != null && !operation.isDone)
            {
                yield return null;
            }

            yield return null;
            if (InputManager.Exists)
            {
                InputManager.Instance.GameplayEnabled = true;
            }

            SceneLoaded?.Invoke(sceneName);
            if (UIManager.Exists)
            {
                yield return UIManager.Instance.FadeIn();
            }

            IsLoading = false;
        }
    }
}
