using UnityEngine;

namespace Lexoria.Utilities
{
    /// <summary>
    /// Builds short synthesized sound effects at runtime. Used because the
    /// official asset pack ships no audio; real clips assigned on the
    /// AudioManager always take priority over these.
    /// </summary>
    public static class ProceduralAudio
    {
        private const int SampleRate = 44100;

        public enum Wave
        {
            Sine,
            Square,
            Triangle,
            Noise
        }

        public static AudioClip Tone(string name, float startHz, float endHz, float seconds, Wave wave, float volume = 0.5f)
        {
            int count = Mathf.Max(1, Mathf.RoundToInt(seconds * SampleRate));
            float[] data = new float[count];
            float phase = 0f;
            uint noise = 22222u;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float hz = Mathf.Lerp(startHz, endHz, t);
                phase += hz / SampleRate;
                phase -= Mathf.Floor(phase);
                float sample;
                switch (wave)
                {
                    case Wave.Square:
                        sample = phase < 0.5f ? 1f : -1f;
                        break;
                    case Wave.Triangle:
                        sample = 4f * Mathf.Abs(phase - 0.5f) - 1f;
                        break;
                    case Wave.Noise:
                        noise ^= noise << 13;
                        noise ^= noise >> 17;
                        noise ^= noise << 5;
                        sample = (noise / (float)uint.MaxValue) * 2f - 1f;
                        break;
                    default:
                        sample = Mathf.Sin(phase * Mathf.PI * 2f);
                        break;
                }

                float attack = Mathf.Clamp01(t / 0.05f);
                float release = 1f - t;
                data[i] = sample * attack * release * release * volume;
            }

            AudioClip clip = AudioClip.Create(name, count, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        /// <summary>Plays several tones one after another inside a single clip.</summary>
        public static AudioClip Arpeggio(string name, float[] notesHz, float noteSeconds, Wave wave, float volume = 0.4f)
        {
            int perNote = Mathf.RoundToInt(noteSeconds * SampleRate);
            float[] data = new float[perNote * notesHz.Length];
            for (int n = 0; n < notesHz.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < perNote; i++)
                {
                    float t = i / (float)perNote;
                    phase += notesHz[n] / SampleRate;
                    phase -= Mathf.Floor(phase);
                    float sample = wave == Wave.Square ? (phase < 0.5f ? 1f : -1f) * 0.6f : Mathf.Sin(phase * Mathf.PI * 2f);
                    float env = Mathf.Clamp01(t / 0.04f) * (1f - t);
                    data[n * perNote + i] = sample * env * volume;
                }
            }

            AudioClip clip = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
