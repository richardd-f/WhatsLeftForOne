using System.Collections.Generic;
using UnityEngine;

namespace BunkerEscape.Core
{
    public sealed class AudioManager : MonoBehaviour
    {
        private AudioSource _ambiencePrimary;
        private AudioSource _ambienceSecondary;
        private AudioSource _sfxSource;
        private AudioSource _loopSfxSource;
        private AudioSource _voiceSource;

        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private float _primaryBaseGain = 0.65f;
        private float _secondaryBaseGain = 0.45f;
        private float _loopSfxGain = 0.5f;
        private bool _isDucked;

        private void Awake()
        {
            _ambiencePrimary = CreateSource("AmbiencePrimary", loop: true);
            _ambienceSecondary = CreateSource("AmbienceSecondary", loop: true);
            _sfxSource = CreateSource("SfxOneShot", loop: false);
            _loopSfxSource = CreateSource("SfxLoop", loop: true);
            _voiceSource = CreateSource("VoiceOneShot", loop: false);
            RefreshVolumes();
        }

        private AudioSource CreateSource(string childName, bool loop)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            var src = go.AddComponent<AudioSource>();
            src.loop = loop;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            return src;
        }

        public void RegisterClip(string key, AudioClip clip)
        {
            if (clip != null && !string.IsNullOrEmpty(key))
            {
                _clips[key] = clip;
            }
        }

        public AudioClip GetClip(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            if (_clips.TryGetValue(key, out AudioClip cached) && cached != null) return cached;
            AudioClip loaded = Resources.Load<AudioClip>("Audio/" + key);
            if (loaded != null) _clips[key] = loaded;
            return loaded;
        }

        public void SetDucked(bool ducked)
        {
            _isDucked = ducked;
            RefreshVolumes();
        }

        public void RefreshVolumes()
        {
            float duckFactor = _isDucked ? 0.501f : 1.0f; // -6 dB when paused
            float master = SettingsData.MasterVolume;
            float music = SettingsData.MusicVolume * master * duckFactor;
            float sfx = SettingsData.SfxVolume * master * duckFactor;
            float voice = SettingsData.VoiceVolume * master * duckFactor;

            if (_ambiencePrimary != null) _ambiencePrimary.volume = _primaryBaseGain * music;
            if (_ambienceSecondary != null) _ambienceSecondary.volume = _secondaryBaseGain * music;
            if (_sfxSource != null) _sfxSource.volume = sfx;
            if (_loopSfxSource != null) _loopSfxSource.volume = sfx * _loopSfxGain;
            if (_voiceSource != null) _voiceSource.volume = voice;
        }

        public void PlayAmbience(string primaryKey, float primaryGain, string secondaryKey = null, float secondaryGain = 0.4f)
        {
            _primaryBaseGain = primaryGain;
            _secondaryBaseGain = secondaryGain;

            AudioClip clipA = GetClip(primaryKey);
            if (clipA != null && (_ambiencePrimary.clip != clipA || !_ambiencePrimary.isPlaying))
            {
                _ambiencePrimary.clip = clipA;
                _ambiencePrimary.Play();
            }
            else if (clipA == null)
            {
                _ambiencePrimary.Stop();
            }

            AudioClip clipB = GetClip(secondaryKey);
            if (clipB != null && (_ambienceSecondary.clip != clipB || !_ambienceSecondary.isPlaying))
            {
                _ambienceSecondary.clip = clipB;
                _ambienceSecondary.Play();
            }
            else if (clipB == null)
            {
                _ambienceSecondary.Stop();
            }

            RefreshVolumes();
        }

        public void StopAmbience()
        {
            if (_ambiencePrimary != null) _ambiencePrimary.Stop();
            if (_ambienceSecondary != null) _ambienceSecondary.Stop();
        }

        public void PlaySfx(string key, float scale = 1.0f)
        {
            AudioClip clip = GetClip(key);
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(scale));
            }
        }

        public void StartLoopSfx(string key, float scale = 0.5f)
        {
            if (_loopSfxSource == null) return;
            AudioClip clip = GetClip(key);
            if (clip == null) return;
            _loopSfxGain = Mathf.Clamp01(scale);
            RefreshVolumes();
            _loopSfxSource.clip = clip;
            _loopSfxSource.time = 0f;
            if (!_loopSfxSource.isPlaying) _loopSfxSource.Play();
        }

        public void StopLoopSfx()
        {
            if (_loopSfxSource != null && _loopSfxSource.isPlaying)
            {
                _loopSfxSource.Stop();
            }
        }

        public void PlaySfxClip(AudioClip clip, float scale = 1.0f)
        {
            if (clip != null && _sfxSource != null)
            {
                _sfxSource.PlayOneShot(clip, Mathf.Clamp01(scale));
            }
        }

        public void PlayVoice(string key, float scale = 1.0f)
        {
            AudioClip clip = GetClip(key);
            if (clip != null && _voiceSource != null)
            {
                _voiceSource.PlayOneShot(clip, Mathf.Clamp01(scale));
            }
        }
    }
}
