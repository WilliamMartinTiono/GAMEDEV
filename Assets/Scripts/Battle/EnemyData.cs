using System;
using System.Collections.Generic;
using Lexoria.Puzzle;
using UnityEngine;

namespace Lexoria.Battle
{
    public enum EnemyActionType
    {
        Attack = 0,
        HeavyAttack = 1,
        Poison = 2,
        Curse = 3,
        Heal = 4,
        Guard = 5,
        Drain = 6,

        /// <summary>Locks Power tiles for Duration enemy turns.</summary>
        Lock = 7,

        /// <summary>Takes Power seconds off the player's next turn timer.</summary>
        Haste = 8,

        /// <summary>Until the next enemy turn, words shorter than 5 letters miss.</summary>
        Evade = 9,

        /// <summary>Two quick hits of Attack x Power each.</summary>
        DoubleStrike = 10,

        /// <summary>Dark Howl: weakens the hero's words for Duration turns and scrambles the board.</summary>
        Weaken = 11,

        /// <summary>Shuffles every letter on the board.</summary>
        Scramble = 12,

        /// <summary>A hit that also sets the hero on fire for Duration turns.</summary>
        Burn = 13,

        /// <summary>Word Erasure: Power tiles vanish and come back as hard letters.</summary>
        Erase = 14,

        /// <summary>Absolute Darkness: locks Power percent of the board for Duration turns.</summary>
        Darkness = 15,

        /// <summary>Elemental Chaos: fire, ice and thunder at once (hit, burn and two locks).</summary>
        Chaos = 16
    }

    /// <summary>One entry of an enemy's move pool.</summary>
    [Serializable]
    public sealed class EnemyActionData
    {
        [SerializeField] private EnemyActionType _type;

        [Min(1)]
        [SerializeField] private int _weight = 10;

        [Tooltip("Attack/Heavy/Drain: multiplier on Attack. Poison: damage per turn. Curse: tiles. Heal: share of max HP. Guard: armour.")]
        [SerializeField] private float _power = 1f;

        [Tooltip("Turns for Poison and Guard.")]
        [Min(0)]
        [SerializeField] private int _duration;

        public EnemyActionData()
        {
        }

        public EnemyActionData(EnemyActionType type, int weight, float power, int duration)
        {
            _type = type;
            _weight = weight;
            _power = power;
            _duration = duration;
        }

        public EnemyActionType Type => _type;
        public int Weight => _weight;
        public float Power => _power;
        public int Duration => _duration;
    }

    [CreateAssetMenu(fileName = "Enemy_", menuName = "Lexoria/Enemy Data", order = 4)]
    public sealed class EnemyData : ScriptableObject
    {
        [SerializeField] private string _displayName = "Enemy";
        [SerializeField] private Sprite _sprite;

        [Tooltip("Optional sprite-sheet animation (Lexoria > Build Animations fills this in).")]
        [SerializeField] private RuntimeAnimatorController _animator;

        [Tooltip("Final-boss rule: every word category is a weakness the first time it is used in the battle.")]
        [SerializeField] private bool _weakToEveryCategory;
        [SerializeField] private bool _isBoss;

        [Min(1)]
        [SerializeField] private int _maxHp = 80;

        [Min(0)]
        [SerializeField] private int _attack = 8;

        [Tooltip("Flat damage removed from every word.")]
        [Min(0)]
        [SerializeField] private int _armour;

        [Tooltip("Words of this category deal x1.5 damage. Bosses only.")]
        [SerializeField] private WordCategory _weakCategory;

        [Tooltip("Lord Oblivion's seals: HP is split into this many segments.")]
        [Min(0)]
        [SerializeField] private int _seals;

        [Tooltip("Boss: every Nth turn is a telegraphed Heavy Strike (0 = never forced).")]
        [Min(0)]
        [SerializeField] private int _heavyEvery;

        [SerializeField] private List<EnemyActionData> _actions = new List<EnemyActionData>();

        [Tooltip("Visual scale of the sprite in battle.")]
        [SerializeField] private float _scale = 1f;

        public string DisplayName => _displayName;
        public Sprite Sprite => _sprite;
        public RuntimeAnimatorController Animator => _animator;
        public bool WeakToEveryCategory => _weakToEveryCategory;

#if UNITY_EDITOR
        public void EditorSetWeakToEveryCategory(bool value)
        {
            _weakToEveryCategory = value;
        }
#endif
        public bool IsBoss => _isBoss;
        public int MaxHp => _maxHp;
        public int Attack => _attack;
        public int Armour => _armour;
        public WordCategory WeakCategory => _weakCategory;
        public int Seals => _seals;
        public int HeavyEvery => _heavyEvery;
        public IReadOnlyList<EnemyActionData> Actions => _actions;
        public float Scale => _scale;

#if UNITY_EDITOR
        public void EditorSetup(string displayName, Sprite sprite, bool isBoss, int maxHp, int attack, int armour, WordCategory weak, int seals, int heavyEvery, List<EnemyActionData> actions, float scale)
        {
            _displayName = displayName;
            _sprite = sprite;
            _isBoss = isBoss;
            _maxHp = maxHp;
            _attack = attack;
            _armour = armour;
            _weakCategory = weak;
            _seals = seals;
            _heavyEvery = heavyEvery;
            _actions = actions;
            _scale = scale;
        }
#endif
    }
}
