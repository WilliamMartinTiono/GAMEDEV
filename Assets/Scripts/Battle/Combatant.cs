using System;
using UnityEngine;

namespace Lexoria.Battle
{
    /// <summary>Outcome of one incoming hit after defences.</summary>
    public struct HitResult
    {
        public int Incoming;
        public int Absorbed;
        public int Dealt;
        public bool Dodged;
    }

    /// <summary>Runtime HP, armour and statuses of the hero or an enemy.</summary>
    public sealed class Combatant
    {
        /// <summary>Damage taken while Defence Up is active is multiplied by this.</summary>
        public const float DefenceUpFactor = 0.6f;
        public const float WardFactor = 0.8f;

        public Combatant(string name, int maxHp, int currentHp, int armour)
        {
            Name = name;
            MaxHp = Mathf.Max(1, maxHp);
            Hp = Mathf.Clamp(currentHp, 0, MaxHp);
            BaseArmour = Mathf.Max(0, armour);
        }

        public string Name { get; }
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public int BaseArmour { get; }
        public StatusContainer Statuses { get; } = new StatusContainer();

        public bool IsDead => Hp <= 0;
        public float HpRatio => Hp / (float)MaxHp;

        public int Armour
        {
            get
            {
                StatusEffect guard = Statuses.Get(StatusType.Guard);
                return BaseArmour + (guard != null ? guard.Amount : 0);
            }
        }

        public event Action<Combatant> Changed;

        /// <summary>Applies dodge, defence and shield, then removes HP.</summary>
        public HitResult TakeHit(int amount, bool canDodge = true)
        {
            var result = new HitResult { Incoming = Mathf.Max(0, amount) };
            if (canDodge && Statuses.Has(StatusType.Dodge))
            {
                Statuses.Remove(StatusType.Dodge);
                result.Dodged = true;
                Changed?.Invoke(this);
                return result;
            }

            int damage = result.Incoming;
            if (Statuses.Has(StatusType.DefenceUp))
            {
                damage = Mathf.RoundToInt(damage * DefenceUpFactor);
            }

            if (Statuses.Has(StatusType.Ward))
            {
                damage = Mathf.RoundToInt(damage * WardFactor);
            }

            StatusEffect shield = Statuses.Get(StatusType.Shield);
            if (shield != null && damage > 0)
            {
                int absorbed = Mathf.Min(shield.Amount, damage);
                shield.Amount -= absorbed;
                damage -= absorbed;
                result.Absorbed = absorbed;
                if (shield.Amount <= 0)
                {
                    Statuses.Remove(StatusType.Shield);
                }
            }

            result.Dealt = LoseHp(damage);
            return result;
        }

        /// <summary>Removes HP directly (poison, word damage after armour).</summary>
        public int LoseHp(int amount)
        {
            int dealt = Mathf.Clamp(amount, 0, Hp);
            Hp -= dealt;
            Changed?.Invoke(this);
            return dealt;
        }

        public int Heal(int amount)
        {
            int healed = Mathf.Clamp(amount, 0, MaxHp - Hp);
            Hp += healed;
            Changed?.Invoke(this);
            return healed;
        }

        public void NotifyChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
