using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
#if LEXORIA_2D_SPRITE
using UnityEditor.U2D.Sprites;
#endif

namespace Lexoria.EditorTools
{
    /// <summary>
    /// Applies import rules to every texture in Assets/Art and slices the
    /// alphabet sheets and the Heart Bar sheet into named sprites.
    /// </summary>
    internal static class SpriteSlicer
    {
        public static void ConfigureAll()
        {
            string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" });
            try
            {
                AssetDatabase.StartAssetEditing();
                foreach (string guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!(AssetImporter.GetAtPath(path) is TextureImporter importer))
                    {
                        continue;
                    }

                    ArtImportRule rule = ArtImportRule.For(path);
                    if (!rule.Matches(importer))
                    {
                        rule.Apply(importer);
                        importer.SaveAndReimport();
                    }
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string file = Path.GetFileName(path);
                if (SpriteSliceTable.Sheets.TryGetValue(file, out SliceRect[] rects))
                {
                    Slice(path, rects);
                }
                else if (file == SpriteSliceTable.HeartBarFile)
                {
                    Slice(path, SpriteSliceTable.HeartBar);
                }
            }
        }

        /// <summary>Loads the sub-sprites of a sliced sheet by name.</summary>
        public static Dictionary<string, Sprite> LoadSprites(string path)
        {
            var result = new Dictionary<string, Sprite>();
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset is Sprite sprite && !result.ContainsKey(sprite.name))
                {
                    result.Add(sprite.name, sprite);
                }
            }

            return result;
        }

        private static bool IsSliced(string path, SliceRect[] rects)
        {
            Dictionary<string, Sprite> sprites = LoadSprites(path);
            return rects.All(r => sprites.ContainsKey(r.Name));
        }

        private static void Slice(string path, SliceRect[] rects)
        {
            if (IsSliced(path, rects))
            {
                return;
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.spriteImportMode = SpriteImportMode.Multiple;

#if LEXORIA_2D_SPRITE
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var spriteRects = new List<SpriteRect>(rects.Length);
            foreach (SliceRect slice in rects)
            {
                spriteRects.Add(new SpriteRect
                {
                    name = slice.Name,
                    rect = new Rect(slice.X, slice.Y, slice.Width, slice.Height),
                    alignment = SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f),
                    spriteID = GUID.Generate()
                });
            }

            provider.SetSpriteRects(spriteRects.ToArray());
            var nameIds = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
            if (nameIds != null)
            {
                nameIds.SetNameFileIdPairs(spriteRects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
            }

            provider.Apply();
#else
#pragma warning disable 618
            importer.spritesheet = rects.Select(r => new SpriteMetaData
            {
                name = r.Name,
                rect = new Rect(r.X, r.Y, r.Width, r.Height),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            }).ToArray();
#pragma warning restore 618
#endif
            importer.SaveAndReimport();
            Debug.Log($"[Lexoria] Sliced {rects.Length} sprites in {path}");
        }
    }
}
