using System.IO;
using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Two technical textures the official pack does not contain: a white
    /// pixel for fill bars and a soft radial glow for bursts, auras and shadows.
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
        }

        private static void Write(string assetPath, int size, System.Func<int, int, int, Color> pixel)
        {
            if (File.Exists(assetPath))
            {
                return;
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
        }
    }
}
