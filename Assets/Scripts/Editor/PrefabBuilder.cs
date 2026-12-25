using System.Collections.Generic;
using Lexoria.Characters;
using Lexoria.Managers;
using Lexoria.Puzzle;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lexoria.EditorTools
{
    /// <summary>Paths of every generated prefab.</summary>
    internal static class PrefabPaths
    {
        public const string Hero = ProjectPaths.Prefabs + "/Characters/Hero.prefab";
        public const string Companion = ProjectPaths.Prefabs + "/Characters/Companion.prefab";
        public const string Enemy = ProjectPaths.Prefabs + "/Enemies/Enemy.prefab";
        public const string Boss = ProjectPaths.Prefabs + "/Enemies/Boss.prefab";
        public const string LetterTile = ProjectPaths.Prefabs + "/Puzzle/LetterTile.prefab";
        public const string PuzzleBoard = ProjectPaths.Prefabs + "/Puzzle/PuzzleBoard.prefab";
        public const string HPBar = ProjectPaths.Prefabs + "/UI/HPBar.prefab";
        public const string WordDisplay = ProjectPaths.Prefabs + "/UI/WordDisplay.prefab";
        public const string SkillButton = ProjectPaths.Prefabs + "/UI/SkillButton.prefab";
        public const string PauseMenu = ProjectPaths.Prefabs + "/UI/PauseMenu.prefab";
        public const string DamageText = ProjectPaths.Prefabs + "/UI/DamageText.prefab";
        public const string Popup = ProjectPaths.Prefabs + "/UI/Popup.prefab";
        public const string Managers = ProjectPaths.Prefabs + "/Managers/Managers.prefab";
    }

    /// <summary>Builds all prefabs from code so they always match the scripts.</summary>
    internal static class PrefabBuilder
    {
        public static void BuildAll()
        {
            foreach (string folder in new[] { "Characters", "Enemies", "Puzzle", "UI", "Managers" })
            {
                ProjectPaths.EnsureFolder(ProjectPaths.Prefabs + "/" + folder);
            }

            // Whole multiples of the sprite-sheet frame so every art pixel covers the same
            // number of screen pixels: 128 px frames x3 (hero, enemies) and x2 (companions),
            // 160 px boss frames x3.
            BuildCharacter(PrefabPaths.Hero, "Hero", new Vector2(384f, 384f), true, false, ProjectLayers.TagHero);
            BuildCharacter(PrefabPaths.Companion, "Companion", new Vector2(256f, 256f), true, false, ProjectLayers.TagCompanion);
            BuildCharacter(PrefabPaths.Enemy, "Enemy", new Vector2(384f, 384f), false, false, ProjectLayers.TagEnemy);
            BuildCharacter(PrefabPaths.Boss, "Boss", new Vector2(480f, 480f), false, true, ProjectLayers.TagEnemy);
            BuildLetterTile();
            BuildPuzzleBoard();
            BuildHpBar();
            BuildWordDisplay();
            BuildSkillButton();
            BuildPauseMenu();
            BuildDamageText();
            BuildPopup();
        }

        public static T Load<T>(string path) where T : Component
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return prefab != null ? prefab.GetComponent<T>() : null;
        }

        private static GameObject Save(GameObject root, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // ---------------- Characters ----------------

        private static void BuildCharacter(string path, string name, Vector2 size, bool facesRight, bool boss, string tag)
        {
            RectTransform root = EditorUI.Rect(name, null).Center(Vector2.zero, size);
            root.gameObject.tag = tag;
            var view = root.gameObject.AddComponent<CharacterView>();

            Image aura = null;
            if (boss)
            {
                aura = EditorUI.Image("Aura", root, UiAssets.Glow, new Color(0.55f, 0.15f, 0.65f, 0.45f));
                aura.rectTransform.Center(Vector2.zero, size * 1.35f);
            }

            Image shadow = EditorUI.Image("Shadow", root, UiAssets.Glow, new Color(0f, 0f, 0f, 0.5f));
            shadow.rectTransform.Center(new Vector2(0f, -size.y * 0.46f), new Vector2(size.x * 0.75f, size.y * 0.14f));

            RectTransform body = EditorUI.Rect("Body", root).Stretch();
            Image sprite = EditorUI.Picture("Sprite", body, null);
            sprite.rectTransform.Stretch();
            var motion = sprite.gameObject.AddComponent<SpriteMotion>();
            EditorUI.SetBool(motion, "_facesRight", facesRight);
            if (boss)
            {
                EditorUI.SetFloat(motion, "_breathPeriod", 2.2f);
                EditorUI.SetFloat(motion, "_swayAmount", 0.02f);
            }

            EditorUI.Wire(view, "_body", body);
            EditorUI.Wire(view, "_motion", motion);
            var animator = sprite.gameObject.AddComponent<Animator>();
            animator.enabled = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            EditorUI.Wire(view, "_animator", animator);
            EditorUI.Wire(view, "_image", sprite);
            EditorUI.Wire(view, "_shadow", shadow);
            EditorUI.Wire(view, "_aura", aura);
            EditorUI.SetBool(view, "_facesRight", facesRight);

            if (boss)
            {
                Text seals = EditorUI.Label("Seals", root, string.Empty, 40, new Color(0.85f, 0.6f, 1f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
                seals.rectTransform.Center(new Vector2(0f, -size.y * 0.5f - 30f), new Vector2(400f, 50f));
                EditorUI.Wire(view, "_sealsLabel", seals);
            }

            Save(root.gameObject, path);
        }

        // ---------------- Puzzle ----------------

        private static void BuildLetterTile()
        {
            RectTransform root = EditorUI.Rect("LetterTile", null).Center(Vector2.zero, new Vector2(150f, 150f));
            var tile = root.gameObject.AddComponent<LetterTile>();

            Image selection = EditorUI.Panel("Selection", root, BoardManager.SelectValid);
            selection.rectTransform.Stretch(-10f);
            selection.enabled = false;

            Image letter = EditorUI.Picture("Letter", root, null);
            letter.rectTransform.Stretch();

            Text fallback = EditorUI.Label("Fallback", root, "A", 82, new Color(0.22f, 0.15f, 0.08f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold, false);
            fallback.rectTransform.Stretch();

            Text qu = EditorUI.Label("Qu", root, "u", 46, new Color(0.35f, 0.2f, 0.05f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold, false);
            qu.rectTransform.Center(new Vector2(37f, -31f), new Vector2(46f, 52f));
            var quOutline = qu.gameObject.AddComponent<Outline>();
            quOutline.effectColor = new Color(1f, 0.9f, 0.6f, 0.9f);
            quOutline.effectDistance = new Vector2(2f, -2f);

            Text value = EditorUI.Label("Value", root, string.Empty, 26, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            value.rectTransform.Center(new Vector2(52f, 52f), new Vector2(38f, 38f));

            Image badge = EditorUI.Image("Badge", root, UiAssets.Knob, new Color(0.95f, 0.6f, 0.1f, 1f));
            badge.rectTransform.Center(new Vector2(-52f, 52f), new Vector2(42f, 42f));
            Text badgeLabel = EditorUI.Label("BadgeLabel", badge.transform, "+", 32, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            badgeLabel.rectTransform.Stretch();
            badge.gameObject.SetActive(false);

            EditorUI.Wire(tile, "_letterImage", letter);
            EditorUI.Wire(tile, "_fallbackLabel", fallback);
            EditorUI.Wire(tile, "_quLabel", qu);
            EditorUI.Wire(tile, "_selectionFrame", selection);
            EditorUI.Wire(tile, "_modifierBadge", badge);
            EditorUI.Wire(tile, "_modifierLabel", badgeLabel);
            EditorUI.Wire(tile, "_valueLabel", value);
            Save(root.gameObject, PrefabPaths.LetterTile);
        }

        private static void BuildPuzzleBoard()
        {
            RectTransform root = EditorUI.Rect("PuzzleBoard", null).Center(Vector2.zero, new Vector2(650f, 650f));
            root.gameObject.tag = ProjectLayers.TagBoard;
            Image backdrop = EditorUI.Panel("Backdrop", root, new Color(0.08f, 0.06f, 0.12f, 0.72f));
            backdrop.rectTransform.Stretch();
            EditorUI.Frame(root, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.85f), 6f);
            RectTransform tiles = EditorUI.Rect("Tiles", root).Center(Vector2.zero, Vector2.zero);
            var board = root.gameObject.AddComponent<PuzzleBoard>();
            EditorUI.Wire(board, "_tilePrefab", Load<LetterTile>(PrefabPaths.LetterTile));
            EditorUI.Wire(board, "_tileRoot", tiles);
            EditorUI.SetFloat(board, "_cellSize", 150f);
            EditorUI.SetFloat(board, "_spacing", 10f);
            Save(root.gameObject, PrefabPaths.PuzzleBoard);
        }

        // ---------------- UI ----------------

        private static void BuildHpBar()
        {
            Dictionary<string, Sprite> sprites = SpriteSlicer.LoadSprites(ProjectPaths.HeartBar);
            sprites.TryGetValue("HeartBar_Empty", out Sprite frameSprite);
            sprites.TryGetValue("Heart_Full", out Sprite full);
            sprites.TryGetValue("Heart_Half", out Sprite half);
            sprites.TryGetValue("Heart_Empty", out Sprite empty);

            var size = new Vector2(440f, 89f);
            RectTransform root = EditorUI.Rect("HPBar", null).Center(Vector2.zero, size);
            var bar = root.gameObject.AddComponent<HPBar>();

            Image frame = EditorUI.Image("Frame", root, frameSprite, frameSprite != null ? Color.white : Palette.Ink);
            frame.type = Image.Type.Simple;
            frame.rectTransform.Stretch();

            // Dark track behind the fill so the empty heart outlines of the frame art do not show through.
            Image fillBack = EditorUI.Image("FillBack", root, UiAssets.White, new Color(0.1f, 0.05f, 0.07f, 1f));
            fillBack.rectTransform.StretchAnchors(new Vector2(0.03f, 0.14f), new Vector2(0.97f, 0.86f));
            Image trail = EditorUI.Filled("Trail", root, Palette.HpTrail, Image.FillMethod.Horizontal);
            trail.rectTransform.StretchAnchors(new Vector2(0.045f, 0.2f), new Vector2(0.955f, 0.8f));
            Image fill = EditorUI.Filled("Fill", root, Palette.HpRed, Image.FillMethod.Horizontal);
            fill.rectTransform.StretchAnchors(new Vector2(0.045f, 0.2f), new Vector2(0.955f, 0.8f));

            float[] centers = { 0.142f, 0.323f, 0.501f, 0.679f, 0.860f };
            var hearts = new Object[centers.Length];
            for (int i = 0; i < centers.Length; i++)
            {
                Image heart = EditorUI.Picture("Heart" + (i + 1), root, full);
                heart.rectTransform.Place(new Vector2(centers[i], 0.5f), Vector2.zero, new Vector2(70f, 63f));
                hearts[i] = heart;
            }

            Text value = EditorUI.Label("Value", root, "100 / 100", 24, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            value.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, -20f), new Vector2(300f, 34f));
            Text displayName = EditorUI.Label("Name", root, "Name", 30, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            displayName.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0f, 24f), new Vector2(440f, 40f));

            EditorUI.WireArray(bar, "_hearts", hearts);
            EditorUI.Wire(bar, "_heartFull", full);
            EditorUI.Wire(bar, "_heartHalf", half);
            EditorUI.Wire(bar, "_heartEmpty", empty);
            EditorUI.Wire(bar, "_fill", fill);
            EditorUI.Wire(bar, "_trail", trail);
            EditorUI.Wire(bar, "_fillBack", fillBack);
            EditorUI.Wire(bar, "_valueLabel", value);
            EditorUI.Wire(bar, "_nameLabel", displayName);
            Save(root.gameObject, PrefabPaths.HPBar);
        }

        private static void BuildWordDisplay()
        {
            Image panel = EditorUI.Panel("WordDisplay", null, Palette.Ink);
            panel.rectTransform.Center(Vector2.zero, new Vector2(780f, 120f));
            var display = panel.gameObject.AddComponent<WordDisplay>();
            EditorUI.Frame(panel.transform, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.9f), 4f);
            Text word = EditorUI.Label("Word", panel.transform, "...", 56, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            word.rectTransform.Center(new Vector2(0f, 14f), new Vector2(760f, 70f));
            Text info = EditorUI.Label("Info", panel.transform, string.Empty, 24, Palette.Gold);
            info.rectTransform.Center(new Vector2(0f, -36f), new Vector2(760f, 34f));
            Text category = EditorUI.Label("Category", panel.transform, string.Empty, 22, Palette.TealLight, TextAnchor.MiddleRight, FontStyle.Bold);
            category.rectTransform.Center(new Vector2(170f, -36f), new Vector2(400f, 34f));
            EditorUI.Wire(display, "_panel", panel);
            EditorUI.Wire(display, "_wordLabel", word);
            EditorUI.Wire(display, "_infoLabel", info);
            EditorUI.Wire(display, "_categoryLabel", category);
            Save(panel.gameObject, PrefabPaths.WordDisplay);
        }

        private static void BuildSkillButton()
        {
            RectTransform root = EditorUI.Rect("SkillButton", null).Center(Vector2.zero, new Vector2(92f, 136f));
            var skill = root.gameObject.AddComponent<SkillButton>();

            Image frame = EditorUI.Panel("Frame", root, Palette.Gold, true);
            frame.rectTransform.Place(new Vector2(0.5f, 1f), new Vector2(0f, -46f), new Vector2(92f, 92f));
            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            frame.gameObject.AddComponent<UIButtonSound>();

            Image inner = EditorUI.Panel("Inner", frame.transform, new Color(0.12f, 0.1f, 0.16f, 1f));
            inner.rectTransform.Stretch(5f);
            Image portrait = EditorUI.Picture("Portrait", frame.transform, null);
            portrait.rectTransform.Stretch(6f);
            Image cooldown = EditorUI.Filled("Cooldown", frame.transform, new Color(0f, 0f, 0f, 0.65f), Image.FillMethod.Radial360, 2);
            cooldown.rectTransform.Stretch(5f);
            cooldown.fillAmount = 0f;
            Text cooldownText = EditorUI.Label("CooldownText", frame.transform, string.Empty, 40, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            cooldownText.rectTransform.Stretch();

            Text label = EditorUI.Label("Name", root, "Skill", 16, Palette.Parchment, TextAnchor.UpperCenter, FontStyle.Bold);
            label.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(110f, 40f));
            label.lineSpacing = 0.85f;

            Image guardian = EditorUI.Image("Guardian", root, UiAssets.Knob, new Color(1f, 1f, 1f, 0.25f), true);
            guardian.rectTransform.Place(new Vector2(1f, 1f), new Vector2(-6f, -6f), new Vector2(34f, 34f));
            var guardianButton = guardian.gameObject.AddComponent<Button>();
            guardianButton.targetGraphic = guardian;
            guardian.gameObject.AddComponent<UIButtonSound>();
            Text guardianLabel = EditorUI.Label("G", guardian.transform, "G", 20, new Color(0.15f, 0.1f, 0.05f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold, false);
            guardianLabel.rectTransform.Stretch();

            EditorUI.Wire(skill, "_button", button);
            EditorUI.Wire(skill, "_frame", frame);
            EditorUI.Wire(skill, "_portrait", portrait);
            EditorUI.Wire(skill, "_cooldownOverlay", cooldown);
            EditorUI.Wire(skill, "_cooldownLabel", cooldownText);
            EditorUI.Wire(skill, "_nameLabel", label);
            EditorUI.Wire(skill, "_guardianButton", guardianButton);
            EditorUI.Wire(skill, "_guardianMarker", guardian);
            Save(root.gameObject, PrefabPaths.SkillButton);
        }

        private static void BuildPauseMenu()
        {
            Image dim = EditorUI.Image("PauseMenu", null, null, Palette.Dim, true);
            dim.rectTransform.Stretch();
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            var pause = dim.gameObject.AddComponent<PauseMenu>();

            Image panel = EditorUI.Panel("Panel", dim.transform, Palette.Ink, true);
            panel.rectTransform.Center(Vector2.zero, new Vector2(600f, 670f));
            Image border = EditorUI.Panel("Border", panel.transform, Palette.Gold);
            border.rectTransform.Stretch(-6f);
            Image inner = EditorUI.Panel("Inner", panel.transform, Palette.Ink);
            inner.rectTransform.Stretch();

            Text title = EditorUI.LocLabel("Title", panel.transform, "pause.title", 64, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 245f), new Vector2(560f, 90f));
            Button resume = EditorUI.Button("Resume", panel.transform, "pause.resume", new Vector2(0f, 120f), new Vector2(420f, 90f), true);
            Button howTo = EditorUI.Button("HowToPlay", panel.transform, "pause.howto", new Vector2(0f, 10f), new Vector2(420f, 90f), false);
            Button restart = EditorUI.Button("Restart", panel.transform, "pause.restart", new Vector2(0f, -100f), new Vector2(420f, 90f), false);
            Button menu = EditorUI.Button("MainMenu", panel.transform, "pause.menu", new Vector2(0f, -210f), new Vector2(420f, 90f), false);

            EditorUI.Wire(pause, "_group", group);
            EditorUI.Wire(pause, "_panel", panel.rectTransform);
            EditorUI.Wire(pause, "_resumeButton", resume);
            EditorUI.Wire(pause, "_restartButton", restart);
            EditorUI.Wire(pause, "_menuButton", menu);
            EditorUI.Wire(pause, "_howToButton", howTo);
            Save(dim.gameObject, PrefabPaths.PauseMenu);
        }

        private static void BuildDamageText()
        {
            RectTransform root = EditorUI.Rect("DamageText", null).Center(Vector2.zero, new Vector2(420f, 90f));
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            Text label = EditorUI.Label("Label", root, "0", 56, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            label.rectTransform.Stretch();
            var damage = root.gameObject.AddComponent<DamageText>();
            EditorUI.Wire(damage, "_label", label);
            EditorUI.Wire(damage, "_group", group);
            Save(root.gameObject, PrefabPaths.DamageText);
        }

        private static void BuildPopup()
        {
            Image dim = EditorUI.Image("Popup", null, null, Palette.Dim, true);
            dim.rectTransform.Stretch();
            var group = dim.gameObject.AddComponent<CanvasGroup>();
            var popup = dim.gameObject.AddComponent<Popup>();

            Image panel = EditorUI.Panel("Panel", dim.transform, Palette.Ink);
            panel.rectTransform.Center(Vector2.zero, new Vector2(780f, 420f));
            Image border = EditorUI.Panel("Border", panel.transform, Palette.Gold);
            border.rectTransform.Stretch(-6f);
            border.transform.SetAsFirstSibling();
            Image inner = EditorUI.Panel("Inner", panel.transform, Palette.Ink);
            inner.rectTransform.Stretch();
            inner.transform.SetSiblingIndex(1);

            Text title = EditorUI.Label("Title", panel.transform, "Title", 48, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 140f), new Vector2(720f, 70f));
            Text message = EditorUI.Label("Message", panel.transform, "Message", 32, Palette.Parchment);
            message.rectTransform.Center(new Vector2(0f, 20f), new Vector2(700f, 160f));
            Button confirm = EditorUI.Button("Confirm", panel.transform, null, new Vector2(170f, -140f), new Vector2(300f, 84f), true, out Text confirmLabel);
            Button cancel = EditorUI.Button("Cancel", panel.transform, null, new Vector2(-170f, -140f), new Vector2(300f, 84f), false, out Text cancelLabel);

            EditorUI.Wire(popup, "_group", group);
            EditorUI.Wire(popup, "_panel", panel.rectTransform);
            EditorUI.Wire(popup, "_title", title);
            EditorUI.Wire(popup, "_message", message);
            EditorUI.Wire(popup, "_confirmButton", confirm);
            EditorUI.Wire(popup, "_confirmLabel", confirmLabel);
            EditorUI.Wire(popup, "_cancelButton", cancel);
            EditorUI.Wire(popup, "_cancelLabel", cancelLabel);
            Save(dim.gameObject, PrefabPaths.Popup);
        }

        // ---------------- Managers ----------------

        /// <summary>Persistent managers: spawned once by GameBootstrap from the GameDatabase.</summary>
        public static GameObject BuildManagers(Object database)
        {
            var root = new GameObject("Managers");
            root.tag = ProjectLayers.TagManagers;
            root.AddComponent<GameManager>();
            root.AddComponent<Managers.SceneManager>();
            var resources = root.AddComponent<ResourceManager>();
            root.AddComponent<SaveManager>();
            root.AddComponent<InputManager>();
            var audio = root.AddComponent<AudioManager>();
            root.AddComponent<DictionaryManager>();
            root.AddComponent<AnimationManager>();
            var ui = root.AddComponent<UIManager>();

            EditorUI.Wire(audio, "_musicSource", LoopSource(root, true));
            EditorUI.Wire(audio, "_musicSourceB", LoopSource(root, true));
            EditorUI.Wire(audio, "_ambienceSource", LoopSource(root, true));
            EditorUI.Wire(audio, "_sfxSource", LoopSource(root, false));
            EditorUI.Wire(audio, "_menuMusic", AudioAssets.Music("Menu Theme"));
            EditorUI.Wire(audio, "_battleMusic", AudioAssets.Music("Battle Theme"));
            EditorUI.Wire(audio, "_bossMusic", AudioAssets.Music("Boss Theme"));
            EditorUI.Wire(audio, "_endingMusic", AudioAssets.Music("Ending Theme"));
            AudioAssets.WireSfx(audio);
            EditorUI.Wire(resources, "_database", database);

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            eventSystem.transform.SetParent(root.transform, false);
            AddInputModule(eventSystem);

            var canvasGo = new GameObject("OverlayCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = 5;
            canvasGo.transform.SetParent(root.transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000;
            ConfigureScaler(canvasGo.GetComponent<CanvasScaler>());

            RectTransform popupRoot = EditorUI.Rect("PopupRoot", canvasGo.transform).Stretch();

            RectTransform toast = EditorUI.Rect("Toast", canvasGo.transform).Place(new Vector2(0.5f, 0f), new Vector2(0f, 140f), new Vector2(900f, 80f));
            var toastGroup = toast.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;
            Image toastPanel = EditorUI.Panel("Panel", toast, Palette.Ink);
            toastPanel.rectTransform.Stretch();
            Text toastText = EditorUI.Label("Text", toast, string.Empty, 30, Palette.Parchment);
            toastText.rectTransform.Stretch(10f);

            Image fader = EditorUI.Image("Fader", canvasGo.transform, null, Color.black, true);
            fader.rectTransform.Stretch();
            var faderGroup = fader.gameObject.AddComponent<CanvasGroup>();
            faderGroup.alpha = 1f;

            EditorUI.Wire(ui, "_fader", faderGroup);
            EditorUI.Wire(ui, "_popupRoot", popupRoot);
            EditorUI.Wire(ui, "_popupPrefab", Load<Popup>(PrefabPaths.Popup));
            EditorUI.Wire(ui, "_toastGroup", toastGroup);
            EditorUI.Wire(ui, "_toastText", toastText);

            return Save(root, PrefabPaths.Managers);
        }

        private static AudioSource LoopSource(GameObject root, bool loop)
        {
            var source = root.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }

        public static void ConfigureScaler(CanvasScaler scaler)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            // Expand: the canvas is never smaller than 1920x1080 in either direction, so every
            // layout made for 16:9 fits on 16:10, 4:3, ultrawide and phone screens without overlap;
            // the extra room goes to the edges.
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        /// <summary>Input System UI module when the new Input System is active, the legacy module otherwise.</summary>
        private static void AddInputModule(GameObject eventSystem)
        {
#if ENABLE_INPUT_SYSTEM
            System.Type moduleType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (moduleType != null)
            {
                eventSystem.AddComponent(moduleType);
                return;
            }
#endif
            eventSystem.AddComponent<StandaloneInputModule>();
        }
    }
}
