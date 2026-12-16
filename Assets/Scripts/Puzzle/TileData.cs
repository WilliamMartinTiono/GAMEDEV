using UnityEngine;

namespace Lexoria.Puzzle
{
    /// <summary>
    /// One drawable letter. The board draws letters by weight; damage uses the
    /// value. "Qu" is a single tile that spells two letters and reuses the Q art.
    /// </summary>
    [CreateAssetMenu(fileName = "Tile_A", menuName = "Lexoria/Tile Data", order = 10)]
    public sealed class TileData : ScriptableObject
    {
        [Tooltip("Text the tile spells: a single letter, or Qu.")]
        [SerializeField] private string _letter = "A";

        [Tooltip("Damage value: 1 common, 2 uncommon, 3 rare.")]
        [Range(1, 3)]
        [SerializeField] private int _value = 1;

        [Tooltip("Relative draw weight (English letter frequency x 100).")]
        [Min(0)]
        [SerializeField] private int _weight = 100;

        [SerializeField] private bool _isVowel;

        [Tooltip("Index in a chapter's alphabet sheet: A = 0 ... Z = 25.")]
        [Range(0, 25)]
        [SerializeField] private int _spriteIndex;

        public string Letter => _letter;
        public int Value => _value;
        public int Weight => _weight;
        public bool IsVowel => _isVowel;
        public int SpriteIndex => _spriteIndex;
        public bool IsQu => _letter == "Qu";

        /// <summary>Letters this tile contributes to word length (Qu counts as 2).</summary>
        public int LetterCount => string.IsNullOrEmpty(_letter) ? 0 : _letter.Length;

        /// <summary>True for J, K, Qu, X, Z: these tiles make a word critical.</summary>
        public bool IsHardLetter => _value >= 3;

#if UNITY_EDITOR
        public void EditorSetup(string letter, int value, int weight, bool isVowel, int spriteIndex)
        {
            _letter = letter;
            _value = value;
            _weight = weight;
            _isVowel = isVowel;
            _spriteIndex = spriteIndex;
        }
#endif
    }
}
