using System;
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
        Shield = 11
    }

    public enum MusicId
    {
        None = 0,
        Menu = 1,
        Battle = 2,
        Boss = 3
    }

    [Serializable]
    public sealed class SfxClip
    {
        public SfxId Id;
        public AudioClip Clip;
    }

    /// <summary>
    /// Music and sound effects with volumes from the save file. Clips assigned
    /// in the Inspector win; any effect without a clip falls back to a
    /// synthesized one, so the game is never silent.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioManager : ManagerBase<AudioManager>
    {
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private List<SfxClip> _sfxClips = new List<SfxClip>();
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _battleMusic;
        [SerializeField] private AudioClip _bossMusic;

        private readonly Dictionary<SfxId, AudioClip> _clips = new Dictionary<SfxId, AudioClip>();
        private MusicId _currentMusic;

        protected override void OnInitialize()
        {
            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
            }

            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
            }

            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;

            BuildFallbackClips();
            foreach (SfxClip entry in _sfxClips)
            {
                if (entry != null && entry.Clip != null)
                {
                    _clips[entry.Id] = entry.Clip;
                }
            }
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
            float music = 0.7f;
            float sfx = 0.8f;
            if (SaveManager.Exists)
            {
                music = SaveManager.Instance.Data.Settings.MusicVolume;
                sfx = SaveManager.Instance.Data.Settings.SfxVolume;
            }

            _musicSource.volume = music;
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

        public void PlayMusic(MusicId id)
        {
            if (_currentMusic == id && _musicSource.isPlaying)
            {
                return;
            }

            _currentMusic = id;
            AudioClip clip = null;
            switch (id)
            {
                case MusicId.Menu:
                    clip = _menuMusic;
                    break;
                case MusicId.Battle:
                    clip = _battleMusic;
                    break;
                case MusicId.Boss:
                    clip = _bossMusic != null ? _bossMusic : _battleMusic;
                    break;
            }

            if (clip == null)
            {
                _musicSource.Stop();
                return;
            }

            _musicSource.clip = clip;
            _musicSource.Play();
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
        }
    }
}
