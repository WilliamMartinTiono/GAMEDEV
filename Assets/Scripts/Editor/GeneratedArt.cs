using System.IO;
using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Technical textures the official pack does not contain: a white pixel for
    /// fill bars, a soft radial glow for bursts, auras and shadows, and the
    /// pixel-art 9-slice panel and frame used by the UI.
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

            // Pixel panel: stepped corners, a light bevel on the top and left edges and a
            // dark one on the bottom and right, tinted by Image.color. 9-sliced, point filtered.
            if (Write(UiAssets.PanelRoundPath, PanelSize, (x, y, size) =>
            {
                if (!InsidePixelShape(x, y, size))
                {
                    return Color.clear;
                }

                int edge = EdgeDistance(x, y, size);
                if (edge == 0)
                {
                    return new Color(0.35f, 0.35f, 0.4f, 1f);
                }

                bool topLeft = y >= size - 1 - (edge + 1) || x <= edge + 1;
                if (edge <= 2)
                {
                    float bevel = topLeft && (y >= size - 3 || x <= 2) ? 1f : x >= size - 3 || y <= 2 ? 0.72f : 0.9f;
                    return new Color(bevel, bevel, bevel, 1f);
                }

                // Two-tone fill in 2-texel horizontal bands for a hand-pixelled look.
                float fill = ((y / 2) % 2 == 0) ? 0.86f : 0.84f;
                return new Color(fill, fill, fill, 1f);
            }))
            {
                SetBorder(UiAssets.PanelRoundPath, PanelBorder);
            }

            // Pixel ring: a 2-texel band following the same stepped outline.
            if (Write(UiAssets.PanelFramePath, PanelSize, (x, y, size) =>
            {
                if (!InsidePixelShape(x, y, size))
                {
                    return Color.clear;
                }

                int edge = EdgeDistance(x, y, size);
                return edge <= 1 ? Color.white : edge == 2 ? new Color(1f, 1f, 1f, 0.35f) : Color.clear;
            }))
            {
                SetBorder(UiAssets.PanelFramePath, PanelBorder);
            }
        }

        /// <summary>Texture size of the pixel panels; each texel shows as 4 canvas units (PPU 25).</summary>
        private const int PanelSize = 32;
        private const int PanelBorder = 8;
        private const int CornerSteps = 3;

        /// <summary>Square with corners cut in pixel steps (3, 2, 1 texels).</summary>
        private static bool InsidePixelShape(int x, int y, int size)
        {
            int dx = Mathf.Min(x, size - 1 - x);
            int dy = Mathf.Min(y, size - 1 - y);
            return dx + dy >= CornerSteps;
        }

        /// <summary>Texel distance to the stepped outline (0 = outermost ring).</summary>
        private static int EdgeDistance(int x, int y, int size)
        {
            int dx = Mathf.Min(x, size - 1 - x);
            int dy = Mathf.Min(y, size - 1 - y);
            int straight = Mathf.Min(dx, dy);
            int diagonal = dx + dy - CornerSteps;
            return Mathf.Max(0, Mathf.Min(straight, diagonal));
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
