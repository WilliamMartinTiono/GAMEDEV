using System.Collections.Generic;
using System.Text;
using Lexoria.Utilities;

namespace Lexoria.Battle
{
    public enum StatusType
    {
        Poison = 0,
        Stun = 1,
        DefenceUp = 2,
        Shield = 3,
        Dodge = 4,
        Guard = 5,

        /// <summary>Dark Howl: the hero's words deal 25% less damage.</summary>
        Weaken = 6,

        /// <summary>The enemy slips away from words shorter than 5 letters.</summary>
        Evade = 7,

        /// <summary>Fire damage at the end of each round, like poison.</summary>
        Burn = 8,

        /// <summary>Iris's prism ward: incoming damage is reduced by 20%.</summary>
        Ward = 9
    }

    public sealed class StatusEffect
    {
        public StatusType Type;

        /// <summary>Turns left. Shield and Dodge last until used (0 = no limit).</summary>
        public int Turns;

        /// <summary>Poison damage, Shield points or Guard armour.</summary>
        public int Amount;

        public bool IsDebuff => Type == StatusType.Poison || Type == StatusType.Stun || Type == StatusType.Weaken || Type == StatusType.Burn;
    }

    /// <summary>Status list for one combatant. Same-type effects merge.</summary>
    public sealed class StatusContainer
    {
        private readonly List<StatusEffect> _effects = new List<StatusEffect>();

        public IReadOnlyList<StatusEffect> Effects => _effects;

        public void Add(StatusType type, int turns, int amount = 0)
        {
            StatusEffect existing = Get(type);
            if (existing != null)
            {
                existing.Turns = existing.Turns == 0 || turns == 0 ? 0 : System.Math.Max(existing.Turns, turns);
                existing.Amount = type == StatusType.Shield ? existing.Amount + amount : System.Math.Max(existing.Amount, amount);
                return;
            }

            _effects.Add(new StatusEffect { Type = type, Turns = turns, Amount = amount });
        }

        public StatusEffect Get(StatusType type)
        {
            for (int i = 0; i < _effects.Count; i++)
            {
                if (_effects[i].Type == type)
                {
                    return _effects[i];
                }
            }

            return null;
        }

        public bool Has(StatusType type)
        {
            return Get(type) != null;
        }

        public void Remove(StatusType type)
        {
            _effects.RemoveAll(e => e.Type == type);
        }

        public int RemoveDebuffs()
        {
            return _effects.RemoveAll(e => e.IsDebuff);
        }

        public void Clear()
        {
            _effects.Clear();
        }

        /// <summary>Counts down timed effects and drops the expired ones.</summary>
        public void TickDurations(StatusType type)
        {
            StatusEffect effect = Get(type);
            if (effect == null || effect.Turns == 0)
            {
                return;
            }

            effect.Turns--;
            if (effect.Turns <= 0)
            {
                _effects.Remove(effect);
            }
        }

        public string Describe()
        {
            if (_effects.Count == 0)
            {
                return string.Empty;
            }

            var builder = new StringBuilder();
            foreach (StatusEffect effect in _effects)
            {
                if (builder.Length > 0)
                {
                    builder.Append("  ");
                }

                switch (effect.Type)
                {
                    case StatusType.Poison:
                        builder.Append(Loc.Get("status.poison")).Append(' ').Append(effect.Amount).Append(" (").Append(effect.Turns).Append(')');
                        break;
                    case StatusType.Shield:
                        builder.Append(Loc.Get("status.shield")).Append(' ').Append(effect.Amount);
                        break;
                    case StatusType.Guard:
                        builder.Append(Loc.Get("status.guard")).Append(" +").Append(effect.Amount);
                        break;
                    case StatusType.Stun:
                        builder.Append(Loc.Get("status.stun"));
                        break;
                    case StatusType.Dodge:
                        builder.Append(Loc.Get("status.dodge"));
                        break;
                    case StatusType.DefenceUp:
                        builder.Append(Loc.Get("status.defenceup")).Append(" (").Append(effect.Turns).Append(')');
                        break;
                    case StatusType.Weaken:
                        builder.Append(Loc.Get("status.weaken")).Append(" (").Append(effect.Turns).Append(')');
                        break;
                    case StatusType.Evade:
                        builder.Append(Loc.Get("status.evade"));
                        break;
                    case StatusType.Burn:
                        builder.Append(Loc.Get("status.burn")).Append(' ').Append(effect.Amount).Append(" (").Append(effect.Turns).Append(')');
                        break;
                    case StatusType.Ward:
                        builder.Append(Loc.Get("status.ward")).Append(" (").Append(effect.Turns).Append(')');
                        break;
                }
            }

            return builder.ToString();
        }
    }
}
