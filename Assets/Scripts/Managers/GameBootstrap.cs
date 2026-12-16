using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Spawns the persistent Managers prefab before the first scene loads, so
    /// any scene can be pressed Play on directly in the Editor.
    /// </summary>
    public static class GameBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (GameManager.Exists)
            {
                return;
            }

            GameDatabase database = Resources.Load<GameDatabase>(GameDatabase.ResourcePath);
            if (database == null || database.ManagersPrefab == null)
            {
                Debug.LogError("[Lexoria] Resources/GameDatabase or its Managers prefab is missing. Run Lexoria > Build Project.");
                return;
            }

            GameObject managers = Object.Instantiate(database.ManagersPrefab);
            managers.name = database.ManagersPrefab.name;
            Object.DontDestroyOnLoad(managers);
        }
    }
}
