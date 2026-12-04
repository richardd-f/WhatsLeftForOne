using System;
using BunkerEscape.Core;
using UnityEngine;

namespace BunkerEscape.UI
{
    public sealed class SettingsOverlayController : MonoBehaviour
    {
        [SerializeField] private UnityEngine.UI.Slider masterSlider;
        [SerializeField] private UnityEngine.UI.Slider musicSlider;
        [SerializeField] private UnityEngine.UI.Slider sfxSlider;
        [SerializeField] private UnityEngine.UI.Slider voiceSlider;
        [SerializeField] private UnityEngine.UI.Slider sensitivitySlider;
        [SerializeField] private UnityEngine.UI.Toggle invertYToggle;
        [SerializeField] private UnityEngine.UI.Toggle subtitlesToggle;
        [SerializeField] private UnityEngine.UI.Toggle fullscreenToggle;
        [SerializeField] private UnityEngine.UI.Toggle vsyncToggle;
        [SerializeField] private TMPro.TextMeshProUGUI masterValueText;
        [SerializeField] private TMPro.TextMeshProUGUI musicValueText;
        [SerializeField] private TMPro.TextMeshProUGUI sfxValueText;
        [SerializeField] private TMPro.TextMeshProUGUI voiceValueText;
        [SerializeField] private TMPro.TextMeshProUGUI sensValueText;
        [SerializeField] private UnityEngine.UI.Button resetButton;
        [SerializeField] private UnityEngine.UI.Button backButton;

        private Action _onClosed;
        private bool _suppressCallbacks;

        public void Configure(
            UnityEngine.UI.Slider master, UnityEngine.UI.Slider music,
            UnityEngine.UI.Slider sfx, UnityEngine.UI.Slider voice,
            UnityEngine.UI.Slider sens,
            UnityEngine.UI.Toggle invertY, UnityEngine.UI.Toggle subs,
            UnityEngine.UI.Toggle fullscreen, UnityEngine.UI.Toggle vsync,
            TMPro.TextMeshProUGUI masterTxt, TMPro.TextMeshProUGUI musicTxt,
            TMPro.TextMeshProUGUI sfxTxt, TMPro.TextMeshProUGUI voiceTxt,
            TMPro.TextMeshProUGUI sensTxt,
            UnityEngine.UI.Button resetBtn, UnityEngine.UI.Button backBtn)
        {
            masterSlider = master;
            musicSlider = music;
            sfxSlider = sfx;
            voiceSlider = voice;
            sensitivitySlider = sens;
            invertYToggle = invertY;
            subtitlesToggle = subs;
            fullscreenToggle = fullscreen;
            vsyncToggle = vsync;
            masterValueText = masterTxt;
            musicValueText = musicTxt;
            sfxValueText = sfxTxt;
            voiceValueText = voiceTxt;
            sensValueText = sensTxt;
            resetButton = resetBtn;
            backButton = backBtn;
        }

        private void Awake()
        {
            if (masterSlider != null) masterSlider.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.MasterVolume = v; SyncAndRefresh(); });
            if (musicSlider != null) musicSlider.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.MusicVolume = v; SyncAndRefresh(); });
            if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.SfxVolume = v; SyncAndRefresh(); });
            if (voiceSlider != null) voiceSlider.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.VoiceVolume = v; SyncAndRefresh(); });
            if (sensitivitySlider != null) sensitivitySlider.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.MouseSensitivity = v; SyncAndRefresh(); });
            if (invertYToggle != null) invertYToggle.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.InvertY = v; });
            if (subtitlesToggle != null) subtitlesToggle.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.SubtitlesEnabled = v; });
            if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.Fullscreen = v; SettingsData.ApplyDisplay(); });
            if (vsyncToggle != null) vsyncToggle.onValueChanged.AddListener(v => { if (_suppressCallbacks) return; SettingsData.VSync = v; SettingsData.ApplyDisplay(); });
            if (resetButton != null) resetButton.onClick.AddListener(OnResetClicked);
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        public void Open(Action onClosed)
        {
            _onClosed = onClosed;
            SettingsData.Load();
            PullFromSettings();
            gameObject.SetActive(true);
        }

        public void Close()
        {
            SettingsData.Save();
            GameFlowManager.Instance?.Audio.RefreshVolumes();
            gameObject.SetActive(false);
            _onClosed?.Invoke();
        }

        private void OnResetClicked()
        {
            SettingsData.ResetDefaults();
            PullFromSettings();
            GameFlowManager.Instance?.Audio.RefreshVolumes();
        }

        private void PullFromSettings()
        {
            _suppressCallbacks = true;
            if (masterSlider != null) masterSlider.value = SettingsData.MasterVolume;
            if (musicSlider != null) musicSlider.value = SettingsData.MusicVolume;
            if (sfxSlider != null) sfxSlider.value = SettingsData.SfxVolume;
            if (voiceSlider != null) voiceSlider.value = SettingsData.VoiceVolume;
            if (sensitivitySlider != null) sensitivitySlider.value = SettingsData.MouseSensitivity;
            if (invertYToggle != null) invertYToggle.isOn = SettingsData.InvertY;
            if (subtitlesToggle != null) subtitlesToggle.isOn = SettingsData.SubtitlesEnabled;
            if (fullscreenToggle != null) fullscreenToggle.isOn = SettingsData.Fullscreen;
            if (vsyncToggle != null) vsyncToggle.isOn = SettingsData.VSync;
            _suppressCallbacks = false;
            UpdateValueLabels();
        }

        private void SyncAndRefresh()
        {
            GameFlowManager.Instance?.Audio.RefreshVolumes();
            UpdateValueLabels();
        }

        private void UpdateValueLabels()
        {
            if (masterValueText != null) masterValueText.text = $"{Mathf.RoundToInt(SettingsData.MasterVolume * 100f)}%";
            if (musicValueText != null) musicValueText.text = $"{Mathf.RoundToInt(SettingsData.MusicVolume * 100f)}%";
            if (sfxValueText != null) sfxValueText.text = $"{Mathf.RoundToInt(SettingsData.SfxVolume * 100f)}%";
            if (voiceValueText != null) voiceValueText.text = $"{Mathf.RoundToInt(SettingsData.VoiceVolume * 100f)}%";
            if (sensValueText != null) sensValueText.text = $"{SettingsData.MouseSensitivity:0.0}x";
        }
    }
}
