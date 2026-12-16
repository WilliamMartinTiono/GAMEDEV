using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Base for every manager: one live instance reachable through
    /// <see cref="Instance"/>. A second copy removes itself.
    /// </summary>
    public abstract class ManagerBase<T> : MonoBehaviour where T : ManagerBase<T>
    {
        public static T Instance { get; private set; }

        public static bool Exists => Instance != null;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning($"[Lexoria] Duplicate {typeof(T).Name} on '{name}' removed.");
                Destroy(this);
                return;
            }

            Instance = (T)this;
            OnInitialize();
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
                OnShutdown();
            }
        }

        protected virtual void OnInitialize()
        {
        }

        protected virtual void OnShutdown()
        {
        }
    }
}
