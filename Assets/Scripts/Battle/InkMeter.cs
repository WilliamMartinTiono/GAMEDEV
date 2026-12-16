using UnityEngine;

namespace Lexoria.Battle
{
    /// <summary>
    /// Lexicon Burst gauge. Every letter spelled adds ink and gems add extra;
    /// when the gauge is full the next valid word becomes a Burst
    /// (double damage and a full board cleanse), then the gauge empties.
    /// </summary>
    public sealed class InkMeter
    {
        public const float PerLetter = 0.05f;
        public const float PerGem = 0.08f;
        public const float BurstMultiplier = 2f;

        public float Value { get; private set; }

        public bool Ready => Value >= 0.999f;

        /// <summary>Adds ink for a word. Returns true when this word filled the gauge.</summary>
        public bool Add(int letters, int gems)
        {
            bool wasReady = Ready;
            Value = Mathf.Clamp01(Value + Mathf.Max(0, letters) * PerLetter + Mathf.Max(0, gems) * PerGem);
            return !wasReady && Ready;
        }

        public void Fill()
        {
            Value = 1f;
        }

        public void Consume()
        {
            Value = 0f;
        }
    }
}
