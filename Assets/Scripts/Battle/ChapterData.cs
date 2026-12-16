using System.Collections.Generic;
using UnityEngine;

namespace Lexoria.Battle
{
    /// <summary>A chapter: its art set and the ordered list of battles.</summary>
    [CreateAssetMenu(fileName = "Chapter_", menuName = "Lexoria/Chapter Data", order = 6)]
    public sealed class ChapterData : ScriptableObject
    {
        [Min(1)]
        [SerializeField] private int _number = 1;

        [SerializeField] private string _titleKey = "chapter.1";
        [SerializeField] private Sprite _background;

        [Tooltip("Alphabet tile sprites A..Z for this chapter (26 entries).")]
        [SerializeField] private Sprite[] _letterSprites = new Sprite[26];

        [SerializeField] private List<BattleData> _battles = new List<BattleData>();

        [Tooltip("Share of max HP restored after each won battle.")]
        [Range(0f, 1f)]
        [SerializeField] private float _healOnWin = 0.2f;

        [SerializeField] private Color _accent = Color.white;

        [Tooltip("Letter grid size (columns = rows). Later chapters use a bigger board.")]
        [Range(3, 6)]
        [SerializeField] private int _boardSize = 4;

        [Tooltip("Looping background sound for this chapter's battles.")]
        [SerializeField] private AudioClip _ambience;

        public int Number => _number;
        public string TitleKey => _titleKey;
        public Sprite Background => _background;
        public IReadOnlyList<Sprite> LetterSprites => _letterSprites;
        public IReadOnlyList<BattleData> Battles => _battles;
        public float HealOnWin => _healOnWin;
        public Color Accent => _accent;
        public int BoardSize => Mathf.Clamp(_boardSize, 3, 6);
        public AudioClip Ambience => _ambience;

#if UNITY_EDITOR
        public void EditorSetAmbience(AudioClip clip)
        {
            _ambience = clip;
        }
#endif

        /// <summary>Board grows with the story: 4x4 for chapters 1-2, 5x5 from chapter 3.</summary>
        public static int DefaultBoardSize(int chapterNumber)
        {
            return chapterNumber >= 3 ? 5 : 4;
        }

        public Sprite GetLetterSprite(int index)
        {
            return _letterSprites != null && index >= 0 && index < _letterSprites.Length ? _letterSprites[index] : null;
        }

        public EnemyData Boss
        {
            get
            {
                for (int i = _battles.Count - 1; i >= 0; i--)
                {
                    if (_battles[i] != null && _battles[i].IsBoss)
                    {
                        return _battles[i].Enemy;
                    }
                }

                return null;
            }
        }

#if UNITY_EDITOR
        public void EditorSetup(int number, string titleKey, Sprite background, Sprite[] letters, List<BattleData> battles, float healOnWin, Color accent)
        {
            _boardSize = DefaultBoardSize(number);
            _number = number;
            _titleKey = titleKey;
            _background = background;
            _letterSprites = letters;
            _battles = battles;
            _healOnWin = healOnWin;
            _accent = accent;
        }
#endif
    }
}
