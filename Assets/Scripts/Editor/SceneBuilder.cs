using Lexoria.Characters;
using Lexoria.Managers;
using Lexoria.Puzzle;
using Lexoria.Story;
using Lexoria.UI;
using Lexoria.Utilities;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Builds the nine scenes. Each scene has a camera and one canvas; the
    /// persistent Managers (with the EventSystem) are spawned at runtime.
    /// </summary>
    internal static class SceneBuilder
    {
        public static string ScenePath(string sceneName)
        {
            return $"{ProjectPaths.Scenes}/{sceneName}.unity";
        }

        public static void BuildAll()
        {
            ProjectPaths.EnsureFolder(ProjectPaths.Scenes);
            BuildLoading();
            BuildMainMenu();
            BuildChapterSelect();
            BuildSettings();
            BuildBattle();
            BuildVictory();
            BuildGameOver();
            BuildDictionary();
            BuildCredits();
        }

        // ---------------- Common ----------------

        private static RectTransform NewScene(string sceneName, Color background)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cameraGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 0f, -10f);
            var camera = cameraGo.GetComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 100f;

            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = 5;
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 10f;
            canvas.sortingLayerName = ProjectLayers.SortUI;
            PrefabBuilder.ConfigureScaler(canvasGo.GetComponent<CanvasScaler>());
            return (RectTransform)canvasGo.transform;
        }

        private static void SaveScene(string sceneName)
        {
            Scene scene = EditorSceneManager.GetActiveScene();
            EditorSceneManager.SaveScene(scene, ScenePath(sceneName));
        }

        private static T Spawn<T>(string prefabPath, Transform parent, string name = null) where T : Component
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            if (!string.IsNullOrEmpty(name))
            {
                instance.name = name;
            }

            return instance.GetComponent<T>();
        }

        private static Sprite Background(int chapterIndex)
        {
            return ProjectPaths.ChapterBackground(chapterIndex);
        }

        private static Sprite CharacterArt(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{ProjectPaths.ArtCharacters}/{name}.png");
        }

        private static Image Dim(Transform parent, float alpha)
        {
            Image dim = EditorUI.Image("Dim", parent, null, new Color(0.03f, 0.02f, 0.06f, alpha));
            dim.rectTransform.Stretch();
            return dim;
        }

        private static Text Title(Transform parent, string text, Vector2 position, int size)
        {
            Text title = EditorUI.Label("Title", parent, text, size, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(position, new Vector2(1400f, size * 1.4f));
            var shadow = title.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.3f, 0.1f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(4f, -5f);
            return title;
        }

        private static Image FramedPanel(string name, Transform parent, Vector2 position, Vector2 size)
        {
            Image holder = EditorUI.Panel(name, parent, Palette.Ink, true);
            holder.rectTransform.Center(position, size);
            Image border = EditorUI.Panel("Border", holder.transform, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.9f));
            border.rectTransform.Stretch(-5f);
            Image inner = EditorUI.Panel("Inner", holder.transform, Palette.Ink);
            inner.rectTransform.Stretch();
            return holder;
        }

        // ---------------- Loading ----------------

        private static void BuildLoading()
        {
            RectTransform canvas = NewScene(SceneNames.Loading, Color.black);
            EditorUI.Background(canvas, Background(4), 1.02f);
            Dim(canvas, 0.55f);
            Title(canvas, "LEXORIA", new Vector2(0f, 170f), 150);
            Text subtitle = EditorUI.LocLabel("Subtitle", canvas, "menu.subtitle", 48, Palette.Parchment);
            subtitle.rectTransform.Center(new Vector2(0f, 50f), new Vector2(1200f, 70f));

            Image spinner = EditorUI.Image("Spinner", canvas, UiAssets.Glow, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.8f));
            spinner.rectTransform.Center(new Vector2(0f, -110f), new Vector2(90f, 90f));
            Image spinnerDot = EditorUI.Image("Dot", spinner.transform, UiAssets.Knob, Palette.Parchment);
            spinnerDot.rectTransform.Center(new Vector2(0f, 34f), new Vector2(20f, 20f));

            Text loadingTitle = EditorUI.LocLabel("LoadingTitle", canvas, "loading.title", 30, Palette.Parchment);
            loadingTitle.rectTransform.Center(new Vector2(0f, -210f), new Vector2(1200f, 44f));
            Image barBack = EditorUI.Panel("ProgressBack", canvas, new Color(0.05f, 0.04f, 0.08f, 0.9f));
            barBack.rectTransform.Center(new Vector2(0f, -265f), new Vector2(900f, 30f));
            Image barFill = EditorUI.Filled("ProgressFill", barBack.transform, Palette.Gold, Image.FillMethod.Horizontal);
            barFill.rectTransform.Stretch(4f);
            barFill.fillAmount = 0f;
            Text percent = EditorUI.Label("Percent", canvas, "0%", 26, Palette.Gold);
            percent.rectTransform.Center(new Vector2(0f, -310f), new Vector2(300f, 40f));
            Text tip = EditorUI.Label("Tip", canvas, string.Empty, 28, Palette.TealLight);
            tip.rectTransform.Center(new Vector2(0f, -420f), new Vector2(1400f, 80f));

            var screen = new GameObject("LoadingScreen").AddComponent<LoadingScreen>();
            EditorUI.Wire(screen, "_progressFill", barFill);
            EditorUI.Wire(screen, "_percentLabel", percent);
            EditorUI.Wire(screen, "_tipLabel", tip);
            EditorUI.Wire(screen, "_spinner", spinner.rectTransform);
            SaveScene(SceneNames.Loading);
        }

        // ---------------- Main Menu ----------------

        private static void BuildMainMenu()
        {
            RectTransform canvas = NewScene(SceneNames.MainMenu, Color.black);
            EditorUI.Background(canvas, Background(0), 1.02f);
            Image dim = Dim(canvas, 0.35f);
            dim.color = new Color(0.03f, 0.02f, 0.06f, 0.35f);

            RectTransform heroHolder = EditorUI.Rect("Hero", canvas).Place(new Vector2(0f, 0.5f), new Vector2(470f, -60f), new Vector2(640f, 640f));
            RectTransform heroBody = EditorUI.Rect("Body", heroHolder).Stretch();
            Image shadow = EditorUI.Image("Shadow", heroHolder, UiAssets.Glow, new Color(0f, 0f, 0f, 0.55f));
            shadow.rectTransform.Center(new Vector2(0f, -300f), new Vector2(460f, 80f));
            shadow.transform.SetAsFirstSibling();
            EditorUI.Picture("Sprite", heroBody, CharacterArt("Karakter Utama")).rectTransform.Stretch();

            RectTransform companionHolder = EditorUI.Rect("Fang", canvas).Place(new Vector2(0f, 0.5f), new Vector2(200f, -230f), new Vector2(300f, 300f));
            EditorUI.Picture("Sprite", companionHolder, CharacterArt("Fang")).rectTransform.Stretch();
            companionHolder.SetSiblingIndex(heroHolder.GetSiblingIndex());

            RectTransform titleBlock = EditorUI.Rect("TitleBlock", canvas).Place(new Vector2(0.5f, 0.5f), new Vector2(330f, 250f), new Vector2(1000f, 300f));
            Title(titleBlock, "LEXORIA", new Vector2(0f, 40f), 160);
            Text subtitle = EditorUI.LocLabel("Subtitle", titleBlock, "menu.subtitle", 52, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            subtitle.rectTransform.Center(new Vector2(0f, -85f), new Vector2(900f, 70f));

            Text level = EditorUI.Label("Level", canvas, string.Empty, 26, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            level.rectTransform.Center(new Vector2(330f, 95f), new Vector2(700f, 40f));
            Button continueRun = EditorUI.Button("Continue", canvas, null, new Vector2(330f, 30f), new Vector2(480f, 90f), true, out Text continueLabel);
            Button play = EditorUI.Button("Play", canvas, "menu.play", new Vector2(330f, -72f), new Vector2(480f, 90f), true);
            Button dictionary = EditorUI.Button("Dictionary", canvas, "menu.dictionary", new Vector2(210f, -170f), new Vector2(236f, 82f), false);
            Button howTo = EditorUI.Button("HowToPlay", canvas, "menu.howto", new Vector2(450f, -170f), new Vector2(236f, 82f), false);
            Button settings = EditorUI.Button("Settings", canvas, "menu.settings", new Vector2(330f, -262f), new Vector2(480f, 82f), false);
            Button credits = EditorUI.Button("Credits", canvas, "menu.credits", new Vector2(210f, -354f), new Vector2(236f, 78f), false);
            Button quit = EditorUI.Button("Quit", canvas, "menu.quit", new Vector2(450f, -354f), new Vector2(236f, 78f), false);

            Text version = EditorUI.Label("Version", canvas, "v1.0", 22, new Color(1f, 1f, 1f, 0.6f), TextAnchor.LowerRight);
            version.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-170f, 30f), new Vector2(300f, 40f));

            TutorialGuide guide = BuildGuide(canvas, new[]
            {
                Step("welcome", null), Step("board", null), Step("word", null), Step("attack", null), Step("scramble", null),
                Step("hint", null), Step("potion", null), Step("intent", null), Step("secret", null), Step("burst", null),
                Step("skills", null), Step("ready", null)
            });

            var screen = new GameObject("MainMenuScreen").AddComponent<MainMenuScreen>();
            EditorUI.Wire(screen, "_howToButton", howTo);
            EditorUI.Wire(screen, "_guide", guide);
            EditorUI.Wire(screen, "_playButton", play);
            EditorUI.Wire(screen, "_continueButton", continueRun);
            EditorUI.Wire(screen, "_continueLabel", continueLabel);
            EditorUI.Wire(screen, "_dictionaryButton", dictionary);
            EditorUI.Wire(screen, "_creditsButton", credits);
            EditorUI.Wire(screen, "_levelLabel", level);
            EditorUI.Wire(screen, "_settingsButton", settings);
            EditorUI.Wire(screen, "_quitButton", quit);
            EditorUI.Wire(screen, "_heroBody", heroBody);
            EditorUI.Wire(screen, "_titleBlock", titleBlock);
            EditorUI.Wire(screen, "_versionLabel", version);
            SaveScene(SceneNames.MainMenu);
        }

        // ---------------- Chapter Select ----------------

        private static void BuildChapterSelect()
        {
            RectTransform canvas = NewScene(SceneNames.ChapterSelect, Color.black);
            EditorUI.Background(canvas, Background(1), 1.02f);
            Dim(canvas, 0.6f);
            Text title = EditorUI.LocLabel("Title", canvas, "chapters.title", 72, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 430f), new Vector2(1400f, 100f));

            var cards = new Object[5];
            for (int i = 0; i < 5; i++)
            {
                cards[i] = BuildChapterCard(canvas, i, new Vector2(-704f + 352f * i, -20f));
            }

            Button back = EditorUI.Button("Back", canvas, "common.back", Vector2.zero, new Vector2(280f, 84f), false);
            ((RectTransform)back.transform).Place(new Vector2(0f, 0f), new Vector2(190f, 70f), new Vector2(280f, 84f));

            Text pages = EditorUI.Label("BookPages", canvas, string.Empty, 32, Palette.TealLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            pages.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(900f, 50f));

            var screen = new GameObject("ChapterSelectScreen").AddComponent<ChapterSelectScreen>();
            EditorUI.WireArray(screen, "_cards", cards);
            EditorUI.Wire(screen, "_pagesLabel", pages);
            EditorUI.Wire(screen, "_backButton", back);
            SaveScene(SceneNames.ChapterSelect);
        }

        private static ChapterCard BuildChapterCard(Transform parent, int index, Vector2 position)
        {
            Image frame = EditorUI.Panel("Chapter" + (index + 1), parent, Palette.Gold, true);
            frame.rectTransform.Center(position, new Vector2(332f, 600f));
            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            frame.gameObject.AddComponent<UIButtonSound>();
            Image inner = EditorUI.Panel("Inner", frame.transform, Palette.Ink);
            inner.rectTransform.Stretch(5f);

            RectTransform thumbHolder = EditorUI.Rect("ThumbnailMask", frame.transform).Place(new Vector2(0.5f, 1f), new Vector2(0f, -165f), new Vector2(312f, 310f));
            thumbHolder.gameObject.AddComponent<RectMask2D>();
            Image thumb = EditorUI.Image("Thumbnail", thumbHolder, Background(index), Color.white);
            thumb.rectTransform.Stretch();
            thumb.preserveAspect = false;

            Image boss = EditorUI.Picture("Boss", frame.transform, null);
            boss.rectTransform.Center(new Vector2(0f, 30f), new Vector2(230f, 230f));

            Text number = EditorUI.Label("Number", frame.transform, "Chapter " + (index + 1), 32, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            number.rectTransform.Center(new Vector2(0f, -125f), new Vector2(310f, 44f));
            Text chapterTitle = EditorUI.Label("ChapterTitle", frame.transform, Loc.Get("chapter." + (index + 1)), 28, Palette.Parchment);
            chapterTitle.rectTransform.Center(new Vector2(0f, -190f), new Vector2(300f, 80f));
            Text status = EditorUI.Label("Status", frame.transform, string.Empty, 24, Palette.TealLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            status.rectTransform.Center(new Vector2(0f, -258f), new Vector2(300f, 36f));

            Image lockOverlay = EditorUI.Panel("Lock", frame.transform, new Color(0f, 0f, 0f, 0.6f));
            lockOverlay.rectTransform.Stretch(5f);
            Text lockLabel = EditorUI.LocLabel("LockLabel", lockOverlay.transform, "chapters.locked", 40, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            lockLabel.rectTransform.Center(new Vector2(0f, 120f), new Vector2(300f, 60f));
            lockOverlay.gameObject.SetActive(index > 0);

            var card = frame.gameObject.AddComponent<ChapterCard>();
            EditorUI.Wire(card, "_button", button);
            EditorUI.Wire(card, "_thumbnail", thumb);
            EditorUI.Wire(card, "_bossImage", boss);
            EditorUI.Wire(card, "_numberLabel", number);
            EditorUI.Wire(card, "_titleLabel", chapterTitle);
            EditorUI.Wire(card, "_statusLabel", status);
            EditorUI.Wire(card, "_lockOverlay", lockOverlay.gameObject);
            return card;
        }

        // ---------------- Settings ----------------

        private static void BuildSettings()
        {
            RectTransform canvas = NewScene(SceneNames.Settings, Color.black);
            EditorUI.Background(canvas, Background(2), 1.02f);
            Dim(canvas, 0.6f);
            Image panel = FramedPanel("Panel", canvas, new Vector2(0f, -10f), new Vector2(1500f, 900f));
            Text title = EditorUI.LocLabel("Title", panel.transform, "settings.title", 68, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 375f), new Vector2(900f, 90f));

            // Left column: audio, language, Relaxed Mode.
            const float leftLabel = -580f;
            SettingLabel(panel.transform, "MusicLabel", "settings.music", new Vector2(leftLabel, 240f));
            Slider music = EditorUI.Slider("MusicSlider", panel.transform, new Vector2(-270f, 240f), new Vector2(300f, 40f));
            Text musicValue = EditorUI.Label("MusicValue", panel.transform, "70%", 30, Palette.Gold, TextAnchor.MiddleLeft);
            musicValue.rectTransform.Center(new Vector2(-60f, 240f), new Vector2(100f, 50f));

            SettingLabel(panel.transform, "SfxLabel", "settings.sfx", new Vector2(leftLabel, 130f));
            Slider sfx = EditorUI.Slider("SfxSlider", panel.transform, new Vector2(-270f, 130f), new Vector2(300f, 40f));
            Text sfxValue = EditorUI.Label("SfxValue", panel.transform, "80%", 30, Palette.Gold, TextAnchor.MiddleLeft);
            sfxValue.rectTransform.Center(new Vector2(-60f, 130f), new Vector2(100f, 50f));

            Button language = SettingButton(panel.transform, "Language", "settings.language", new Vector2(leftLabel, 20f), out Text languageValue);
            Button relaxed = SettingButton(panel.transform, "Relaxed", "settings.relaxed", new Vector2(leftLabel, -90f), out Text relaxedValue);
            Button guideToggle = SettingButton(panel.transform, "Guide", "settings.guide", new Vector2(leftLabel, -200f), out Text guideValue);

            // Right column: story text and display.
            const float rightLabel = 170f;
            Button textSize = SettingButton(panel.transform, "TextSize", "settings.textsize", new Vector2(rightLabel, 240f), out Text textSizeValue);
            Button textSpeed = SettingButton(panel.transform, "TextSpeed", "settings.textspeed", new Vector2(rightLabel, 130f), out Text textSpeedValue);
            Button fullscreen = SettingButton(panel.transform, "Fullscreen", "settings.fullscreen", new Vector2(rightLabel, 20f), out Text fullscreenValue);
            Button resolution = SettingButton(panel.transform, "Resolution", "settings.resolution", new Vector2(rightLabel, -90f), out Text resolutionValue);
            Button vsync = SettingButton(panel.transform, "VSync", "settings.vsync", new Vector2(rightLabel, -200f), out Text vsyncValue);

            Button reset = EditorUI.Button("ResetProgress", panel.transform, "settings.reset", new Vector2(-270f, -340f), new Vector2(440f, 84f), false);
            reset.GetComponent<Image>().color = Palette.SealRed;
            Button back = EditorUI.Button("Back", panel.transform, "common.back", new Vector2(270f, -340f), new Vector2(440f, 90f), true);

            var screen = new GameObject("SettingsScreen").AddComponent<SettingsScreen>();
            EditorUI.Wire(screen, "_musicSlider", music);
            EditorUI.Wire(screen, "_sfxSlider", sfx);
            EditorUI.Wire(screen, "_musicValue", musicValue);
            EditorUI.Wire(screen, "_sfxValue", sfxValue);
            EditorUI.Wire(screen, "_languageButton", language);
            EditorUI.Wire(screen, "_languageValue", languageValue);
            EditorUI.Wire(screen, "_relaxedButton", relaxed);
            EditorUI.Wire(screen, "_relaxedValue", relaxedValue);
            EditorUI.Wire(screen, "_textSizeButton", textSize);
            EditorUI.Wire(screen, "_textSizeValue", textSizeValue);
            EditorUI.Wire(screen, "_textSpeedButton", textSpeed);
            EditorUI.Wire(screen, "_textSpeedValue", textSpeedValue);
            EditorUI.Wire(screen, "_fullscreenButton", fullscreen);
            EditorUI.Wire(screen, "_fullscreenValue", fullscreenValue);
            EditorUI.Wire(screen, "_resolutionButton", resolution);
            EditorUI.Wire(screen, "_resolutionValue", resolutionValue);
            EditorUI.Wire(screen, "_vsyncButton", vsync);
            EditorUI.Wire(screen, "_vsyncValue", vsyncValue);
            EditorUI.Wire(screen, "_guideButton", guideToggle);
            EditorUI.Wire(screen, "_guideValue", guideValue);
            EditorUI.Wire(screen, "_resetButton", reset);
            EditorUI.Wire(screen, "_backButton", back);
            SaveScene(SceneNames.Settings);
        }

        private static Text SettingLabel(Transform parent, string name, string key, Vector2 position)
        {
            Text label = EditorUI.LocLabel(name, parent, key, 32, Palette.Parchment, TextAnchor.MiddleLeft);
            label.rectTransform.Center(position, new Vector2(300f, 60f));
            return EditorUI.FitText(label);
        }

        /// <summary>A settings row: label on the left, a button showing the current value on the right.</summary>
        private static Button SettingButton(Transform parent, string name, string key, Vector2 labelPosition, out Text value)
        {
            SettingLabel(parent, name + "Label", key, labelPosition);
            Button button = EditorUI.Button(name + "Button", parent, null, labelPosition + new Vector2(340f, 0f), new Vector2(340f, 74f), false, out value);
            value.fontSize = 28;
            return button;
        }

        // ---------------- Battle ----------------

        private static void BuildBattle()
        {
            RectTransform canvas = NewScene(SceneNames.Battle, Color.black);

            RectTransform world = EditorUI.Rect("World", canvas).Stretch();
            Image background = EditorUI.Background(world, Background(0), 1.06f);
            Image vignette = EditorUI.Image("Vignette", world, null, new Color(0.02f, 0.01f, 0.05f, 0.3f));
            vignette.rectTransform.Stretch();

            RectTransform motes = EditorUI.Rect("Motes", world).Stretch();
            var ambience = world.gameObject.AddComponent<BattleAmbience>();
            EditorUI.Wire(ambience, "_background", background.rectTransform);
            EditorUI.Wire(ambience, "_motesRoot", motes);
            EditorUI.Wire(ambience, "_moteSprite", UiAssets.Glow);

            RectTransform stage = EditorUI.Rect("Stage", world).Stretch();
            RectTransform heroAnchor = EditorUI.Rect("HeroAnchor", stage).Place(new Vector2(0f, 0.5f), new Vector2(330f, 10f), Vector2.zero);
            CharacterView guardian = Spawn<CharacterView>(PrefabPaths.Companion, heroAnchor, "Guardian");
            ((RectTransform)guardian.transform).anchoredPosition = new Vector2(-150f, -70f);
            CharacterView hero = Spawn<CharacterView>(PrefabPaths.Hero, heroAnchor, "Hero");
            ((RectTransform)hero.transform).anchoredPosition = new Vector2(40f, 0f);

            RectTransform enemyAnchor = EditorUI.Rect("EnemyAnchor", stage).Place(new Vector2(1f, 0.5f), new Vector2(-330f, 20f), Vector2.zero);
            CharacterView enemy = Spawn<CharacterView>(PrefabPaths.Enemy, enemyAnchor, "Enemy");
            CharacterView boss = Spawn<CharacterView>(PrefabPaths.Boss, enemyAnchor, "Boss");
            ((RectTransform)boss.transform).anchoredPosition = new Vector2(0f, 20f);
            boss.gameObject.SetActive(false);

            PuzzleBoard board = Spawn<PuzzleBoard>(PrefabPaths.PuzzleBoard, world, "PuzzleBoard");
            ((RectTransform)board.transform).anchoredPosition = new Vector2(0f, -35f);

            // HUD
            RectTransform hudRoot = EditorUI.Rect("HUD", canvas).Stretch();
            var hud = hudRoot.gameObject.AddComponent<BattleHUD>();
            hudRoot.gameObject.AddComponent<SafeAreaFitter>();

            WordDisplay word = Spawn<WordDisplay>(PrefabPaths.WordDisplay, hudRoot, "WordDisplay");
            ((RectTransform)word.transform).Place(new Vector2(0.5f, 1f), new Vector2(0f, -95f), new Vector2(780f, 120f));

            // Turn timer: a bar along the bottom of the word panel and the seconds on its left.
            RectTransform timerRoot = EditorUI.Rect("TurnTimer", word.transform).Stretch();
            Image timerBack = EditorUI.Panel("BarBack", timerRoot, new Color(0f, 0f, 0f, 0.55f));
            timerBack.rectTransform.StretchAnchors(new Vector2(0f, 0f), new Vector2(1f, 0f));
            timerBack.rectTransform.offsetMin = new Vector2(6f, 4f);
            timerBack.rectTransform.offsetMax = new Vector2(-6f, 14f);
            Image timerFill = EditorUI.Filled("BarFill", timerBack.transform, Palette.TealLight, Image.FillMethod.Horizontal);
            timerFill.rectTransform.Stretch();
            Text timerLabel = EditorUI.Label("Seconds", timerRoot, "30", 38, Palette.TealLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            timerLabel.rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(48f, 6f), new Vector2(80f, 60f));
            timerRoot.gameObject.SetActive(false);

            HPBar heroHp = Spawn<HPBar>(PrefabPaths.HPBar, hudRoot, "HeroHP");
            ((RectTransform)heroHp.transform).Place(new Vector2(0f, 1f), new Vector2(330f, -150f), new Vector2(440f, 89f));
            HPBar enemyHp = Spawn<HPBar>(PrefabPaths.HPBar, hudRoot, "EnemyHP");
            ((RectTransform)enemyHp.transform).Place(new Vector2(1f, 1f), new Vector2(-330f, -150f), new Vector2(440f, 89f));
            EditorUI.SetEnum(enemyHp, "_mode", (int)HPBar.DisplayMode.Fill);

            Text stageLabel = EditorUI.Label("StageLabel", hudRoot, "Chapter 1 - Battle 1/4", 26, Palette.Parchment, TextAnchor.MiddleLeft);
            stageLabel.rectTransform.Place(new Vector2(0f, 1f), new Vector2(330f, -32f), new Vector2(600f, 40f));
            Text bossTag = EditorUI.Label("BossTag", hudRoot, "BOSS", 30, Palette.SealRed, TextAnchor.MiddleCenter, FontStyle.Bold);
            bossTag.rectTransform.Place(new Vector2(1f, 1f), new Vector2(-330f, -32f), new Vector2(200f, 40f));
            bossTag.gameObject.SetActive(false);
            Text turnLabel = EditorUI.Label("TurnLabel", hudRoot, "Turn 1", 28, Palette.Parchment, TextAnchor.MiddleRight, FontStyle.Bold);
            turnLabel.rectTransform.Place(new Vector2(1f, 1f), new Vector2(-230f, -55f), new Vector2(200f, 40f));

            Button pause = EditorUI.Button("PauseButton", hudRoot, null, Vector2.zero, new Vector2(84f, 84f), false, out Text pauseLabel);
            ((RectTransform)pause.transform).Place(new Vector2(1f, 1f), new Vector2(-62f, -58f), new Vector2(84f, 84f));
            pauseLabel.text = "II";
            pauseLabel.fontSize = 38;

            Image intentPanel = EditorUI.Panel("IntentPanel", hudRoot, Palette.Ink);
            intentPanel.rectTransform.Place(new Vector2(1f, 0.5f), new Vector2(-330f, -265f), new Vector2(380f, 58f));
            EditorUI.Frame(intentPanel.transform, new Color(Palette.SealRed.r, Palette.SealRed.g, Palette.SealRed.b, 0.9f), 2f);
            Text intent = EditorUI.Label("Intent", intentPanel.transform, string.Empty, 28, Palette.Parchment, TextAnchor.MiddleCenter, FontStyle.Bold);
            intent.rectTransform.Stretch(4f);
            Text enemyStatus = EditorUI.Label("EnemyStatus", hudRoot, string.Empty, 22, Palette.TealLight);
            enemyStatus.rectTransform.Place(new Vector2(1f, 0.5f), new Vector2(-330f, -318f), new Vector2(420f, 34f));
            Text combo = EditorUI.Label("Combo", hudRoot, string.Empty, 44, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            combo.rectTransform.Place(new Vector2(1f, 0.5f), new Vector2(-330f, -200f), new Vector2(420f, 56f));

            Text heroStatus = EditorUI.Label("HeroStatus", hudRoot, string.Empty, 22, Palette.TealLight);
            heroStatus.rectTransform.Place(new Vector2(0f, 1f), new Vector2(330f, -228f), new Vector2(440f, 34f));
            Text guardianLabel = EditorUI.Label("GuardianLabel", hudRoot, string.Empty, 24, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            guardianLabel.rectTransform.Place(new Vector2(0f, 0f), new Vector2(280f, 185f), new Vector2(480f, 36f));
            Text message = EditorUI.Label("Message", hudRoot, string.Empty, 26, Palette.Parchment);
            message.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, 26f), new Vector2(900f, 36f));

            // Word tray (picked letters) and the Attack / Scramble / Clear buttons.
            RectTransform trayRect = EditorUI.Rect("WordTray", hudRoot).Center(new Vector2(0f, 337f), new Vector2(900f, 74f));
            Image trayBack = EditorUI.Panel("Backdrop", trayRect, new Color(0.08f, 0.06f, 0.12f, 0.6f));
            trayBack.rectTransform.Stretch(-6f);
            EditorUI.Frame(trayBack.transform, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.6f), 2f);
            RectTransform traySlots = EditorUI.Rect("Slots", trayRect).Stretch(3f);
            var tray = trayRect.gameObject.AddComponent<WordTray>();
            EditorUI.Wire(tray, "_slotRoot", traySlots);
            EditorUI.Wire(tray, "_font", UiAssets.Font);
            EditorUI.SetFloat(tray, "_maxSlotSize", 68f);

            Button scramble = EditorUI.Button("ScrambleButton", hudRoot, "battle.scramble", new Vector2(-270f, -418f), new Vector2(220f, 76f), false);
            Button attack = EditorUI.Button("AttackButton", hudRoot, "battle.attack", new Vector2(0f, -418f), new Vector2(280f, 84f), true, out Text attackLabel);
            attackLabel.fontSize = 40;
            Button clear = EditorUI.Button("ClearButton", hudRoot, "battle.clear", new Vector2(270f, -418f), new Vector2(220f, 76f), false);
            Button hint = EditorUI.Button("HintButton", hudRoot, null, Vector2.zero, new Vector2(200f, 68f), false, out Text hintLabel);
            ((RectTransform)hint.transform).Place(new Vector2(1f, 0f), new Vector2(-440f, 165f), new Vector2(200f, 68f));
            hintLabel.fontSize = 28;
            hintLabel.text = Loc.Get("battle.hint");
            Button potion = EditorUI.Button("PotionButton", hudRoot, null, Vector2.zero, new Vector2(200f, 68f), false, out Text potionLabel);
            ((RectTransform)potion.transform).Place(new Vector2(1f, 0f), new Vector2(-220f, 165f), new Vector2(200f, 68f));
            potionLabel.fontSize = 26;
            potionLabel.text = Loc.Format("battle.potion", 0, 3);
            potion.GetComponent<Image>().color = new Color(0.2f, 0.42f, 0.3f, 1f);
            Text keyHint = EditorUI.LocLabel("KeyHint", hudRoot, "battle.keys", 20, new Color(Palette.Parchment.r, Palette.Parchment.g, Palette.Parchment.b, 0.8f));
            keyHint.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, 62f), new Vector2(1000f, 26f));

            RectTransform skillBar = EditorUI.Rect("SkillBar", hudRoot).Place(new Vector2(0f, 0f), new Vector2(280f, 95f), new Vector2(492f, 136f));
            var layout = skillBar.gameObject.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;
            var skills = new Object[5];
            for (int i = 0; i < skills.Length; i++)
            {
                skills[i] = Spawn<SkillButton>(PrefabPaths.SkillButton, skillBar, "Skill" + (i + 1));
            }

            RectTransform banner = EditorUI.Rect("Banner", hudRoot).Center(new Vector2(0f, 40f), new Vector2(900f, 130f));
            var bannerGroup = banner.gameObject.AddComponent<CanvasGroup>();
            bannerGroup.alpha = 0f;
            bannerGroup.blocksRaycasts = false;
            Image bannerPanel = EditorUI.Panel("Panel", banner, new Color(0.06f, 0.05f, 0.09f, 0.8f));
            bannerPanel.rectTransform.Stretch();
            Text bannerLabel = EditorUI.Label("Label", banner, string.Empty, 60, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            bannerLabel.rectTransform.Stretch(8f);

            // Secret word and Lexicon Burst gauge, under the hero's HP.
            RectTransform lexiconRoot = EditorUI.Rect("Lexicon", hudRoot).Stretch();
            var lexicon = lexiconRoot.gameObject.AddComponent<LexiconPanel>();
            Image secretPanel = EditorUI.Panel("SecretWord", lexiconRoot, Palette.Ink);
            secretPanel.rectTransform.Place(new Vector2(0f, 1f), new Vector2(330f, -272f), new Vector2(440f, 46f));
            Image secretRim = EditorUI.Frame(secretPanel.transform, Palette.Gold, 2f);
            Text secretLabel = EditorUI.Label("Label", secretPanel.transform, string.Empty, 24, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            secretLabel.rectTransform.Stretch(4f);
            secretPanel.gameObject.SetActive(false);

            Image inkBack = EditorUI.Panel("InkGauge", lexiconRoot, new Color(0f, 0f, 0f, 0.6f));
            inkBack.rectTransform.Place(new Vector2(0f, 1f), new Vector2(330f, -318f), new Vector2(360f, 30f));
            EditorUI.Frame(inkBack.transform, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.7f), 2f);
            Image inkFill = EditorUI.Filled("Fill", inkBack.transform, new Color(0.45f, 0.55f, 1f, 1f), Image.FillMethod.Horizontal);
            inkFill.rectTransform.Stretch(3f);
            inkFill.fillAmount = 0f;
            Text inkLabel = EditorUI.Label("Label", inkBack.transform, string.Empty, 20, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold);
            inkLabel.rectTransform.Stretch();
            EditorUI.Wire(lexicon, "_secretRoot", secretPanel.gameObject);
            EditorUI.Wire(lexicon, "_secretLabel", secretLabel);
            if (secretRim != null)
            {
                EditorUI.Wire(lexicon, "_secretFrame", secretRim);
            }

            EditorUI.Wire(lexicon, "_inkFill", inkFill);
            EditorUI.Wire(lexicon, "_inkLabel", inkLabel);
            EditorUI.Wire(lexicon, "_inkRoot", inkBack.rectTransform);

            RectTransform effects = EditorUI.Rect("Effects", canvas).Stretch();
            Image flash = EditorUI.Image("Flash", canvas, null, new Color(1f, 1f, 1f, 0f));
            flash.rectTransform.Stretch();
            StoryPlayer story = BuildStoryPlayer(canvas);
            PauseMenu pauseMenu = Spawn<PauseMenu>(PrefabPaths.PauseMenu, canvas, "PauseMenu");
            TutorialGuide guide = BuildGuide(canvas, new[]
            {
                Step("welcome", null),
                Step("board", (RectTransform)board.transform, 8f),
                Step("tray", trayRect),
                Step("word", (RectTransform)word.transform),
                Step("attack", (RectTransform)attack.transform),
                Step("clear", (RectTransform)clear.transform),
                Step("scramble", (RectTransform)scramble.transform),
                Step("hint", (RectTransform)hint.transform),
                Step("potion", (RectTransform)potion.transform),
                Step("herohp", (RectTransform)heroHp.transform),
                Step("enemy", (RectTransform)enemyHp.transform),
                Step("intent", intentPanel.rectTransform),
                Step("secret", secretPanel.rectTransform),
                Step("burst", inkBack.rectTransform),
                Step("skills", skillBar),
                Step("pause", (RectTransform)pause.transform),
                Step("ready", null)
            });

            EditorUI.Wire(hud, "_stageLabel", stageLabel);
            EditorUI.Wire(hud, "_turnLabel", turnLabel);
            EditorUI.Wire(hud, "_comboLabel", combo);
            EditorUI.Wire(hud, "_intentLabel", intent);
            EditorUI.Wire(hud, "_intentPanel", intentPanel);
            EditorUI.Wire(hud, "_heroStatusLabel", heroStatus);
            EditorUI.Wire(hud, "_enemyStatusLabel", enemyStatus);
            EditorUI.Wire(hud, "_guardianLabel", guardianLabel);
            EditorUI.Wire(hud, "_messageLabel", message);
            EditorUI.Wire(hud, "_bannerGroup", bannerGroup);
            EditorUI.Wire(hud, "_bannerLabel", bannerLabel);
            EditorUI.Wire(hud, "_pauseButton", pause);
            EditorUI.Wire(hud, "_bossTag", bossTag);
            EditorUI.Wire(hud, "_timerRoot", timerRoot.gameObject);
            EditorUI.Wire(hud, "_timerFill", timerFill);
            EditorUI.Wire(hud, "_timerLabel", timerLabel);

            // Battle systems
            var systems = new GameObject("BattleSystems");
            var battle = systems.AddComponent<BattleManager>();
            systems.AddComponent<TurnManager>();
            var boardManager = systems.AddComponent<BoardManager>();
            var effectManager = systems.AddComponent<EffectManager>();

            EditorUI.Wire(boardManager, "_board", board);
            EditorUI.SetInt(boardManager, "_columns", 4);
            EditorUI.SetInt(boardManager, "_rows", 4);
            EditorUI.Wire(effectManager, "_effectsRoot", effects);
            EditorUI.Wire(effectManager, "_damageTextPrefab", PrefabBuilder.Load<DamageText>(PrefabPaths.DamageText));
            EditorUI.Wire(effectManager, "_flashOverlay", flash);
            EditorUI.Wire(effectManager, "_shakeTarget", world);
            EditorUI.Wire(effectManager, "_burstSprite", UiAssets.Glow);

            EditorUI.Wire(battle, "_background", background);
            EditorUI.Wire(battle, "_heroView", hero);
            EditorUI.Wire(battle, "_guardianView", guardian);
            EditorUI.Wire(battle, "_enemyView", enemy);
            EditorUI.Wire(battle, "_bossView", boss);
            EditorUI.Wire(battle, "_heroHp", heroHp);
            EditorUI.Wire(battle, "_enemyHp", enemyHp);
            EditorUI.Wire(battle, "_wordDisplay", word);
            EditorUI.Wire(battle, "_wordTray", tray);
            EditorUI.Wire(battle, "_attackButton", attack);
            EditorUI.Wire(battle, "_scrambleButton", scramble);
            EditorUI.Wire(battle, "_clearButton", clear);
            EditorUI.Wire(battle, "_hintButton", hint);
            EditorUI.Wire(battle, "_hintLabel", hintLabel);
            EditorUI.Wire(battle, "_potionButton", potion);
            EditorUI.Wire(battle, "_potionLabel", potionLabel);
            EditorUI.Wire(battle, "_hud", hud);
            EditorUI.WireArray(battle, "_skillButtons", skills);
            EditorUI.Wire(battle, "_pauseMenu", pauseMenu);
            EditorUI.Wire(battle, "_story", story);
            EditorUI.Wire(battle, "_ambience", ambience);
            EditorUI.Wire(battle, "_lexicon", lexicon);
            EditorUI.Wire(battle, "_guide", guide);
            SaveScene(SceneNames.Battle);
        }

        /// <summary>Dialogue overlay: portraits, framed text box, name plate, continue hint and Skip.</summary>
        private static StoryPlayer BuildStoryPlayer(RectTransform canvas)
        {
            RectTransform root = EditorUI.Rect("Story", canvas).Stretch();
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            var player = root.gameObject.AddComponent<StoryPlayer>();

            Image dim = EditorUI.Image("Dim", root, UiAssets.White, new Color(0.02f, 0.01f, 0.05f, 0.62f), true);
            dim.rectTransform.Stretch();

            Image left = EditorUI.Picture("LeftPortrait", root, null);
            left.rectTransform.Place(new Vector2(0f, 0f), new Vector2(360f, 560f), new Vector2(560f, 560f));
            Image right = EditorUI.Picture("RightPortrait", root, null);
            right.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-360f, 560f), new Vector2(560f, 560f));

            Image box = EditorUI.Panel("Box", root, new Color(0.09f, 0.07f, 0.15f, 0.94f));
            box.rectTransform.Place(new Vector2(0.5f, 0f), new Vector2(0f, 160f), new Vector2(1500f, 250f));
            EditorUI.Frame(box.transform, new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.95f), 4f);

            Image plate = EditorUI.Panel("NamePlate", box.transform, Palette.Gold);
            plate.rectTransform.Place(new Vector2(0f, 1f), new Vector2(210f, 6f), new Vector2(340f, 60f));
            Text name = EditorUI.Label("Name", plate.transform, string.Empty, 34, new Color(0.16f, 0.11f, 0.06f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold, false);
            name.rectTransform.Stretch(6f);

            Text body = EditorUI.Label("Body", box.transform, string.Empty, 36, Palette.Parchment, TextAnchor.UpperLeft);
            body.rectTransform.Stretch();
            body.rectTransform.offsetMin = new Vector2(48f, 44f);
            body.rectTransform.offsetMax = new Vector2(-48f, -50f);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.verticalOverflow = VerticalWrapMode.Overflow;
            body.lineSpacing = 1.1f;

            Text hint = EditorUI.LocLabel("Continue", box.transform, "story.continue", 24, Palette.Gold, TextAnchor.MiddleRight);
            hint.rectTransform.Place(new Vector2(1f, 0f), new Vector2(-190f, 26f), new Vector2(340f, 34f));

            Button skip = EditorUI.Button("SkipButton", root, "story.skip", Vector2.zero, new Vector2(200f, 64f), false);
            ((RectTransform)skip.transform).Place(new Vector2(1f, 1f), new Vector2(-170f, -60f), new Vector2(200f, 64f));

            EditorUI.Wire(player, "_group", group);
            EditorUI.Wire(player, "_leftPortrait", left);
            EditorUI.Wire(player, "_rightPortrait", right);
            EditorUI.Wire(player, "_nameLabel", name);
            EditorUI.Wire(player, "_namePlate", plate.gameObject);
            EditorUI.Wire(player, "_bodyLabel", body);
            EditorUI.Wire(player, "_continueHint", hint);
            EditorUI.Wire(player, "_skipButton", skip);
            return player;
        }

        // ---------------- Victory ----------------

        private static void BuildVictory()
        {
            RectTransform canvas = NewScene(SceneNames.Victory, Color.black);
            Image background = EditorUI.Background(canvas, Background(0), 1.02f);
            Dim(canvas, 0.5f);
            Image glow = EditorUI.Image("Glow", canvas, UiAssets.Glow, new Color(1f, 0.85f, 0.4f, 0.35f));
            glow.rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(420f, -40f), new Vector2(900f, 900f));

            Image enemy = EditorUI.Picture("Enemy", canvas, null);
            enemy.rectTransform.Place(new Vector2(1f, 0.5f), new Vector2(-330f, -80f), new Vector2(560f, 560f));
            Image hero = EditorUI.Picture("Hero", canvas, CharacterArt("Karakter Utama"));
            hero.rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(420f, -60f), new Vector2(620f, 620f));

            Image panel = FramedPanel("Panel", canvas, new Vector2(230f, -10f), new Vector2(900f, 740f));
            Text title = EditorUI.Label("Title", panel.transform, "Victory!", 84, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 280f), new Vector2(860f, 110f));
            Text subtitle = EditorUI.Label("Subtitle", panel.transform, string.Empty, 34, Palette.Parchment);
            subtitle.rectTransform.Center(new Vector2(0f, 190f), new Vector2(840f, 50f));
            Text stats = EditorUI.Label("Stats", panel.transform, string.Empty, 32, Palette.Parchment);
            stats.rectTransform.Center(new Vector2(0f, 50f), new Vector2(800f, 200f));
            stats.lineSpacing = 1.15f;
            Text reward = EditorUI.Label("Reward", panel.transform, string.Empty, 27, Palette.TealLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            reward.rectTransform.Center(new Vector2(0f, -140f), new Vector2(840f, 120f));
            Button next = EditorUI.Button("Continue", panel.transform, null, new Vector2(170f, -270f), new Vector2(380f, 96f), true, out Text nextLabel);
            Button menu = EditorUI.Button("MainMenu", panel.transform, "common.mainmenu", new Vector2(-220f, -270f), new Vector2(320f, 96f), false);

            var screen = new GameObject("VictoryScreen").AddComponent<VictoryScreen>();
            EditorUI.Wire(screen, "_titleLabel", title);
            EditorUI.Wire(screen, "_subtitleLabel", subtitle);
            EditorUI.Wire(screen, "_statsLabel", stats);
            EditorUI.Wire(screen, "_rewardLabel", reward);
            EditorUI.Wire(screen, "_heroImage", hero);
            EditorUI.Wire(screen, "_enemyImage", enemy);
            EditorUI.Wire(screen, "_background", background);
            EditorUI.Wire(screen, "_continueButton", next);
            EditorUI.Wire(screen, "_continueLabel", nextLabel);
            EditorUI.Wire(screen, "_menuButton", menu);
            EditorUI.Wire(screen, "_panel", panel.rectTransform);
            SaveScene(SceneNames.Victory);
        }

        // ---------------- Game Over ----------------

        private static void BuildGameOver()
        {
            RectTransform canvas = NewScene(SceneNames.GameOver, Color.black);
            EditorUI.Background(canvas, Background(4), 1.02f);
            Image tint = Dim(canvas, 0.7f);
            tint.color = new Color(0.18f, 0.02f, 0.04f, 0.72f);

            Image enemy = EditorUI.Picture("Enemy", canvas, null);
            enemy.rectTransform.Place(new Vector2(1f, 0.5f), new Vector2(-360f, 0f), new Vector2(640f, 640f));
            Image hero = EditorUI.Picture("Hero", canvas, CharacterArt("Karakter Utama"));
            hero.rectTransform.Place(new Vector2(0f, 0.5f), new Vector2(360f, -120f), new Vector2(520f, 520f));

            Text title = EditorUI.LocLabel("Title", canvas, "gameover.title", 120, new Color(0.9f, 0.3f, 0.25f, 1f), TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 330f), new Vector2(1200f, 150f));
            Text body = EditorUI.LocLabel("Body", canvas, "gameover.body", 36, Palette.Parchment);
            body.rectTransform.Center(new Vector2(0f, 220f), new Vector2(1100f, 60f));
            Text stats = EditorUI.Label("Stats", canvas, string.Empty, 30, Palette.Parchment);
            stats.rectTransform.Center(new Vector2(0f, 40f), new Vector2(700f, 220f));
            stats.lineSpacing = 1.15f;

            Button retry = EditorUI.Button("Retry", canvas, "gameover.retry", new Vector2(0f, -170f), new Vector2(440f, 100f), true);
            Button chapters = EditorUI.Button("ChapterSelect", canvas, "victory.chapters", new Vector2(-250f, -300f), new Vector2(400f, 86f), false);
            Button menu = EditorUI.Button("MainMenu", canvas, "common.mainmenu", new Vector2(250f, -300f), new Vector2(400f, 86f), false);

            Text tip = EditorUI.Label("Tip", canvas, string.Empty, 28, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Italic);
            tip.rectTransform.Center(new Vector2(0f, -410f), new Vector2(1500f, 80f));

            var screen = new GameObject("GameOverScreen").AddComponent<GameOverScreen>();
            EditorUI.Wire(screen, "_tipLabel", tip);
            EditorUI.Wire(screen, "_statsLabel", stats);
            EditorUI.Wire(screen, "_heroImage", hero);
            EditorUI.Wire(screen, "_enemyImage", enemy);
            EditorUI.Wire(screen, "_retryButton", retry);
            EditorUI.Wire(screen, "_chaptersButton", chapters);
            EditorUI.Wire(screen, "_menuButton", menu);
            SaveScene(SceneNames.GameOver);
        }
    
        // ---------------- How to Play guide ----------------

        private static GuideSpec Step(string key, RectTransform target, float padding = 14f)
        {
            return new GuideSpec { Key = key, Target = target, Padding = padding };
        }

        private struct GuideSpec
        {
            public string Key;
            public RectTransform Target;
            public float Padding;
        }

        private static RectTransform DimPiece(string name, Transform parent)
        {
            Image piece = EditorUI.Image(name, parent, UiAssets.White, new Color(0.02f, 0.01f, 0.05f, 0.8f));
            return piece.rectTransform.Center(Vector2.zero, Vector2.zero);
        }

        /// <summary>
        /// Spotlight guide overlay: a click blocker, four dim pieces around the highlighted
        /// element, a pulsing gold frame and the callout with the step text and buttons.
        /// </summary>
        private static TutorialGuide BuildGuide(RectTransform canvas, GuideSpec[] steps)
        {
            RectTransform root = EditorUI.Rect("HowToPlay", canvas).Stretch();
            var group = root.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            var guide = root.gameObject.AddComponent<TutorialGuide>();

            Image blocker = EditorUI.Image("Blocker", root, UiAssets.White, new Color(0f, 0f, 0f, 0f), true);
            blocker.rectTransform.Stretch();

            RectTransform top = DimPiece("DimTop", root);
            RectTransform bottom = DimPiece("DimBottom", root);
            RectTransform left = DimPiece("DimLeft", root);
            RectTransform right = DimPiece("DimRight", root);

            Image highlight = EditorUI.Image("Highlight", root, UiAssets.Frame, Palette.Gold);
            highlight.type = Image.Type.Sliced;
            highlight.rectTransform.Center(Vector2.zero, new Vector2(200f, 200f));

            Image callout = FramedPanel("Callout", root, Vector2.zero, new Vector2(820f, 380f));
            Text stepLabel = EditorUI.Label("Step", callout.transform, "1/1", 22, Palette.TealLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            stepLabel.rectTransform.Center(new Vector2(-250f, 160f), new Vector2(280f, 36f));
            Text keys = EditorUI.LocLabel("Keys", callout.transform, "guide.keys", 18, new Color(Palette.Parchment.r, Palette.Parchment.g, Palette.Parchment.b, 0.75f), TextAnchor.MiddleRight);
            keys.rectTransform.Center(new Vector2(190f, 160f), new Vector2(400f, 36f));
            Text title = EditorUI.Label("Title", callout.transform, string.Empty, 40, Palette.Gold, TextAnchor.MiddleLeft, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 115f), new Vector2(760f, 56f));
            EditorUI.FitText(title);
            Text body = EditorUI.Label("Body", callout.transform, string.Empty, 26, Palette.Parchment, TextAnchor.UpperLeft);
            body.rectTransform.Center(new Vector2(0f, 6f), new Vector2(760f, 168f));
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            body.lineSpacing = 1.05f;
            EditorUI.FitText(body, 0.7f);

            Button back = EditorUI.Button("Back", callout.transform, "guide.back", new Vector2(-290f, -105f), new Vector2(180f, 64f), false);
            Button skip = EditorUI.Button("Skip", callout.transform, "guide.skip", new Vector2(-95f, -105f), new Vector2(170f, 64f), false);
            Button next = EditorUI.Button("Next", callout.transform, null, new Vector2(220f, -105f), new Vector2(300f, 72f), true, out Text nextLabel);
            Button dontShow = EditorUI.Button("DontShow", callout.transform, null, new Vector2(0f, -162f), new Vector2(560f, 42f), false, out Text dontShowLabel);
            dontShowLabel.fontSize = 22;
            dontShow.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.25f);

            EditorUI.Wire(guide, "_group", group);
            EditorUI.Wire(guide, "_root", root);
            EditorUI.Wire(guide, "_dimTop", top);
            EditorUI.Wire(guide, "_dimBottom", bottom);
            EditorUI.Wire(guide, "_dimLeft", left);
            EditorUI.Wire(guide, "_dimRight", right);
            EditorUI.Wire(guide, "_highlight", highlight.rectTransform);
            EditorUI.Wire(guide, "_highlightImage", highlight);
            EditorUI.Wire(guide, "_callout", callout.rectTransform);
            EditorUI.Wire(guide, "_stepLabel", stepLabel);
            EditorUI.Wire(guide, "_titleLabel", title);
            EditorUI.Wire(guide, "_bodyLabel", body);
            EditorUI.Wire(guide, "_nextButton", next);
            EditorUI.Wire(guide, "_nextLabel", nextLabel);
            EditorUI.Wire(guide, "_backButton", back);
            EditorUI.Wire(guide, "_skipButton", skip);
            EditorUI.Wire(guide, "_dontShowButton", dontShow);
            EditorUI.Wire(guide, "_dontShowLabel", dontShowLabel);

            var serialized = new SerializedObject(guide);
            SerializedProperty array = serialized.FindProperty("_steps");
            array.arraySize = steps.Length;
            for (int i = 0; i < steps.Length; i++)
            {
                SerializedProperty element = array.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("Key").stringValue = steps[i].Key;
                element.FindPropertyRelative("Target").objectReferenceValue = steps[i].Target;
                element.FindPropertyRelative("Padding").floatValue = steps[i].Padding;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return guide;
        }

        // ---------------- Dictionary ----------------

        private static void BuildDictionary()
        {
            RectTransform canvas = NewScene(SceneNames.Dictionary, Color.black);
            EditorUI.Background(canvas, Background(2), 1.02f);
            Dim(canvas, 0.65f);
            Text title = EditorUI.LocLabel("Title", canvas, "dictionary.title", 72, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            title.rectTransform.Center(new Vector2(0f, 455f), new Vector2(1400f, 100f));
            Text count = EditorUI.Label("Count", canvas, string.Empty, 30, Palette.TealLight, TextAnchor.MiddleCenter, FontStyle.Bold);
            count.rectTransform.Center(new Vector2(0f, 385f), new Vector2(1200f, 44f));

            // Words, a page at a time.
            Image wordsPanel = FramedPanel("WordsPanel", canvas, new Vector2(-400f, -20f), new Vector2(980f, 700f));
            Text words = EditorUI.Label("Words", wordsPanel.transform, string.Empty, 28, Palette.Parchment, TextAnchor.UpperLeft);
            words.rectTransform.Stretch();
            words.rectTransform.offsetMin = new Vector2(40f, 90f);
            words.rectTransform.offsetMax = new Vector2(-40f, -36f);
            words.supportRichText = true;
            words.horizontalOverflow = HorizontalWrapMode.Wrap;
            words.verticalOverflow = VerticalWrapMode.Truncate;
            words.lineSpacing = 1.05f;
            Button prev = EditorUI.Button("Prev", wordsPanel.transform, "dictionary.prev", new Vector2(-200f, -300f), new Vector2(110f, 70f), false);
            Text page = EditorUI.Label("Page", wordsPanel.transform, "1/1", 28, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            page.rectTransform.Center(new Vector2(0f, -300f), new Vector2(260f, 50f));
            Button next = EditorUI.Button("Next", wordsPanel.transform, "dictionary.next", new Vector2(200f, -300f), new Vector2(110f, 70f), false);

            // Achievements.
            Image achievementsPanel = FramedPanel("AchievementsPanel", canvas, new Vector2(530f, -20f), new Vector2(780f, 700f));
            Text achievementsTitle = EditorUI.Label("AchievementsTitle", achievementsPanel.transform, string.Empty, 34, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            achievementsTitle.rectTransform.Center(new Vector2(0f, 300f), new Vector2(700f, 50f));
            Text achievements = EditorUI.Label("Achievements", achievementsPanel.transform, string.Empty, 22, Palette.Parchment, TextAnchor.UpperLeft);
            achievements.rectTransform.Stretch();
            achievements.rectTransform.offsetMin = new Vector2(32f, 30f);
            achievements.rectTransform.offsetMax = new Vector2(-32f, -90f);
            achievements.supportRichText = true;
            achievements.horizontalOverflow = HorizontalWrapMode.Wrap;
            achievements.verticalOverflow = VerticalWrapMode.Truncate;
            achievements.lineSpacing = 1.05f;

            Button back = EditorUI.Button("Back", canvas, "common.back", Vector2.zero, new Vector2(280f, 84f), true);
            ((RectTransform)back.transform).Place(new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(280f, 84f));

            var screen = new GameObject("DictionaryScreen").AddComponent<DictionaryScreen>();
            EditorUI.Wire(screen, "_countLabel", count);
            EditorUI.Wire(screen, "_wordsLabel", words);
            EditorUI.Wire(screen, "_pageLabel", page);
            EditorUI.Wire(screen, "_prevButton", prev);
            EditorUI.Wire(screen, "_nextButton", next);
            EditorUI.Wire(screen, "_achievementsTitle", achievementsTitle);
            EditorUI.Wire(screen, "_achievementsLabel", achievements);
            EditorUI.Wire(screen, "_backButton", back);
            SaveScene(SceneNames.Dictionary);
        }

        // ---------------- Credits / ending ----------------

        private static void BuildCredits()
        {
            RectTransform canvas = NewScene(SceneNames.Credits, Color.black);
            EditorUI.Background(canvas, Background(4), 1.02f);
            Dim(canvas, 0.6f);
            Image glow = EditorUI.Image("Glow", canvas, UiAssets.Glow, new Color(1f, 0.85f, 0.4f, 0.25f));
            glow.rectTransform.Center(new Vector2(0f, 120f), new Vector2(1800f, 700f));

            RectTransform scroll = EditorUI.Rect("Content", canvas).Stretch();
            Text title = Title(scroll, "Book Complete!", new Vector2(0f, 430f), 96);
            Text subtitle = EditorUI.Label("Subtitle", scroll, string.Empty, 32, Palette.Parchment);
            subtitle.rectTransform.Center(new Vector2(0f, 340f), new Vector2(1500f, 50f));

            var images = new Object[5];
            var labels = new Object[5];
            for (int i = 0; i < 5; i++)
            {
                Vector2 position = new Vector2(-640f + 320f * i, 110f);
                Image page = FramedPanel("Page" + (i + 1), scroll, position, new Vector2(280f, 360f));
                Image paper = EditorUI.Panel("Paper", page.transform, new Color(0.93f, 0.86f, 0.7f, 0.18f));
                paper.rectTransform.Stretch(10f);
                Image boss = EditorUI.Picture("Boss", page.transform, null);
                boss.rectTransform.Center(new Vector2(0f, 40f), new Vector2(240f, 240f));
                Text label = EditorUI.Label("Label", page.transform, string.Empty, 24, Palette.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
                label.rectTransform.Center(new Vector2(0f, -130f), new Vector2(260f, 70f));
                images[i] = boss;
                labels[i] = label;
            }

            Text team = EditorUI.Label("Team", scroll, string.Empty, 30, Palette.Parchment);
            team.rectTransform.Center(new Vector2(0f, -280f), new Vector2(1200f, 330f));
            team.lineSpacing = 1.1f;

            Button back = EditorUI.Button("Back", canvas, "common.mainmenu", Vector2.zero, new Vector2(320f, 84f), true);
            ((RectTransform)back.transform).Place(new Vector2(1f, 0f), new Vector2(-200f, 70f), new Vector2(320f, 84f));

            var screen = new GameObject("CreditsScreen").AddComponent<CreditsScreen>();
            EditorUI.Wire(screen, "_titleLabel", title);
            EditorUI.Wire(screen, "_subtitleLabel", subtitle);
            EditorUI.WireArray(screen, "_pageImages", images);
            EditorUI.WireArray(screen, "_pageLabels", labels);
            EditorUI.Wire(screen, "_teamLabel", team);
            EditorUI.Wire(screen, "_scroll", scroll);
            EditorUI.Wire(screen, "_backButton", back);
            SaveScene(SceneNames.Credits);
        }
    }
}
