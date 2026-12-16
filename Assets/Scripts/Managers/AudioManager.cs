using System;
using System.Collections;
using System.Collections.Generic;
using Lexoria.Utilities;
using UnityEngine;

namespace Lexoria.Managers
{
    public enum SfxId
    {
        Click = 0,
        Select = 1,
        Deselect = 2,
        ValidWord = 3,
        InvalidWord = 4,
        Hit = 5,
        HeroHurt = 6,
        Heal = 7,
        Skill = 8,
        Victory = 9,
        Defeat = 10,
        Shield = 11,
        Typewriter = 12,
        Gem = 13,
        Burst = 14,
        SecretWord = 15,
        Potion = 16,
        Achievement = 17
    }

    public enum MusicId
    {
        None = 0,
        Menu = 1,
        Battle = 2,
        Boss = 3,
        Ending = 4
    }

    [Serializable]
    public sealed class SfxClip
    {
        public SfxId Id;
        public AudioClip Clip;
    }

    /// <summary>
    /// Music (with crossfades), chapter ambience and sound effects, with volumes
    /// from the save file. Clips assigned in the Inspector win; any effect without
    /// a clip falls back to a synthesized one, so the game is never silent.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioManager : ManagerBase<AudioManager>
    {
        private const float CrossfadeSeconds = 0.8f;
        private const float AmbienceShare = 0.45f;

        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _musicSourceB;
        [SerializeField] private AudioSource _ambienceSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private List<SfxClip> _sfxClips = new List<SfxClip>();
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _battleMusic;
        [SerializeField] private AudioClip _bossMusic;
        [SerializeField] private AudioClip _endingMusic;

        private readonly Dictionary<SfxId, AudioClip> _clips = new Dictionary<SfxId, AudioClip>();
        private MusicId _currentMusic;
        private AudioSource _activeMusic;
        private Coroutine _fade;
        private float _musicVolume = 0.7f;

        protected override void OnInitialize()
        {
            _musicSource = EnsureSource(_musicSource, true);
            _musicSourceB = EnsureSource(_musicSourceB, true);
            _ambienceSource = EnsureSource(_ambienceSource, true);
            _sfxSource = EnsureSource(_sfxSource, false);
            _activeMusic = _musicSource;

            BuildFallbackClips();
            foreach (SfxClip entry in _sfxClips)
            {
                if (entry != null && entry.Clip != null)
                {
                    _clips[entry.Id] = entry.Clip;
                }
            }
        }

        private AudioSource EnsureSource(AudioSource source, bool loop)
        {
            if (source == null)
            {
                source = gameObject.AddComponent<AudioSource>();
            }

            source.loop = loop;
            source.playOnAwake = false;
            return source;
        }

        private void Start()
        {
            if (SaveManager.Exists)
            {
                SaveManager.Instance.SettingsChanged += ApplyVolumes;
            }

            ApplyVolumes();
        }

        protected override void OnShutdown()
        {
            if (SaveManager.Exists)
            {
                SaveManager.Instance.SettingsChanged -= ApplyVolumes;
            }
        }

        private void ApplyVolumes()
        {
            float sfx = 0.8f;
            _musicVolume = 0.7f;
            if (SaveManager.Exists)
            {
                _musicVolume = SaveManager.Instance.Data.Settings.MusicVolume;
                sfx = SaveManager.Instance.Data.Settings.SfxVolume;
            }

            if (_fade == null && _activeMusic != null)
            {
                _activeMusic.volume = _musicVolume;
            }

            _ambienceSource.volume = sfx * AmbienceShare;
            _sfxSource.volume = sfx;
        }

        public void PlaySfx(SfxId id, float pitch = 1f)
        {
            if (_clips.TryGetValue(id, out AudioClip clip) && clip != null)
            {
                _sfxSource.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
                _sfxSource.PlayOneShot(clip);
            }
        }

        /// <summary>Switches the music with a short crossfade. Menu, Ending and None also stop the ambience.</summary>
        public void PlayMusic(MusicId id)
        {
            if (id != MusicId.Battle && id != MusicId.Boss)
            {
                StopAmbience();
            }

            if (_currentMusic == id && (_activeMusic.isPlaying || id == MusicId.None))
            {
                return;
            }

            _currentMusic = id;
            AudioClip clip = ClipFor(id);
            AudioSource from = _activeMusic;
            AudioSource to = clip == null ? null : (from == _musicSource ? _musicSourceB : _musicSource);
            if (to != null)
            {
                to.clip = clip;
                to.volume = 0f;
                to.Play();
                _activeMusic = to;
            }

            if (_fade != null)
            {
                StopCoroutine(_fade);
            }

            _fade = StartCoroutine(Crossfade(from, to));
        }

        private AudioClip ClipFor(MusicId id)
        {
            switch (id)
            {
                case MusicId.Menu:
                    return _menuMusic;
                case MusicId.Battle:
                    return _battleMusic;
                case MusicId.Boss:
                    return _bossMusic != null ? _bossMusic : _battleMusic;
                case MusicId.Ending:
                    return _endingMusic != null ? _endingMusic : _menuMusic;
                default:
                    return null;
            }
        }

        private IEnumerator Crossfade(AudioSource from, AudioSource to)
        {
            float startFrom = from != null ? from.volume : 0f;
            for (float t = 0f; t < CrossfadeSeconds; t += Time.unscaledDeltaTime)
            {
                float k = t / CrossfadeSeconds;
                if (from != null && from != to)
                {
                    from.volume = Mathf.Lerp(startFrom, 0f, k);
                }

                if (to != null)
                {
                    to.volume = Mathf.Lerp(0f, _musicVolume, k);
                }

                yield return null;
            }

            if (from != null && from != to)
            {
                from.Stop();
                from.volume = 0f;
            }

            if (to != null)
            {
                to.volume = _musicVolume;
            }

            _fade = null;
        }

        /// <summary>Loops a chapter ambience under the music (null stops it).</summary>
        public void PlayAmbience(AudioClip clip)
        {
            if (clip == null)
            {
                StopAmbience();
                return;
            }

            if (_ambienceSource.clip == clip && _ambienceSource.isPlaying)
            {
                return;
            }

            _ambienceSource.clip = clip;
            _ambienceSource.Play();
        }

        public void StopAmbience()
        {
            if (_ambienceSource != null)
            {
                _ambienceSource.Stop();
            }
        }

        private void BuildFallbackClips()
        {
            _clips[SfxId.Click] = ProceduralAudio.Tone("sfx_click", 900f, 700f, 0.05f, ProceduralAudio.Wave.Triangle, 0.35f);
            _clips[SfxId.Select] = ProceduralAudio.Tone("sfx_select", 660f, 720f, 0.07f, ProceduralAudio.Wave.Sine, 0.35f);
            _clips[SfxId.Deselect] = ProceduralAudio.Tone("sfx_deselect", 520f, 440f, 0.06f, ProceduralAudio.Wave.Sine, 0.3f);
            _clips[SfxId.ValidWord] = ProceduralAudio.Arpeggio("sfx_valid", new[] { 523.25f, 659.25f, 783.99f }, 0.07f, ProceduralAudio.Wave.Sine, 0.4f);
            _clips[SfxId.InvalidWord] = ProceduralAudio.Tone("sfx_invalid", 220f, 140f, 0.25f, ProceduralAudio.Wave.Square, 0.2f);
            _clips[SfxId.Hit] = ProceduralAudio.Tone("sfx_hit", 180f, 60f, 0.18f, ProceduralAudio.Wave.Noise, 0.45f);
            _clips[SfxId.HeroHurt] = ProceduralAudio.Tone("sfx_hurt", 300f, 120f, 0.22f, ProceduralAudio.Wave.Square, 0.22f);
            _clips[SfxId.Heal] = ProceduralAudio.Arpeggio("sfx_heal", new[] { 392f, 523.25f, 659.25f, 783.99f }, 0.06f, ProceduralAudio.Wave.Sine, 0.35f);
            _clips[SfxId.Skill] = ProceduralAudio.Tone("sfx_skill", 300f, 1200f, 0.3f, ProceduralAudio.Wave.Triangle, 0.35f);
            _clips[SfxId.Victory] = ProceduralAudio.Arpeggio("sfx_victory", new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.14f, ProceduralAudio.Wave.Square, 0.25f);
            _clips[SfxId.Defeat] = ProceduralAudio.Arpeggio("sfx_defeat", new[] { 392f, 329.63f, 261.63f, 196f }, 0.18f, ProceduralAudio.Wave.Triangle, 0.35f);
            _clips[SfxId.Shield] = ProceduralAudio.Tone("sfx_shield", 800f, 500f, 0.15f, ProceduralAudio.Wave.Triangle, 0.3f);
            _clips[SfxId.Typewriter] = ProceduralAudio.Tone("sfx_type", 2400f, 2000f, 0.02f, ProceduralAudio.Wave.Noise, 0.15f);
            _clips[SfxId.Gem] = ProceduralAudio.Arpeggio("sfx_gem", new[] { 1318.5f, 1568f, 2093f }, 0.05f, ProceduralAudio.Wave.Sine, 0.35f);
            _clips[SfxId.Burst] = ProceduralAudio.Tone("sfx_burst", 120f, 900f, 0.5f, ProceduralAudio.Wave.Square, 0.3f);
            _clips[SfxId.SecretWord] = ProceduralAudio.Arpeggio("sfx_secret", new[] { 523.25f, 783.99f, 1046.5f, 1318.5f }, 0.08f, ProceduralAudio.Wave.Sine, 0.4f);
            _clips[SfxId.Potion] = ProceduralAudio.Tone("sfx_potion", 500f, 1100f, 0.25f, ProceduralAudio.Wave.Sine, 0.35f);
            _clips[SfxId.Achievement] = ProceduralAudio.Arpeggio("sfx_achievement", new[] { 783.99f, 1046.5f, 1318.5f, 1568f }, 0.1f, ProceduralAudio.Wave.Triangle, 0.35f);
        }
    }
}
