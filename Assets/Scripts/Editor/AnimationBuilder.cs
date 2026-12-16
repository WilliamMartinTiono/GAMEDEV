using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lexoria.Battle;
using Lexoria.Characters;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Turns sprite sheets into Animation Clips and Animator Controllers and
    /// assigns them to the matching CharacterData / EnemyData.
    ///
    /// Drop sheets here (one horizontal strip of square frames per state):
    ///   Assets/Art/Animations/&lt;art name&gt;/&lt;State&gt;.png
    /// where &lt;art name&gt; is the file name of the character's current static art
    /// ("Karakter Utama", "Fang", "Corrupted Wolf", "LORD OBLIVION", ...).
    /// States: Idle, Walk (or Move), Attack, Skill, Hit (or Hurt), Death, Victory,
    /// Charge, Special, PhaseTransition. Only Idle is required; missing states
    /// fall back to the procedural motion.
    /// </summary>
    public static class AnimationBuilder
    {
        public const string SheetRoot = "Assets/Art/Animations";
        public const string OutputRoot = "Assets/Animations";

        /// <summary>How each state plays and which Animator parameter starts it.</summary>
        private sealed class StateSpec
        {
            public string Name;
            public string[] FileNames;
            public float Fps;
            public bool Loop;
            public string Trigger;
            public bool ReturnsToIdle;
        }

        private static readonly StateSpec[] States =
        {
            new StateSpec { Name = "Idle", FileNames = new[] { "Idle" }, Fps = 8f, Loop = true },
            new StateSpec { Name = "Walk", FileNames = new[] { "Walk", "Move" }, Fps = 12f, Loop = true },
            new StateSpec { Name = "Attack", FileNames = new[] { "Attack" }, Fps = 14f, Trigger = "Attack", ReturnsToIdle = true },
            new StateSpec { Name = "Skill", FileNames = new[] { "Skill" }, Fps = 12f, Trigger = "Skill", ReturnsToIdle = true },
            new StateSpec { Name = "Hit", FileNames = new[] { "Hit", "Hurt" }, Fps = 12f, Trigger = "Hit", ReturnsToIdle = true },
            new StateSpec { Name = "Charge", FileNames = new[] { "Charge" }, Fps = 10f, Trigger = "Charge", ReturnsToIdle = true },
            new StateSpec { Name = "Special", FileNames = new[] { "Special", "SpecialAttack" }, Fps = 14f, Trigger = "Special", ReturnsToIdle = true },
            new StateSpec { Name = "PhaseTransition", FileNames = new[] { "PhaseTransition", "Phase" }, Fps = 10f, Trigger = "Phase", ReturnsToIdle = true },
            new StateSpec { Name = "Death", FileNames = new[] { "Death" }, Fps = 10f, Trigger = "Death" },
            new StateSpec { Name = "Victory", FileNames = new[] { "Victory" }, Fps = 10f, Loop = true, Trigger = "Victory" }
        };

        [MenuItem("Lexoria/Build Animations", priority = 10)]
        private static void BuildFromMenu()
        {
            int built = BuildAll();
            EditorUtility.DisplayDialog("Lexoria", built == 0
                ? $"No sprite sheets found.\nPut them in {SheetRoot}/<art name>/Idle.png (see AnimationBuilder.cs)."
                : $"Built animations for {built} character(s).", "OK");
        }

        /// <summary>Builds every character that has sheets. Returns how many were built.</summary>
        public static int BuildAll()
        {
            if (!AssetDatabase.IsValidFolder(SheetRoot))
            {
                ProjectPaths.EnsureFolder(SheetRoot);
                return 0;
            }

            Dictionary<string, Object> owners = FindOwners();
            int built = 0;
            foreach (string folder in AssetDatabase.GetSubFolders(SheetRoot))
            {
                string artName = Path.GetFileName(folder);
                if (!owners.TryGetValue(artName.ToLowerInvariant(), out Object owner))
                {
                    Debug.LogWarning($"[Lexoria] Animation folder '{artName}' matches no character or enemy art name.");
                    continue;
                }

                AnimatorController controller = BuildCharacter(folder, artName);
                if (controller == null)
                {
                    continue;
                }

                var serialized = new SerializedObject(owner);
                serialized.FindProperty("_animator").objectReferenceValue = controller;
                Sprite pose = FirstIdleFrame(folder, artName);
                if (pose != null)
                {
                    serialized.FindProperty("_sprite").objectReferenceValue = pose;
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(owner);
                built++;
            }

            AssetDatabase.SaveAssets();
            if (built > 0)
            {
                Debug.Log($"[Lexoria] Built sprite animations for {built} character(s).");
            }

            return built;
        }

        /// <summary>Art file name (lower case) and display name → the data asset that uses it.</summary>
        private static Dictionary<string, Object> FindOwners()
        {
            var owners = new Dictionary<string, Object>();
            foreach (string guid in AssetDatabase.FindAssets("t:CharacterData"))
            {
                var data = AssetDatabase.LoadAssetAtPath<CharacterData>(AssetDatabase.GUIDToAssetPath(guid));
                Register(owners, data, data != null ? data.Sprite : null, data != null ? data.DisplayName : null);
            }

            foreach (string guid in AssetDatabase.FindAssets("t:EnemyData"))
            {
                var data = AssetDatabase.LoadAssetAtPath<EnemyData>(AssetDatabase.GUIDToAssetPath(guid));
                Register(owners, data, data != null ? data.Sprite : null, data != null ? data.DisplayName : null);
            }

            return owners;
        }

        /// <summary>
        /// The first Idle frame, used as the character's static pose everywhere (menus, portraits, story)
        /// so the pixel style matches the animated battle sprite.
        /// </summary>
        private static Sprite FirstIdleFrame(string folder, string artName)
        {
            string sheet = $"{folder}/Idle.png";
            if (!File.Exists(sheet))
            {
                return null;
            }

            SpriteSlicer.LoadSprites(sheet).TryGetValue($"{artName}_Idle_0", out Sprite sprite);
            return sprite;
        }

        private static void Register(Dictionary<string, Object> owners, Object data, Sprite sprite, string displayName)
        {
            if (data == null)
            {
                return;
            }

            if (sprite != null)
            {
                string spritePath = AssetDatabase.GetAssetPath(sprite);
                string key = spritePath.StartsWith(SheetRoot + "/")
                    ? Path.GetFileName(Path.GetDirectoryName(spritePath))
                    : Path.GetFileNameWithoutExtension(spritePath);
                owners[key.ToLowerInvariant()] = data;
            }

            if (!string.IsNullOrEmpty(displayName) && !owners.ContainsKey(displayName.ToLowerInvariant()))
            {
                owners[displayName.ToLowerInvariant()] = data;
            }
        }

        private static AnimatorController BuildCharacter(string folder, string artName)
        {
            string outFolder = $"{OutputRoot}/{artName}";
            ProjectPaths.EnsureFolder(outFolder);

            var clips = new Dictionary<StateSpec, AnimationClip>();
            foreach (StateSpec state in States)
            {
                string sheet = state.FileNames.Select(n => $"{folder}/{n}.png").FirstOrDefault(File.Exists);
                if (sheet == null)
                {
                    continue;
                }

                Sprite[] frames = SliceStrip(sheet, $"{artName}_{state.Name}");
                if (frames.Length == 0)
                {
                    continue;
                }

                clips[state] = BuildClip($"{outFolder}/{state.Name}.anim", frames, state.Fps, state.Loop);
            }

            StateSpec idleSpec = States[0];
            if (!clips.ContainsKey(idleSpec))
            {
                Debug.LogWarning($"[Lexoria] {folder} has no Idle.png; skipped.");
                return null;
            }

            string controllerPath = $"{outFolder}/{artName}.controller";
            AssetDatabase.DeleteAsset(controllerPath);
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            foreach (StateSpec state in States)
            {
                if (state.Trigger != null)
                {
                    controller.AddParameter(state.Trigger, AnimatorControllerParameterType.Trigger);
                }
            }

            controller.AddParameter("Moving", AnimatorControllerParameterType.Bool);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState idle = machine.AddState("Idle", new Vector3(300f, 0f, 0f));
            idle.motion = clips[idleSpec];
            machine.defaultState = idle;

            int row = 1;
            foreach (KeyValuePair<StateSpec, AnimationClip> pair in clips)
            {
                StateSpec spec = pair.Key;
                if (spec == idleSpec)
                {
                    continue;
                }

                AnimatorState state = machine.AddState(spec.Name, new Vector3(600f, row++ * 70f, 0f));
                state.motion = pair.Value;

                if (spec.Name == "Walk")
                {
                    AnimatorStateTransition toWalk = idle.AddTransition(state);
                    toWalk.AddCondition(AnimatorConditionMode.If, 0f, "Moving");
                    Instant(toWalk, false);
                    AnimatorStateTransition toIdle = state.AddTransition(idle);
                    toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "Moving");
                    Instant(toIdle, false);
                    continue;
                }

                AnimatorStateTransition enter = machine.AddAnyStateTransition(state);
                enter.AddCondition(AnimatorConditionMode.If, 0f, spec.Trigger);
                enter.canTransitionToSelf = false;
                Instant(enter, false);

                if (spec.ReturnsToIdle)
                {
                    AnimatorStateTransition back = state.AddTransition(idle);
                    Instant(back, true);
                }
            }

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void Instant(AnimatorStateTransition transition, bool exitTime)
        {
            transition.duration = 0f;
            transition.hasExitTime = exitTime;
            transition.exitTime = exitTime ? 1f : 0f;
            transition.hasFixedDuration = true;
        }

        private static AnimationClip BuildClip(string path, Sprite[] frames, float fps, bool loop)
        {
            var clip = new AnimationClip { frameRate = fps };
            EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(Image), "m_Sprite");
            var keys = new ObjectReferenceKeyframe[frames.Length + 1];
            for (int i = 0; i < frames.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = frames[i] };
            }

            // Hold the last frame for its full duration.
            keys[frames.Length] = new ObjectReferenceKeyframe { time = frames.Length / fps, value = frames[frames.Length - 1] };
            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(clip, path);
            return clip;
        }

        /// <summary>Slices a horizontal strip of square frames (frame size = strip height).</summary>
        private static Sprite[] SliceStrip(string path, string prefix)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                return new Sprite[0];
            }

            importer.GetSourceTextureWidthAndHeight(out int width, out int height);
            if (width <= 0 || height <= 0)
            {
                return new Sprite[0];
            }

            int count = Mathf.Max(1, Mathf.RoundToInt(width / (float)height));
            int frameWidth = width / count;
            var rects = new SliceRect[count];
            for (int i = 0; i < count; i++)
            {
                rects[i] = new SliceRect($"{prefix}_{i}", i * frameWidth, 0, frameWidth, height);
            }

            SpriteSlicer.Slice(path, rects);
            Dictionary<string, Sprite> sprites = SpriteSlicer.LoadSprites(path);
            var frames = new List<Sprite>(count);
            for (int i = 0; i < count; i++)
            {
                if (sprites.TryGetValue($"{prefix}_{i}", out Sprite sprite))
                {
                    frames.Add(sprite);
                }
            }

            return frames.ToArray();
        }
    }
}
