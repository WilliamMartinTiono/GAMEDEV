using System.Collections.Generic;
using System.IO;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// One-click project assembly: import settings and slicing, generated
    /// helper textures, ScriptableObjects, prefabs, scenes, tags, layers,
    /// sorting layers, Build Settings and the URP 2D pipeline.
    /// Runs automatically the first time the project opens without scenes.
    /// </summary>
    [InitializeOnLoad]
    public static class LexoriaProjectBuilder
    {
        private const string AutoBuildKey = "Lexoria.AutoBuildChecked";

        /// <summary>
        /// Raise this whenever generated scenes or prefabs change, so a project
        /// that pulls new scripts rebuilds them automatically.
        /// </summary>
        public const int LayoutVersion = 11;

        private const string VersionFile = "Library/LexoriaLayoutVersion.txt";

        static LexoriaProjectBuilder()
        {
            EditorApplication.delayCall += AutoBuildIfNeeded;
        }

        private static void AutoBuildIfNeeded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            {
                return;
            }

            UsePlayFromLoading();

            // Runs after every script reload (so a git pull with the editor open is
            // picked up), but tries each layout version only once per editor session.
            if (SessionState.GetInt(AutoBuildKey, 0) == LayoutVersion)
            {
                return;
            }

            SessionState.SetInt(AutoBuildKey, LayoutVersion);
            bool missing = !File.Exists(SceneBuilder.ScenePath(SceneNames.Battle)) || !File.Exists(ProjectPaths.GameDatabase) || !File.Exists(PrefabPaths.Managers);
            if (missing)
            {
                Debug.Log("[Lexoria] First open: building scenes, prefabs and data.");
                Build(false);
            }
            else if (ReadBuiltVersion() != LayoutVersion && ConfirmRebuild())
            {
                Debug.Log($"[Lexoria] Scripts updated (layout v{LayoutVersion}): rebuilding scenes, prefabs and data.");
                Build(false);
            }
        }

        private const string AlwaysRebuildKey = "Lexoria.AlwaysRebuild";

        /// <summary>
        /// A rebuild regenerates the scenes and prefabs, so hand edits in them are replaced.
        /// Ask first (Rebuild / Skip / Always), unless the team chose "Always" or Unity runs in batch mode.
        /// </summary>
        private static bool ConfirmRebuild()
        {
            if (Application.isBatchMode || EditorPrefs.GetBool(AlwaysRebuildKey, false))
            {
                return true;
            }

            int choice = EditorUtility.DisplayDialogComplex(
                "Lexoria",
                $"The scripts use a new scene layout (v{LayoutVersion}). Rebuild now?\n\n" +
                "Rebuilding regenerates the scenes in Assets/Scenes, the prefabs and the data assets. " +
                "Manual edits in those files are replaced. Choose Skip to keep them; you can rebuild later from Lexoria > Build Project.",
                "Rebuild",
                "Skip",
                "Always rebuild");
            if (choice == 2)
            {
                EditorPrefs.SetBool(AlwaysRebuildKey, true);
            }

            if (choice == 1)
            {
                Debug.Log("[Lexoria] Rebuild skipped. Use Lexoria > Build Project when ready.");
            }

            return choice != 1;
        }

        [MenuItem("Lexoria/Ask Before Rebuilding", priority = 42)]
        private static void AskBeforeRebuilding()
        {
            EditorPrefs.SetBool(AlwaysRebuildKey, false);
            Debug.Log("[Lexoria] Layout updates will ask before rebuilding scenes again.");
        }

        [MenuItem("Lexoria/Show Analytics Log", priority = 43)]
        private static void ShowAnalyticsLog()
        {
            if (File.Exists(AnalyticsLog.FilePath))
            {
                EditorUtility.RevealInFinder(AnalyticsLog.FilePath);
            }
            else
            {
                EditorUtility.DisplayDialog("Lexoria", "No battles logged yet. The log is written to:\n" + AnalyticsLog.FilePath, "OK");
            }
        }

        /// <summary>
        /// Play always starts from the Loading scene (managers, dictionary, save),
        /// whichever scene is open in the editor.
        /// </summary>
        private static void UsePlayFromLoading()
        {
            var loading = AssetDatabase.LoadAssetAtPath<SceneAsset>(SceneBuilder.ScenePath(SceneNames.Loading));
            if (loading != null && EditorSceneManager.playModeStartScene != loading)
            {
                EditorSceneManager.playModeStartScene = loading;
            }
        }

        private static int ReadBuiltVersion()
        {
            try
            {
                return File.Exists(VersionFile) && int.TryParse(File.ReadAllText(VersionFile).Trim(), out int version) ? version : 0;
            }
            catch (IOException)
            {
                return 0;
            }
        }

        private static void WriteBuiltVersion()
        {
            try
            {
                File.WriteAllText(VersionFile, LayoutVersion.ToString());
            }
            catch (IOException exception)
            {
                Debug.LogWarning("[Lexoria] Could not record the build version: " + exception.Message);
            }
        }

        [MenuItem("Lexoria/Build Project", priority = 0)]
        private static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Build(true);
        }

        public static void Build(bool interactive)
        {
            try
            {
                Progress("Project settings", 0.05f);
                ProjectSetup.ApplyTagsAndLayers();
                ProjectSetup.ApplyPlayerSettings();
                ProjectSetup.EnsureUrp2D();

                Progress("Art import settings and slicing", 0.15f);
                GeneratedArt.EnsureAll();
                SpriteSlicer.ConfigureAll();
                AssetDatabase.Refresh();

                Progress("ScriptableObjects", 0.35f);
                var existingManagers = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPaths.Managers);
                GameDatabase database = DataBuilder.BuildAll(existingManagers);

                Progress("Sprite animations", 0.45f);
                AnimationBuilder.BuildAll();

                Progress("Prefabs", 0.5f);
                PrefabBuilder.BuildAll();
                GameObject managers = PrefabBuilder.BuildManagers(database);
                EditorUI.Wire(database, "_managersPrefab", managers);
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssets();

                Progress("Scenes", 0.7f);
                SceneBuilder.BuildAll();
                ProjectSetup.ApplyBuildSettings();
                AssetDatabase.SaveAssets();

                Progress("Validation", 0.9f);
                int problems = ProjectValidator.Run();
                WriteBuiltVersion();
                UsePlayFromLoading();
                EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Loading));

                string summary = problems == 0
                    ? "Lexoria is ready. Press Play in the Loading scene."
                    : $"Lexoria built with {problems} warning(s). See the Console.";
                Debug.Log("[Lexoria] " + summary);
                if (interactive)
                {
                    EditorUtility.DisplayDialog("Lexoria", summary, "OK");
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static void Progress(string step, float value)
        {
            EditorUtility.DisplayProgressBar("Lexoria: Build Project", step, value);
        }

        [MenuItem("Lexoria/Open Loading Scene", priority = 20)]
        private static void OpenLoading()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(SceneBuilder.ScenePath(SceneNames.Loading));
            }
        }

        [MenuItem("Lexoria/Delete Save Data", priority = 40)]
        private static void DeleteSave()
        {
            string path = Path.Combine(Application.persistentDataPath, "lexoria_save.json");
            if (File.Exists(path))
            {
                File.Delete(path);
            }

            Debug.Log("[Lexoria] Save data deleted.");
        }

        [MenuItem("Lexoria/Validate Project", priority = 41)]
        private static void Validate()
        {
            int problems = ProjectValidator.Run();
            EditorUtility.DisplayDialog("Lexoria", problems == 0 ? "No missing references found." : $"{problems} problem(s). See the Console.", "OK");
        }
    }

    /// <summary>Finds empty object references on Lexoria components in prefabs and scenes.</summary>
    internal static class ProjectValidator
    {
        private static readonly HashSet<string> Optional = new HashSet<string>
        {
            "_aura", "_sealsLabel", "_menuMusic", "_battleMusic", "_bossMusic", "_backgroundOverride",
            "_item", "_spinner", "_bossImage", "_versionLabel", "_titleBlock", "_sprite", "_tilePrefab_optional", "_animator"
        };

        public static int Run()
        {
            int problems = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { ProjectPaths.Prefabs }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                problems += Check(prefab.GetComponentsInChildren<MonoBehaviour>(true), path);
            }

            foreach (string sceneName in SceneNames.All)
            {
                string path = SceneBuilder.ScenePath(sceneName);
                if (!File.Exists(path))
                {
                    Debug.LogWarning($"[Lexoria] Missing scene {path}");
                    problems++;
                    continue;
                }

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    problems += Check(root.GetComponentsInChildren<MonoBehaviour>(true), path);
                }
            }

            return problems;
        }

        private static int Check(MonoBehaviour[] behaviours, string context)
        {
            int problems = 0;
            foreach (MonoBehaviour behaviour in behaviours)
            {
                if (behaviour == null)
                {
                    Debug.LogWarning($"[Lexoria] Missing script in {context}");
                    problems++;
                    continue;
                }

                if (behaviour.GetType().Namespace == null || !behaviour.GetType().Namespace.StartsWith("Lexoria"))
                {
                    continue;
                }

                var serialized = new SerializedObject(behaviour);
                SerializedProperty property = serialized.GetIterator();
                while (property.NextVisible(true))
                {
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue == null && !Optional.Contains(property.name) && !property.propertyPath.Contains("_sfxClips"))
                    {
                        Debug.LogWarning($"[Lexoria] {context}: {behaviour.GetType().Name}.{property.propertyPath} on '{behaviour.name}' is empty.", behaviour);
                        problems++;
                    }
                }
            }

            return problems;
        }
    }
}
