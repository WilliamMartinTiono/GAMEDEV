using Lexoria.UI;
using Lexoria.Utilities;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.EditorTools
{
    /// <summary>Lexoria colors used by the generated UI.</summary>
    internal static class Palette
    {
        public static readonly Color Ink = new Color(0.106f, 0.086f, 0.149f, 0.92f);
        public static readonly Color InkSoft = new Color(0.106f, 0.086f, 0.149f, 0.6f);
        public static readonly Color Parchment = new Color(0.945f, 0.890f, 0.769f, 1f);
        public static readonly Color Gold = new Color(0.914f, 0.725f, 0.286f, 1f);
        public static readonly Color GoldDark = new Color(0.55f, 0.40f, 0.12f, 1f);
        public static readonly Color Teal = new Color(0.165f, 0.616f, 0.561f, 1f);
        public static readonly Color TealLight = new Color(0.55f, 0.92f, 0.85f, 1f);
        public static readonly Color SealRed = new Color(0.690f, 0.227f, 0.180f, 1f);
        public static readonly Color ButtonDark = new Color(0.24f, 0.20f, 0.31f, 1f);
        public static readonly Color Dim = new Color(0f, 0f, 0f, 0.55f);
        public static readonly Color HpRed = new Color(0.80f, 0.20f, 0.17f, 1f);
        public static readonly Color HpTrail = new Color(1f, 0.85f, 0.55f, 1f);
    }

    /// <summary>Shared resources for generated UI: font and sprites.</summary>
    internal static class UiAssets
    {
        public const string FontPath = "Assets/Fonts/Marcellus-Regular.ttf";
        public const string WhitePath = "Assets/Art/UI/Generated/White.png";
        public const string GlowPath = "Assets/Art/Effects/Glow.png";
        public const string PanelRoundPath = "Assets/Art/UI/Generated/PanelPixel.png";
        public const string PanelFramePath = "Assets/Art/UI/Generated/FramePixel.png";

        private static Font _font;

        public static Font Font
        {
            get
            {
                if (_font == null)
                {
                    _font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
                }

                if (_font == null)
                {
                    _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                }

                return _font;
            }
        }

        /// <summary>Pixel-art panel with stepped corners and a bevel (falls back to Unity's built-in sprite before the first build).</summary>
        public static Sprite Panel => AssetDatabase.LoadAssetAtPath<Sprite>(PanelRoundPath) ?? AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");

        /// <summary>Pixel-art ring for important panels and buttons, tinted gold.</summary>
        public static Sprite Frame => AssetDatabase.LoadAssetAtPath<Sprite>(PanelFramePath);
        public static Sprite Background => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");
        public static Sprite Knob => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        public static Sprite White => AssetDatabase.LoadAssetAtPath<Sprite>(WhitePath);
        public static Sprite Glow => AssetDatabase.LoadAssetAtPath<Sprite>(GlowPath);
    }

    /// <summary>Small helpers that build uGUI objects with the Lexoria look.</summary>
    internal static class EditorUI
    {
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rect = (RectTransform)go.transform;
            if (parent != null)
            {
                rect.SetParent(parent, false);
            }

            return rect;
        }

        public static RectTransform Place(this RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return rect;
        }

        public static RectTransform Center(this RectTransform rect, Vector2 position, Vector2 size)
        {
            return rect.Place(new Vector2(0.5f, 0.5f), position, size);
        }

        public static RectTransform Stretch(this RectTransform rect, float inset = 0f)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
            return rect;
        }

        public static RectTransform StretchAnchors(this RectTransform rect, Vector2 min, Vector2 max)
        {
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        public static Image Image(string name, Transform parent, Sprite sprite, Color color, bool raycast = false)
        {
            RectTransform rect = Rect(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = raycast;
            if (sprite != null && sprite.border != Vector4.zero)
            {
                image.type = UnityEngine.UI.Image.Type.Sliced;
            }

            return image;
        }

        public static Image Panel(string name, Transform parent, Color color, bool raycast = false)
        {
            return Image(name, parent, UiAssets.Panel, color, raycast);
        }

        /// <summary>Adds a gold rim around a panel (drawn on top, ignores clicks).</summary>
        public static Image Frame(Transform panel, Color color, float outset = 3f)
        {
            if (UiAssets.Frame == null)
            {
                return null;
            }

            Image frame = Image("Rim", panel, UiAssets.Frame, color);
            frame.rectTransform.Stretch(-outset);
            return frame;
        }

        public static Image Picture(string name, Transform parent, Sprite sprite)
        {
            Image image = Image(name, parent, sprite, Color.white);
            image.preserveAspect = true;
            return image;
        }

        public static Image Filled(string name, Transform parent, Color color, UnityEngine.UI.Image.FillMethod method, int origin = 0)
        {
            Image image = Image(name, parent, UiAssets.White, color);
            image.type = UnityEngine.UI.Image.Type.Filled;
            image.fillMethod = method;
            image.fillOrigin = origin;
            image.fillAmount = 1f;
            return image;
        }

        public static Text Label(string name, Transform parent, string text, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal, bool outline = true)
        {
            RectTransform rect = Rect(name, parent);
            var label = rect.gameObject.AddComponent<Text>();
            label.font = UiAssets.Font;
            label.text = text;
            label.fontSize = size;
            label.fontStyle = style;
            label.color = color;
            label.alignment = alignment;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            label.supportRichText = false;
            if (outline)
            {
                var shadow = rect.gameObject.AddComponent<Outline>();
                shadow.effectColor = new Color(0f, 0f, 0f, 0.75f);
                shadow.effectDistance = new Vector2(2f, -2f);
            }

            return label;
        }

        /// <summary>
        /// Shrinks the text (down to 55%) when it does not fit its box, e.g. a longer
        /// Indonesian label or a bigger text-size setting, instead of spilling out.
        /// </summary>
        public static Text FitText(Text label, float minimumShare = 0.55f)
        {
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = label.fontSize;
            label.resizeTextMinSize = Mathf.Max(10, Mathf.RoundToInt(label.fontSize * minimumShare));
            label.verticalOverflow = VerticalWrapMode.Truncate;
            return label;
        }

        public static Text LocLabel(string name, Transform parent, string key, int size, Color color, TextAnchor alignment = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal, bool outline = true)
        {
            Text label = Label(name, parent, Loc.Get(key), size, color, alignment, style, outline);
            label.gameObject.AddComponent<LocalizedText>().Key = key;
            return label;
        }

        public static Button Button(string name, Transform parent, string labelKey, Vector2 position, Vector2 size, bool primary, out Text label)
        {
            Image background = Panel(name, parent, primary ? Palette.Gold : Palette.ButtonDark, true);
            background.rectTransform.Center(position, size);
            var button = background.gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            ColorBlock colors = ColorBlock.defaultColorBlock;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.08f, 1.08f, 1f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f);
            button.colors = colors;
            background.gameObject.AddComponent<UIButtonSound>();
            Frame(background.transform, primary ? new Color(1f, 0.95f, 0.75f, 0.9f) : new Color(Palette.Gold.r, Palette.Gold.g, Palette.Gold.b, 0.75f), 2f);

            Color textColor = primary ? new Color(0.16f, 0.11f, 0.06f, 1f) : Palette.Parchment;
            label = string.IsNullOrEmpty(labelKey)
                ? Label("Label", background.transform, string.Empty, Mathf.RoundToInt(size.y * 0.42f), textColor, TextAnchor.MiddleCenter, FontStyle.Bold, !primary)
                : LocLabel("Label", background.transform, labelKey, Mathf.RoundToInt(size.y * 0.42f), textColor, TextAnchor.MiddleCenter, FontStyle.Bold, !primary);
            label.rectTransform.Stretch(6f);
            FitText(label);
            return button;
        }

        public static Button Button(string name, Transform parent, string labelKey, Vector2 position, Vector2 size, bool primary)
        {
            return Button(name, parent, labelKey, position, size, primary, out _);
        }

        public static Slider Slider(string name, Transform parent, Vector2 position, Vector2 size)
        {
            RectTransform root = Rect(name, parent).Center(position, size);
            var slider = root.gameObject.AddComponent<Slider>();
            Image background = Panel("Background", root, new Color(0.05f, 0.04f, 0.08f, 0.9f));
            background.rectTransform.StretchAnchors(new Vector2(0f, 0.25f), new Vector2(1f, 0.75f));

            RectTransform fillArea = Rect("Fill Area", root).StretchAnchors(new Vector2(0f, 0.25f), new Vector2(1f, 0.75f));
            fillArea.offsetMin = new Vector2(10f, 0f);
            fillArea.offsetMax = new Vector2(-10f, 0f);
            Image fill = Panel("Fill", fillArea, Palette.Gold);
            fill.rectTransform.anchorMin = Vector2.zero;
            fill.rectTransform.anchorMax = new Vector2(0f, 1f);
            fill.rectTransform.offsetMin = new Vector2(-10f, 0f);
            fill.rectTransform.offsetMax = new Vector2(10f, 0f);

            RectTransform handleArea = Rect("Handle Slide Area", root).Stretch();
            handleArea.offsetMin = new Vector2(16f, 0f);
            handleArea.offsetMax = new Vector2(-16f, 0f);
            Image handle = Image("Handle", handleArea, UiAssets.Knob, Palette.Parchment, true);
            handle.rectTransform.anchorMin = Vector2.zero;
            handle.rectTransform.anchorMax = new Vector2(0f, 1f);
            handle.rectTransform.sizeDelta = new Vector2(size.y + 8f, 8f);

            slider.fillRect = fill.rectTransform;
            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = 0.7f;
            return slider;
        }

        /// <summary>Full-screen background sprite that covers any aspect ratio.</summary>
        public static Image Background(Transform parent, Sprite sprite, float overscan = 1f)
        {
            Image image = Image("Background", parent, sprite, Color.white);
            image.type = UnityEngine.UI.Image.Type.Simple;
            image.rectTransform.Stretch();
            var fitter = image.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = sprite != null ? sprite.rect.width / sprite.rect.height : 1f;
            image.rectTransform.localScale = Vector3.one * overscan;
            return image;
        }

        // ---------------- Serialized field wiring ----------------

        public static void Wire(Object target, string field, Object value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Lexoria] Field '{field}' not found on {target.GetType().Name}.");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void WireArray(Object target, string field, Object[] values)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property == null)
            {
                Debug.LogError($"[Lexoria] Field '{field}' not found on {target.GetType().Name}.");
                return;
            }

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetEnum(Object target, string field, int value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property != null)
            {
                property.enumValueIndex = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        public static void SetFloat(Object target, string field, float value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property != null)
            {
                property.floatValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        public static void SetInt(Object target, string field, int value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property != null)
            {
                property.intValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        public static void SetBool(Object target, string field, bool value)
        {
            var serialized = new SerializedObject(target);
            SerializedProperty property = serialized.FindProperty(field);
            if (property != null)
            {
                property.boolValue = value;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
