using System.Collections.Generic;
using Lexoria.Battle;
using Lexoria.Characters;
using Lexoria.Puzzle;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>Single access point for the content in the GameDatabase.</summary>
    [DisallowMultipleComponent]
    public sealed class ResourceManager : ManagerBase<ResourceManager>
    {
        [SerializeField] private GameDatabase _database;

        public GameDatabase Database => _database;
        public CharacterData Hero => _database.Hero;
        public IReadOnlyList<CharacterData> Companions => _database.Companions;
        public IReadOnlyList<TileData> Tiles => _database.Tiles;
        public WordDatabase Words => _database.Words;
        public int ChapterCount => _database.Chapters.Count;

        protected override void OnInitialize()
        {
            if (_database == null)
            {
                _database = Resources.Load<GameDatabase>(GameDatabase.ResourcePath);
            }

            if (_database == null)
            {
                Debug.LogError("[Lexoria] GameDatabase not found in Resources. Run Lexoria > Build Project.");
            }
        }

        public ChapterData GetChapter(int index)
        {
            IReadOnlyList<ChapterData> chapters = _database.Chapters;
            return index >= 0 && index < chapters.Count ? chapters[index] : null;
        }
    }
}
