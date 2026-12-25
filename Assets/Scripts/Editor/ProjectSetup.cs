using System.Linq;
using Lexoria.Utilities;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
#if LEXORIA_URP
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
#endif

namespace Lexoria.EditorTools
{
    /// <summary>Tags, layers, sorting layers, Build Settings, Player Settings and the URP 2D pipeline.</summary>
    internal static class ProjectSetup
    {
        public static void ApplyTagsAndLayers()
        {
            foreach (string tag in ProjectLayers.Tags)
            {
                if (!InternalEditorUtility.tags.Contains(tag))
                {
                    InternalEditorUtility.AddTag(tag);
                }
            }

            UnityEngine.Object tagAsset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset").FirstOrDefault();
            if (tagAsset == null)
            {
                Debug.LogWarning("[Lexoria] TagManager.asset not found; layers and sorting layers not created.");
                return;
            }

            var tagManager = new SerializedObject(tagAsset);
            SerializedProperty layers = tagManager.FindProperty("layers");
            foreach (string layer in ProjectLayers.Layers)
            {
                if (LayerMask.NameToLayer(layer) >= 0)
                {
                    continue;
                }

                for (int i = 8; i < layers.arraySize; i++)
                {
                    SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                    if (string.IsNullOrEmpty(slot.stringValue))
                    {
                        slot.stringValue = layer;
                        break;
                    }
                }
            }

            SerializedProperty sorting = tagManager.FindProperty("m_SortingLayers");
            foreach (string name in ProjectLayers.SortingLayers)
            {
                bool exists = false;
                for (int i = 0; i < sorting.arraySize; i++)
                {
                    if (sorting.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name)
                    {
                        exists = true;
                        break;
                    }
                }

                if (exists)
                {
                    continue;
                }

                sorting.InsertArrayElementAtIndex(sorting.arraySize);
                SerializedProperty entry = sorting.GetArrayElementAtIndex(sorting.arraySize - 1);
                entry.FindPropertyRelative("name").stringValue = name;
                entry.FindPropertyRelative("uniqueID").intValue = StableId(name);
                SerializedProperty locked = entry.FindPropertyRelative("locked");
                if (locked != null)
                {
                    locked.boolValue = false;
                }
            }

            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int StableId(string name)
        {
            unchecked
            {
                int hash = (int)2166136261;
                foreach (char c in "Lexoria." + name)
                {
                    hash = (hash ^ c) * 16777619;
                }

                return hash == 0 ? 1 : hash;
            }
        }

        public static void ApplyBuildSettings()
        {
            EditorBuildSettings.scenes = SceneNames.All
                .Select(name => new EditorBuildSettingsScene(SceneBuilder.ScenePath(name), true))
                .ToArray();
        }

        public static void ApplyPlayerSettings()
        {
            PlayerSettings.productName = "Lexoria: The Book of Words";
            if (string.IsNullOrEmpty(PlayerSettings.companyName) || PlayerSettings.companyName == "DefaultCompany")
            {
                PlayerSettings.companyName = "Lexoria Team";
            }

            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.runInBackground = false;
            // Windowed players can be resized freely; the UI follows any size and aspect ratio.
            PlayerSettings.resizableWindow = true;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        }

        /// <summary>Creates a URP asset with the 2D Renderer when the project has no render pipeline yet.</summary>
        public static void EnsureUrp2D()
        {
#if LEXORIA_URP
            if (GraphicsSettings.defaultRenderPipeline != null)
            {
                return;
            }

            // Prefer a URP asset the project already has (the URP 2D template ships one).
            foreach (string guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset"))
            {
                var existing = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (existing != null)
                {
                    GraphicsSettings.defaultRenderPipeline = existing;
                    QualitySettings.renderPipeline = existing;
                    Debug.Log($"[Lexoria] Using URP asset {existing.name}.");
                    return;
                }
            }

            Debug.LogWarning("[Lexoria] No URP asset found. The UI-based game still runs; to use URP 2D create one via Assets > Create > Rendering > URP Asset (with 2D Renderer) and assign it in Project Settings > Graphics.");
#endif
        }
    }
}
