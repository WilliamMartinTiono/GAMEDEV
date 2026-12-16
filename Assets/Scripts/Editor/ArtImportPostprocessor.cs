using UnityEditor;
using UnityEngine;

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Import rules for everything under Assets/Art: Sprite (2D and UI),
    /// sprite mode, pixels per unit, filtering and compression per folder.
    /// Slicing of the sheets is done by <see cref="SpriteSlicer"/>.
    /// </summary>
    public sealed class ArtImportPostprocessor : AssetPostprocessor
    {
        public const string ArtRoot = "Assets/Art/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(ArtRoot))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            ArtImportRule rule = ArtImportRule.For(assetPath);
            rule.Apply(importer);
        }
    }

    /// <summary>Per-folder texture settings.</summary>
    internal readonly struct ArtImportRule
    {
        private ArtImportRule(SpriteImportMode mode, float pixelsPerUnit, int maxSize, TextureImporterCompression compression, bool mipmaps = false, bool pixelArt = false)
        {
            PixelArt = pixelArt;
            Mipmaps = mipmaps;
            Mode = mode;
            PixelsPerUnit = pixelsPerUnit;
            MaxSize = maxSize;
            Compression = compression;
        }

        public SpriteImportMode Mode { get; }
        public float PixelsPerUnit { get; }
        public int MaxSize { get; }
        public TextureImporterCompression Compression { get; }

        /// <summary>Art drawn far below its source size gets mipmaps so it stays sharp instead of shimmering.</summary>
        public bool Mipmaps { get; }

        /// <summary>Sprite-sheet animation frames: crisp point filtering, no compression.</summary>
        public bool PixelArt { get; }

        private FilterMode Filter => PixelArt ? FilterMode.Point : Mipmaps ? FilterMode.Trilinear : FilterMode.Bilinear;

        public static ArtImportRule For(string path)
        {
            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Animations/"))
            {
                return new ArtImportRule(SpriteImportMode.Multiple, 100f, 8192, TextureImporterCompression.Uncompressed, false, true);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Pixel/Tiles/"))
            {
                // Pixel alphabet sheets: sliced like the originals, crisp point filtering.
                return new ArtImportRule(SpriteImportMode.Multiple, 330f, 2048, TextureImporterCompression.CompressedHQ, false, true);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Pixel/"))
            {
                return new ArtImportRule(SpriteImportMode.Single, 100f, 2048, TextureImporterCompression.Uncompressed, false, true);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "UI/Generated/") && path.Contains("Pixel"))
            {
                // Pixel panels: 4 canvas units per texel, so every panel shares one pixel grid.
                return new ArtImportRule(SpriteImportMode.Single, 25f, 256, TextureImporterCompression.Uncompressed, false, true);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "UI/Generated/"))
            {
                return new ArtImportRule(SpriteImportMode.Single, 100f, 256, TextureImporterCompression.Uncompressed);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Tiles/"))
            {
                return new ArtImportRule(SpriteImportMode.Multiple, 330f, 2048, TextureImporterCompression.CompressedHQ, true);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Background/"))
            {
                return new ArtImportRule(SpriteImportMode.Single, 100f, 2048, TextureImporterCompression.CompressedHQ);
            }

            if (path.StartsWith(ArtImportPostprocessor.ArtRoot + "Characters/") || path.StartsWith(ArtImportPostprocessor.ArtRoot + "Enemies/"))
            {
                return new ArtImportRule(SpriteImportMode.Single, 512f, 2048, TextureImporterCompression.CompressedHQ, true);
            }

            if (path.EndsWith("/" + SpriteSliceTable.HeartBarFile))
            {
                return new ArtImportRule(SpriteImportMode.Multiple, 100f, 2048, TextureImporterCompression.CompressedHQ, true);
            }

            return new ArtImportRule(SpriteImportMode.Single, 100f, 2048, TextureImporterCompression.Compressed);
        }

        /// <summary>True if the importer already matches this rule.</summary>
        public bool Matches(TextureImporter importer)
        {
            return importer.textureType == TextureImporterType.Sprite
                && importer.spriteImportMode == Mode
                && Mathf.Approximately(importer.spritePixelsPerUnit, PixelsPerUnit)
                && importer.maxTextureSize == MaxSize
                && importer.textureCompression == Compression
                && importer.mipmapEnabled == Mipmaps
                && importer.filterMode == Filter;
        }

        public void Apply(TextureImporter importer)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = Mode;
            importer.spritePixelsPerUnit = PixelsPerUnit;
            importer.mipmapEnabled = Mipmaps;
            importer.filterMode = Filter;
            importer.anisoLevel = Mipmaps ? 4 : 1;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = importer.DoesSourceTextureHaveAlpha();
            importer.sRGBTexture = true;
            importer.maxTextureSize = MaxSize;
            importer.textureCompression = Compression;
            importer.crunchedCompression = false;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            settings.spriteGenerateFallbackPhysicsShape = false;
            importer.SetTextureSettings(settings);
        }
    }
}
