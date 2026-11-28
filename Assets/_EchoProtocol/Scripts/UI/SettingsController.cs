using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Controls the Settings panel: Master/Music/SFX volume sliders, graphics quality,
    /// fullscreen toggle, reduced VFX toggle, and persistence via SettingsManager.
    /// </summary>
    public class SettingsController : MonoBehaviour
    {
        [Header("Audio Controls")]
        [SerializeField] private Slider _masterVolumeSlider;
        [SerializeField] private Slider _musicVolumeSlider;
        [SerializeField] private Slider _sfxVolumeSlider;
        [SerializeField] private AudioMixer _audioMixer;

        [Header("Graphics & Accessibility")]
        [SerializeField] private TMP_Dropdown _qualityDropdown;
        [SerializeField] private Toggle _fullscreenToggle;
        [SerializeField] private Toggle _reducedVFXToggle;

        [Header("Navigation")]
        [SerializeField] private Button _applyButton;
        [SerializeField] private Button _backButton;
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private GameObject _previousPanel;

        private float _savedMasterVolume;
        private float _savedMusicVolume;
        private float _savedSFXVolume;

        private void Awake()
        {
            PopulateQualityDropdown();
            BindEvents();
        }

        private void OnEnable()
        {
            LoadIntoUI();
            _masterVolumeSlider?.Select();
        }

        private void OnDestroy()
        {
            UnbindEvents();
        }

        private void PopulateQualityDropdown()
        {
            if (_qualityDropdown == null) return;

            _qualityDropdown.ClearOptions();
            List<string> options = new List<string>(QualitySettings.names);
            _qualityDropdown.AddOptions(options);
        }

        private void BindEvents()
        {
            if (_masterVolumeSlider != null) _masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
            if (_musicVolumeSlider != null) _musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            if (_sfxVolumeSlider != null) _sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);

            if (_applyButton != null) _applyButton.onClick.AddListener(OnApplyClicked);
            if (_backButton != null) _backButton.onClick.AddListener(OnBackClicked);
        }

        private void UnbindEvents()
        {
            if (_masterVolumeSlider != null) _masterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            if (_musicVolumeSlider != null) _musicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            if (_sfxVolumeSlider != null) _sfxVolumeSlider.onValueChanged.RemoveListener(OnSFXVolumeChanged);

            if (_applyButton != null) _applyButton.onClick.RemoveListener(OnApplyClicked);
            if (_backButton != null) _backButton.onClick.RemoveListener(OnBackClicked);
        }

        public void LoadIntoUI()
        {
            SettingsManager.LoadSettings();

            _savedMasterVolume = SettingsManager.MasterVolume;
            _savedMusicVolume = SettingsManager.MusicVolume;
            _savedSFXVolume = SettingsManager.SFXVolume;

            if (_masterVolumeSlider != null) _masterVolumeSlider.SetValueWithoutNotify(_savedMasterVolume);
            if (_musicVolumeSlider != null) _musicVolumeSlider.SetValueWithoutNotify(_savedMusicVolume);
            if (_sfxVolumeSlider != null) _sfxVolumeSlider.SetValueWithoutNotify(_savedSFXVolume);

            if (_qualityDropdown != null && QualitySettings.names.Length > 0)
            {
                int clampedQuality = Mathf.Clamp(SettingsManager.QualityLevel, 0, QualitySettings.names.Length - 1);
                _qualityDropdown.SetValueWithoutNotify(clampedQuality);
            }

            if (_fullscreenToggle != null) _fullscreenToggle.SetIsOnWithoutNotify(SettingsManager.Fullscreen);
            if (_reducedVFXToggle != null) _reducedVFXToggle.SetIsOnWithoutNotify(SettingsManager.ReducedVFX);
        }

        private void OnMasterVolumeChanged(float value)
        {
            ApplyVolume("MasterVolume", value);
            if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(value);
        }

        private void OnMusicVolumeChanged(float value)
        {
            ApplyVolume("MusicVolume", value);
            if (AudioManager.Instance != null) AudioManager.Instance.SetMusicVolume(value);
        }

        private void OnSFXVolumeChanged(float value)
        {
            ApplyVolume("SFXVolume", value);
            if (AudioManager.Instance != null) AudioManager.Instance.SetSFXVolume(value);
        }

        /// <summary>Reverts any unapplied audio slider previews back to the persisted settings.</summary>
        public void RevertUnsavedChanges()
        {
            ApplyVolume("MasterVolume", _savedMasterVolume);
            ApplyVolume("MusicVolume", _savedMusicVolume);
            ApplyVolume("SFXVolume", _savedSFXVolume);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(_savedMasterVolume);
                AudioManager.Instance.SetMusicVolume(_savedMusicVolume);
                AudioManager.Instance.SetSFXVolume(_savedSFXVolume);
            }
        }

        private void ApplyVolume(string paramName, float linearValue)
        {
            if (_audioMixer == null) return;
            float dB = Mathf.Log10(Mathf.Clamp(linearValue, 0.0001f, 1f)) * 20f;
            _audioMixer.SetFloat(paramName, dB);
        }

        public void OnApplyClicked()
        {
            if (_masterVolumeSlider != null)
            {
                _savedMasterVolume = _masterVolumeSlider.value;
                SettingsManager.MasterVolume = _savedMasterVolume;
            }
            if (_musicVolumeSlider != null)
            {
                _savedMusicVolume = _musicVolumeSlider.value;
                SettingsManager.MusicVolume = _savedMusicVolume;
            }
            if (_sfxVolumeSlider != null)
            {
                _savedSFXVolume = _sfxVolumeSlider.value;
                SettingsManager.SFXVolume = _savedSFXVolume;
            }

            if (_qualityDropdown != null)
            {
                SettingsManager.QualityLevel = _qualityDropdown.value;
                QualitySettings.SetQualityLevel(_qualityDropdown.value, true);
            }

            if (_fullscreenToggle != null)
            {
                SettingsManager.Fullscreen = _fullscreenToggle.isOn;
                Screen.fullScreen = _fullscreenToggle.isOn;
            }

            if (_reducedVFXToggle != null)
            {
                SettingsManager.ReducedVFX = _reducedVFXToggle.isOn;
            }

            SettingsManager.SaveSettings();
        }

        public void OnBackClicked()
        {
            RevertUnsavedChanges();

            if (_settingsPanel != null) _settingsPanel.SetActive(false);
            else gameObject.SetActive(false);

            if (_previousPanel != null)
            {
                _previousPanel.SetActive(true);
                _previousPanel.transform.Find("SettingsButton")?.GetComponent<Button>()?.Select();
            }
        }
    }
}
