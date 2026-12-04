using UnityEngine;

namespace BunkerEscape.Core
{
    public static class SettingsData
    {
        private const string KeyMasterVol = "BE_MasterVol";
        private const string KeyMusicVol = "BE_MusicVol";
        private const string KeySfxVol = "BE_SfxVol";
        private const string KeyVoiceVol = "BE_VoiceVol";
        private const string KeySensitivity = "BE_MouseSens";
        private const string KeyInvertY = "BE_InvertY";
        private const string KeySubtitles = "BE_Subtitles";
        private const string KeyFullscreen = "BE_Fullscreen";
        private const string KeyVSync = "BE_VSync";

        public static float MasterVolume { get; set; } = 0.85f;
        public static float MusicVolume { get; set; } = 0.80f;
        public static float SfxVolume { get; set; } = 0.90f;
        public static float VoiceVolume { get; set; } = 0.95f;
        public static float MouseSensitivity { get; set; } = 1.0f;
        public static bool InvertY { get; set; }
        public static bool SubtitlesEnabled { get; set; } = true;
        public static bool Fullscreen { get; set; } = true;
        public static bool VSync { get; set; } = true;

        public static void Load()
        {
            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVol, 0.85f));
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusicVol, 0.80f));
            SfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySfxVol, 0.90f));
            VoiceVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyVoiceVol, 0.95f));
            MouseSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(KeySensitivity, 1.0f), 0.2f, 3.0f);
            InvertY = PlayerPrefs.GetInt(KeyInvertY, 0) == 1;
            SubtitlesEnabled = PlayerPrefs.GetInt(KeySubtitles, 1) == 1;
            Fullscreen = PlayerPrefs.GetInt(KeyFullscreen, 1) == 1;
            VSync = PlayerPrefs.GetInt(KeyVSync, 1) == 1;
            ApplyDisplay();
        }

        public static void Save()
        {
            PlayerPrefs.SetFloat(KeyMasterVol, MasterVolume);
            PlayerPrefs.SetFloat(KeyMusicVol, MusicVolume);
            PlayerPrefs.SetFloat(KeySfxVol, SfxVolume);
            PlayerPrefs.SetFloat(KeyVoiceVol, VoiceVolume);
            PlayerPrefs.SetFloat(KeySensitivity, MouseSensitivity);
            PlayerPrefs.SetInt(KeyInvertY, InvertY ? 1 : 0);
            PlayerPrefs.SetInt(KeySubtitles, SubtitlesEnabled ? 1 : 0);
            PlayerPrefs.SetInt(KeyFullscreen, Fullscreen ? 1 : 0);
            PlayerPrefs.SetInt(KeyVSync, VSync ? 1 : 0);
            PlayerPrefs.Save();
            ApplyDisplay();
        }

        public static void ResetDefaults()
        {
            MasterVolume = 0.85f;
            MusicVolume = 0.80f;
            SfxVolume = 0.90f;
            VoiceVolume = 0.95f;
            MouseSensitivity = 1.0f;
            InvertY = false;
            SubtitlesEnabled = true;
            Fullscreen = true;
            VSync = true;
            Save();
        }

        public static void ApplyDisplay()
        {
            QualitySettings.vSyncCount = VSync ? 1 : 0;
            Screen.fullScreenMode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }
    }
}
