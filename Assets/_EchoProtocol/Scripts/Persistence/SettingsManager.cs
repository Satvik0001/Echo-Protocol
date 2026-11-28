using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Static persistence manager for audio, graphics, and accessibility settings.
    /// Uses PlayerPrefs with sensible defaults on first load.
    /// </summary>
    public static class SettingsManager
    {
        private const string KeyMasterVolume = "EchoProtocol_MasterVolume";
        private const string KeyMusicVolume = "EchoProtocol_MusicVolume";
        private const string KeySFXVolume = "EchoProtocol_SFXVolume";
        private const string KeyQualityLevel = "EchoProtocol_QualityLevel";
        private const string KeyFullscreen = "EchoProtocol_Fullscreen";
        private const string KeyReducedVFX = "EchoProtocol_ReducedVFX";

        public const float DefaultMasterVolume = 1.0f;
        public const float DefaultMusicVolume = 0.8f;
        public const float DefaultSFXVolume = 1.0f;
        public const bool DefaultFullscreen = true;
        public const bool DefaultReducedVFX = false;

        private static bool _isLoaded;

        public static float MasterVolume { get; set; } = DefaultMasterVolume;
        public static float MusicVolume { get; set; } = DefaultMusicVolume;
        public static float SFXVolume { get; set; } = DefaultSFXVolume;
        public static int QualityLevel { get; set; } = 2;
        public static bool Fullscreen { get; set; } = DefaultFullscreen;
        public static bool ReducedVFX { get; set; } = DefaultReducedVFX;

        public static void EnsureLoaded()
        {
            if (!_isLoaded)
            {
                LoadSettings();
            }
        }

        public static void LoadSettings()
        {
            int defaultQuality = QualitySettings.names.Length > 0
                ? Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, QualitySettings.names.Length - 1)
                : 0;

            MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMasterVolume, DefaultMasterVolume));
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyMusicVolume, DefaultMusicVolume));
            SFXVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySFXVolume, DefaultSFXVolume));
            QualityLevel = PlayerPrefs.GetInt(KeyQualityLevel, defaultQuality);
            Fullscreen = PlayerPrefs.GetInt(KeyFullscreen, DefaultFullscreen ? 1 : 0) == 1;
            ReducedVFX = PlayerPrefs.GetInt(KeyReducedVFX, DefaultReducedVFX ? 1 : 0) == 1;

            _isLoaded = true;
        }

        /// <summary>
        /// Applies persisted display/quality settings cleanly during runtime playback.
        /// </summary>
        public static void ApplyDisplaySettings()
        {
            EnsureLoaded();
            if (!Application.isPlaying) return;

            if (QualitySettings.names.Length > 0)
            {
                int clamped = Mathf.Clamp(QualityLevel, 0, QualitySettings.names.Length - 1);
                if (QualitySettings.GetQualityLevel() != clamped)
                    QualitySettings.SetQualityLevel(clamped, true);
            }

            if (Screen.fullScreen != Fullscreen)
                Screen.fullScreen = Fullscreen;
        }

        public static void SaveSettings()
        {
            PlayerPrefs.SetFloat(KeyMasterVolume, Mathf.Clamp01(MasterVolume));
            PlayerPrefs.SetFloat(KeyMusicVolume, Mathf.Clamp01(MusicVolume));
            PlayerPrefs.SetFloat(KeySFXVolume, Mathf.Clamp01(SFXVolume));
            PlayerPrefs.SetInt(KeyQualityLevel, QualityLevel);
            PlayerPrefs.SetInt(KeyFullscreen, Fullscreen ? 1 : 0);
            PlayerPrefs.SetInt(KeyReducedVFX, ReducedVFX ? 1 : 0);
            PlayerPrefs.Save();

            _isLoaded = true;
        }

        public static void ResetDefaults()
        {
            MasterVolume = DefaultMasterVolume;
            MusicVolume = DefaultMusicVolume;
            SFXVolume = DefaultSFXVolume;
            QualityLevel = QualitySettings.names.Length > 0 ? QualitySettings.names.Length - 1 : 0;
            Fullscreen = DefaultFullscreen;
            ReducedVFX = DefaultReducedVFX;

            SaveSettings();
        }
    }
}
