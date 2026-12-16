using System;
using UnityEngine;

namespace Lexoria.Managers
{
    public enum TurnPhase
    {
        Setup = 0,
        PlayerTurn = 1,
        Resolving = 2,
        EnemyTurn = 3,
        BattleOver = 4
    }

    /// <summary>
    /// Turn state for the battle scene. Order of one round:
    /// player turn (free actions, then one word) - resolve - win check -
    /// enemy turn - round end (statuses tick, cooldowns tick) - next intent.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TurnManager : ManagerBase<TurnManager>
    {
        public TurnPhase Phase { get; private set; } = TurnPhase.Setup;
        public int TurnNumber { get; private set; }
        public int EnemyTurnNumber { get; private set; }

        /// <summary>True while the player may drag words, use skills and swap Guardians.</summary>
        public bool PlayerCanAct => Phase == TurnPhase.PlayerTurn;

        public event Action<TurnPhase> PhaseChanged;
        public event Action<int> TurnStarted;

        public void ResetForBattle()
        {
            TurnNumber = 0;
            EnemyTurnNumber = 0;
            SetPhase(TurnPhase.Setup);
        }

        public void BeginPlayerTurn()
        {
            TurnNumber++;
            SetPhase(TurnPhase.PlayerTurn);
            TurnStarted?.Invoke(TurnNumber);
        }

        public void BeginResolving()
        {
            SetPhase(TurnPhase.Resolving);
        }

        public void BeginEnemyTurn()
        {
            EnemyTurnNumber++;
            SetPhase(TurnPhase.EnemyTurn);
        }

        public void EndBattle()
        {
            SetPhase(TurnPhase.BattleOver);
        }

        private void SetPhase(TurnPhase phase)
        {
            if (Phase == phase)
            {
                return;
            }

            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
