using System.IO;
using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Technical textures the official pack does not contain: a white pixel for
    /// fill bars, a soft radial glow for bursts, auras and shadows, and the
    /// rounded 9-slice panel and frame used by the fantasy UI.
    /// </summary>
    internal static class GeneratedArt
    {
        public static void EnsureAll()
        {
            Write(UiAssets.WhitePath, 8, (x, y, size) => Color.white);
            Write(UiAssets.GlowPath, 128, (x, y, size) =>
            {
                float half = (size - 1) * 0.5f;
                float dx = (x - half) / half;
                float dy = (y - half) / half;
                float distance = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - distance);
                return new Color(1f, 1f, 1f, alpha * alpha);
            });

            // Rounded panel: soft top-to-bottom shading and a bright rim, tinted by Image.color.
            if (Write(UiAssets.PanelRoundPath, PanelSize, (x, y, size) =>
            {
                float d = RoundedDistance(x, y, size, PanelRadius);
                float alpha = Mathf.Clamp01(0.5f - d);
                float shade = Mathf.Lerp(0.8f, 1f, y / (float)(size - 1));
                float rim = Mathf.Clamp01(1f - Mathf.Abs(d + 2.5f) / 1.5f);
                float value = Mathf.Lerp(shade, 1f, rim * 0.6f);
                return new Color(value, value, value, alpha);
            }))
            {
                SetBorder(UiAssets.PanelRoundPath, PanelBorder);
            }

            // Ornamental frame: a crisp ring with a soft outer glow, tinted gold by the UI.
            if (Write(UiAssets.PanelFramePath, PanelSize, (x, y, size) =>
            {
                float d = RoundedDistance(x, y, size, PanelRadius);
                float ring = Mathf.Clamp01(1f - Mathf.Abs(d + 2f) / 2f);
                float glow = d > -2f ? Mathf.Clamp01(1f - (d + 2f) / 6f) * 0.35f : 0f;
                return new Color(1f, 1f, 1f, Mathf.Max(ring, glow));
            }))
            {
                SetBorder(UiAssets.PanelFramePath, PanelBorder);
            }
        }

        private const int PanelSize = 96;
        private const float PanelRadius = 22f;
        private const int PanelBorder = 30;

        /// <summary>Signed distance to a rounded square inset by 6 px (negative inside).</summary>
        private static float RoundedDistance(int x, int y, int size, float radius)
        {
            float inset = 6f;
            float half = size * 0.5f - inset;
            float px = Mathf.Abs(x + 0.5f - size * 0.5f) - (half - radius);
            float py = Mathf.Abs(y + 0.5f - size * 0.5f) - (half - radius);
            float outside = Mathf.Sqrt(Mathf.Max(px, 0f) * Mathf.Max(px, 0f) + Mathf.Max(py, 0f) * Mathf.Max(py, 0f));
            float inside = Mathf.Min(Mathf.Max(px, py), 0f);
            return outside + inside - radius;
        }

        private static void SetBorder(string assetPath, int border)
        {
            if (AssetImporter.GetAtPath(assetPath) is TextureImporter importer)
            {
                importer.spriteBorder = new Vector4(border, border, border, border);
                importer.SaveAndReimport();
            }
        }

        /// <summary>Writes the texture if it does not exist yet. Returns true when it was written.</summary>
        private static bool Write(string assetPath, int size, System.Func<int, int, int, Color> pixel)
        {
            if (File.Exists(assetPath))
            {
                return false;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(assetPath));
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    texture.SetPixel(x, y, pixel(x, y, size));
                }
            }

            texture.Apply();
            File.WriteAllBytes(assetPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            return true;
        }
    }
}
