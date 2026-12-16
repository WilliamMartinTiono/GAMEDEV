using System.Collections.Generic;
using Lexoria.Battle;
using Lexoria.Characters;
using Lexoria.Puzzle;
using UnityEngine;

namespace Lexoria.Managers
{
    /// <summary>
    /// Root of all game content. Lives at Resources/GameDatabase so the
    /// bootstrap can find it from any scene.
    /// </summary>
    [CreateAssetMenu(fileName = "GameDatabase", menuName = "Lexoria/Game Database", order = 0)]
    public sealed class GameDatabase : ScriptableObject
    {
        public const string ResourcePath = "GameDatabase";

        [Tooltip("Persistent managers prefab, spawned once before the first scene loads.")]
        [SerializeField] private GameObject _managersPrefab;

        [SerializeField] private CharacterData _hero;
        [SerializeField] private List<CharacterData> _companions = new List<CharacterData>();
        [SerializeField] private List<ChapterData> _chapters = new List<ChapterData>();
        [SerializeField] private List<TileData> _tiles = new List<TileData>();
        [SerializeField] private List<ItemData> _items = new List<ItemData>();
        [SerializeField] private WordDatabase _words;

        public GameObject ManagersPrefab => _managersPrefab;
        public CharacterData Hero => _hero;
        public IReadOnlyList<CharacterData> Companions => _companions;
        public IReadOnlyList<ChapterData> Chapters => _chapters;
        public IReadOnlyList<TileData> Tiles => _tiles;
        public IReadOnlyList<ItemData> Items => _items;
        public WordDatabase Words => _words;

#if UNITY_EDITOR
        public void EditorSetup(GameObject managersPrefab, CharacterData hero, List<CharacterData> companions, List<ChapterData> chapters, List<TileData> tiles, List<ItemData> items, WordDatabase words)
        {
            _managersPrefab = managersPrefab;
            _hero = hero;
            _companions = companions;
            _chapters = chapters;
            _tiles = tiles;
            _items = items;
            _words = words;
        }
#endif
    }
}
