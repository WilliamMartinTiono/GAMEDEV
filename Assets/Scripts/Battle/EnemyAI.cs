using System.Collections.Generic;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Battle
{
    /// <summary>A chosen enemy move with its resolved numbers, shown as the intent.</summary>
    public sealed class EnemyIntent
    {
        public EnemyActionType Type;
        public int Amount;
        public int Duration;

        public string Describe()
        {
            switch (Type)
            {
                case EnemyActionType.HeavyAttack:
                    return Loc.Format("intent.heavy", Amount);
                case EnemyActionType.Poison:
                    return Loc.Format("intent.poison", Amount, Duration);
                case EnemyActionType.Curse:
                    return Loc.Format("intent.curse", Amount);
                case EnemyActionType.Heal:
                    return Loc.Format("intent.heal", Amount);
                case EnemyActionType.Guard:
                    return Loc.Format("intent.guard", Amount);
                case EnemyActionType.Drain:
                    return Loc.Format("intent.drain", Amount);
                case EnemyActionType.Lock:
                    return Loc.Format("intent.lock", Amount);
                case EnemyActionType.Haste:
                    return Loc.Format("intent.haste", Amount);
                case EnemyActionType.Evade:
                    return Loc.Get("intent.evade");
                case EnemyActionType.DoubleStrike:
                    return Loc.Format("intent.double", Amount);
                case EnemyActionType.Weaken:
                    return Loc.Format("intent.weaken", Duration);
                case EnemyActionType.Scramble:
                    return Loc.Get("intent.scramble");
                case EnemyActionType.Burn:
                    return Loc.Format("intent.burn", Amount);
                case EnemyActionType.Erase:
                    return Loc.Format("intent.erase", Amount);
                case EnemyActionType.Darkness:
                    return Loc.Get("intent.darkness");
                case EnemyActionType.Chaos:
                    return Loc.Format("intent.chaos", Amount);
                default:
                    return Loc.Format("intent.attack", Amount);
            }
        }
    }

    /// <summary>
    /// Picks the next move from the enemy's weighted pool. Turn 1 is always a
    /// plain attack, heavy strikes never come twice in a row, healing is only
    /// chosen when hurt, and bosses telegraph a forced heavy strike on a rhythm.
    /// </summary>
    public sealed class EnemyAI
    {
        public const float HeavyMultiplierDefault = 1.8f;

        private readonly EnemyData _data;
        private readonly SeededRandom _random;
        private readonly List<EnemyActionData> _candidates = new List<EnemyActionData>();
        private EnemyActionType _lastType = EnemyActionType.Attack;

        public EnemyAI(EnemyData data, SeededRandom random)
        {
            _data = data;
            _random = random;
        }

        public EnemyIntent ChooseIntent(int enemyTurnNumber, Combatant self)
        {
            EnemyActionData chosen = null;

            if (enemyTurnNumber > 1 && _data.HeavyEvery > 0 && enemyTurnNumber % _data.HeavyEvery == 0)
            {
                chosen = Find(EnemyActionType.HeavyAttack);
            }

            if (chosen == null && enemyTurnNumber > 1)
            {
                chosen = PickWeighted(self);
            }

            EnemyIntent intent = chosen != null ? Resolve(chosen) : new EnemyIntent { Type = EnemyActionType.Attack, Amount = Mathf.Max(1, _data.Attack) };
            _lastType = intent.Type;
            return intent;
        }

        private EnemyActionData Find(EnemyActionType type)
        {
            foreach (EnemyActionData action in _data.Actions)
            {
                if (action != null && action.Type == type)
                {
                    return action;
                }
            }

            return null;
        }

        private EnemyActionData PickWeighted(Combatant self)
        {
            _candidates.Clear();
            int total = 0;
            foreach (EnemyActionData action in _data.Actions)
            {
                if (action == null || action.Weight <= 0)
                {
                    continue;
                }

                if (action.Type == EnemyActionType.HeavyAttack && _lastType == EnemyActionType.HeavyAttack)
                {
                    continue;
                }

                if (action.Type == EnemyActionType.Heal && (self.HpRatio > 0.6f || _lastType == EnemyActionType.Heal))
                {
                    continue;
                }

                if (action.Type == _lastType && action.Type != EnemyActionType.Attack)
                {
                    continue;
                }

                _candidates.Add(action);
                total += action.Weight;
            }

            if (total <= 0)
            {
                return null;
            }

            int roll = _random.NextInt(0, total);
            foreach (EnemyActionData action in _candidates)
            {
                roll -= action.Weight;
                if (roll < 0)
                {
                    return action;
                }
            }

            return _candidates[_candidates.Count - 1];
        }

        private EnemyIntent Resolve(EnemyActionData action)
        {
            var intent = new EnemyIntent { Type = action.Type, Duration = action.Duration };
            switch (action.Type)
            {
                case EnemyActionType.Attack:
                case EnemyActionType.Drain:
                case EnemyActionType.DoubleStrike:
                case EnemyActionType.Burn:
                case EnemyActionType.Chaos:
                    intent.Amount = Mathf.Max(1, Mathf.RoundToInt(_data.Attack * action.Power));
                    break;
                case EnemyActionType.HeavyAttack:
                    intent.Amount = Mathf.Max(1, Mathf.RoundToInt(_data.Attack * (action.Power > 0f ? action.Power : HeavyMultiplierDefault)));
                    break;
                case EnemyActionType.Heal:
                    intent.Amount = Mathf.Max(1, Mathf.RoundToInt(_data.MaxHp * action.Power));
                    break;
                default:
                    intent.Amount = Mathf.Max(1, Mathf.RoundToInt(action.Power));
                    break;
            }

            return intent;
        }
    }
}
