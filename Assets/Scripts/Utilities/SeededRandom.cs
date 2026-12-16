using System;
using System.Collections.Generic;

namespace Lexoria.Utilities
{
    /// <summary>
    /// Deterministic xoshiro128** generator seeded through SplitMix64.
    /// The same seed gives the same sequence on every platform.
    /// </summary>
    public sealed class SeededRandom
    {
        private const float FloatUnit = 1f / 16777216f;

        private uint _s0;
        private uint _s1;
        private uint _s2;
        private uint _s3;

        public int Seed { get; }

        public SeededRandom(int seed)
        {
            Seed = seed;
            ulong state = unchecked((ulong)(uint)seed);
            ulong first = SplitMix64(ref state);
            ulong second = SplitMix64(ref state);
            _s0 = (uint)first;
            _s1 = (uint)(first >> 32);
            _s2 = (uint)second;
            _s3 = (uint)(second >> 32);
            if ((_s0 | _s1 | _s2 | _s3) == 0u)
            {
                _s0 = 0x9E3779B9u;
            }
        }

        /// <summary>Creates a generator from the system clock. Never returns seed 0.</summary>
        public static SeededRandom FromTime()
        {
            int seed = unchecked((int)DateTime.UtcNow.Ticks ^ Environment.TickCount);
            return new SeededRandom(seed == 0 ? 1 : seed);
        }

        public uint NextUInt()
        {
            unchecked
            {
                uint result = RotateLeft(_s1 * 5u, 7) * 9u;
                uint t = _s1 << 9;
                _s2 ^= _s0;
                _s3 ^= _s1;
                _s1 ^= _s2;
                _s0 ^= _s3;
                _s2 ^= t;
                _s3 = RotateLeft(_s3, 11);
                return result;
            }
        }

        /// <summary>Uniform int in [minInclusive, maxExclusive).</summary>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive));
            }

            unchecked
            {
                uint range = (uint)(maxExclusive - minInclusive);
                return minInclusive + (int)NextBounded(range);
            }
        }

        /// <summary>Uniform float in [0, 1).</summary>
        public float NextFloat()
        {
            return (NextUInt() >> 8) * FloatUnit;
        }

        public bool Chance(float probability)
        {
            if (probability <= 0f)
            {
                return false;
            }

            return probability >= 1f || NextFloat() < probability;
        }

        public void Shuffle<T>(IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = NextInt(0, i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        public T Pick<T>(IList<T> list)
        {
            return list[NextInt(0, list.Count)];
        }

        private uint NextBounded(uint range)
        {
            unchecked
            {
                ulong product = (ulong)NextUInt() * range;
                uint low = (uint)product;
                if (low < range)
                {
                    uint threshold = (0u - range) % range;
                    while (low < threshold)
                    {
                        product = (ulong)NextUInt() * range;
                        low = (uint)product;
                    }
                }

                return (uint)(product >> 32);
            }
        }

        private static uint RotateLeft(uint value, int count)
        {
            return (value << count) | (value >> (32 - count));
        }

        private static ulong SplitMix64(ref ulong state)
        {
            unchecked
            {
                state += 0x9E3779B97F4A7C15UL;
                ulong z = state;
                z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
                z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
                return z ^ (z >> 31);
            }
        }
    }
}
