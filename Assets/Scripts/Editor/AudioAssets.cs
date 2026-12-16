using Lexoria.Managers;
using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>Paths of the game's audio under Assets/Audio and the wiring of sound effects.</summary>
    public static class AudioAssets
    {
        public const string Root = "Assets/Audio";

        /// <summary>Ambience loop per chapter (index 0-4), matching the chapter's setting.</summary>
        public static readonly string[] ChapterAmbience =
        {
            "Forest Ambience",
            "Kingdom Ambience",
            "Valley Ambience",
            "Sanctuary Ambience",
            "Fortress Ambience"
        };

        private static readonly (SfxId Id, string File)[] Sfx =
        {
            (SfxId.Click, "Click"),
            (SfxId.Select, "Tile Select"),
            (SfxId.Deselect, "Tile Deselect"),
            (SfxId.ValidWord, "Word Valid"),
            (SfxId.InvalidWord, "Word Invalid"),
            (SfxId.Hit, "Hit"),
            (SfxId.HeroHurt, "Hero Hurt"),
            (SfxId.Heal, "Heal"),
            (SfxId.Skill, "Skill"),
            (SfxId.Victory, "Victory Jingle"),
            (SfxId.Defeat, "Defeat"),
            (SfxId.Shield, "Shield"),
            (SfxId.Typewriter, "Typewriter"),
            (SfxId.Gem, "Gem"),
            (SfxId.Burst, "Burst"),
            (SfxId.SecretWord, "Secret Word"),
            (SfxId.Potion, "Potion"),
            (SfxId.Achievement, "Achievement")
        };

        public static AudioClip Music(string name)
        {
            return AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Music/{name}.ogg");
        }

        public static AudioClip Ambience(int chapterIndex)
        {
            if (chapterIndex < 0 || chapterIndex >= ChapterAmbience.Length)
            {
                return null;
            }

            return AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/Ambience/{ChapterAmbience[chapterIndex]}.ogg");
        }

        /// <summary>Fills AudioManager._sfxClips with every sound effect file that exists.</summary>
        public static void WireSfx(AudioManager audio)
        {
            var serialized = new SerializedObject(audio);
            SerializedProperty list = serialized.FindProperty("_sfxClips");
            list.ClearArray();
            foreach ((SfxId Id, string File) sfx in Sfx)
            {
                SfxId id = sfx.Id;
                var clip = AssetDatabase.LoadAssetAtPath<AudioClip>($"{Root}/SFX/{sfx.File}.ogg");
                if (clip == null)
                {
                    continue;
                }

                int index = list.arraySize;
                list.InsertArrayElementAtIndex(index);
                SerializedProperty entry = list.GetArrayElementAtIndex(index);
                entry.FindPropertyRelative("Id").enumValueIndex = (int)id;
                entry.FindPropertyRelative("Clip").objectReferenceValue = clip;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    /// <summary>Music and ambience stream from disk; short effects are decompressed on load.</summary>
    public sealed class AudioImportPostprocessor : AssetPostprocessor
    {
        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AudioAssets.Root + "/"))
            {
                return;
            }

            var importer = (AudioImporter)assetImporter;
            bool streamed = assetPath.Contains("/Music/") || assetPath.Contains("/Ambience/");
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            settings.loadType = streamed ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = streamed ? 0.6f : 0.8f;
            importer.defaultSampleSettings = settings;
            importer.forceToMono = true;
        }
    }
}
