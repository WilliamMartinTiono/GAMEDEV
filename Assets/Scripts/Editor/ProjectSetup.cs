using System;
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
        }

        /// <summary>Creates a URP asset with the 2D Renderer when the project has no render pipeline yet.</summary>
        public static void EnsureUrp2D()
        {
#if LEXORIA_URP
            if (GraphicsSettings.defaultRenderPipeline != null)
            {
                return;
            }

            try
            {
                ProjectPaths.EnsureFolder("Assets/Settings");
                const string rendererPath = "Assets/Settings/Lexoria_Renderer2D.asset";
                const string pipelinePath = "Assets/Settings/Lexoria_URP2D.asset";
                var renderer = AssetDatabase.LoadAssetAtPath<Renderer2DData>(rendererPath);
                if (renderer == null)
                {
                    renderer = ScriptableObject.CreateInstance<Renderer2DData>();
                    AssetDatabase.CreateAsset(renderer, rendererPath);
                }

                var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
                if (pipeline == null)
                {
                    pipeline = UniversalRenderPipelineAsset.Create(renderer);
                    AssetDatabase.CreateAsset(pipeline, pipelinePath);
                }

                GraphicsSettings.defaultRenderPipeline = pipeline;
                QualitySettings.renderPipeline = pipeline;
                AssetDatabase.SaveAssets();
                Debug.Log("[Lexoria] URP 2D pipeline assigned.");
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Lexoria] Could not create the URP 2D asset automatically ({exception.Message}). Create one via Assets > Create > Rendering > URP 2D Asset and assign it in Project Settings > Graphics.");
            }
#endif
        }
    }
}
