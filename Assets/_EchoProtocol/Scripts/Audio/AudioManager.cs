using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace EchoProtocol
{
    /// <summary>
    /// Persistent singleton audio manager handling Music, SFX, and Ambient playback
    /// with optional AudioMixer routing and duplicate-sound suppression.
    /// </summary>
    // Direct chamber loads must register the wired manager before LevelInitializer's fallback.
    [DefaultExecutionOrder(-75)]
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _ambientSource;

        [Header("Audio Mixer (Optional)")]
        [SerializeField] private AudioMixer _audioMixer;
        [SerializeField] private string _masterVolumeParam = "MasterVolume";
        [SerializeField] private string _musicVolumeParam = "MusicVolume";
        [SerializeField] private string _sfxVolumeParam = "SFXVolume";

        [Header("Duplicate Suppression")]
        [Tooltip("Minimum seconds before the exact same SFX clip can play again.")]
        [SerializeField] private float _sfxCooldown = 0.05f;

        [Header("Clip Library (Optional)")]
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _gameplayMusic;
        [SerializeField] private AudioClip _ambientHum;
        [SerializeField] private AudioClip _plateActivateSFX;
        [SerializeField] private AudioClip _switchClickSFX;
        [SerializeField] private AudioClip _doorOpenSFX;
        [SerializeField] private AudioClip _resetWhooshSFX;
        [SerializeField] private AudioClip _warningBeepSFX;
        [SerializeField] private AudioClip _levelCompleteSFX;
        [SerializeField] private AudioClip _laserResetSFX;

        private readonly Dictionary<AudioClip, float> _lastPlayedTimes = new Dictionary<AudioClip, float>();

        private float _masterVolume = 1f;
        private float _musicVolume = 0.8f;
        private float _sfxVolume = 1f;
        private Coroutine _musicTransition;
        private AudioClip _requestedMusic;
        private float _musicFade = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            EnsureAudioSources();
            ApplySavedSettings();
        }

        private void EnsureAudioSources()
        {
            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.loop = true;
                _musicSource.playOnAwake = false;
            }

            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.loop = false;
                _sfxSource.playOnAwake = false;
            }

            if (_ambientSource == null)
            {
                _ambientSource = gameObject.AddComponent<AudioSource>();
                _ambientSource.loop = true;
                _ambientSource.playOnAwake = false;
            }
        }

        private void ApplySavedSettings()
        {
            SettingsManager.EnsureLoaded();
            SetMasterVolume(SettingsManager.MasterVolume);
            SetMusicVolume(SettingsManager.MusicVolume);
            SetSFXVolume(SettingsManager.SFXVolume);
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip == null || _sfxSource == null) return;

            // Duplicate suppression via cooldown dictionary
            float now = Time.unscaledTime;
            if (_lastPlayedTimes.TryGetValue(clip, out float lastTime) && (now - lastTime) < _sfxCooldown)
            {
                return;
            }

            _lastPlayedTimes[clip] = now;
            _sfxSource.PlayOneShot(clip);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || _musicSource == null) return;

            if (_requestedMusic == clip && (_musicTransition != null || _musicSource.isPlaying))
                return;

            if (_musicTransition != null) StopCoroutine(_musicTransition);
            _requestedMusic = clip;
            _musicTransition = StartCoroutine(ChangeMusic(clip));
        }

        private IEnumerator ChangeMusic(AudioClip clip)
        {
            if (_musicSource.clip != clip)
            {
                while (_musicSource.isPlaying && _musicFade > 0f)
                {
                    _musicFade = Mathf.MoveTowards(_musicFade, 0f, Time.unscaledDeltaTime / 0.25f);
                    ApplyMusicGain();
                    yield return null;
                }
                _musicSource.Stop();
                _musicSource.clip = clip;
                _musicFade = 0f;
            }
            ApplyMusicGain();
            _musicSource.loop = true;
            if (!_musicSource.isPlaying) _musicSource.Play();
            while (_musicFade < 1f)
            {
                _musicFade = Mathf.MoveTowards(_musicFade, 1f, Time.unscaledDeltaTime / 0.45f);
                ApplyMusicGain();
                yield return null;
            }
            _musicTransition = null;
        }

        public void StopMusic()
        {
            if (_musicSource == null) return;
            if (_musicTransition != null) StopCoroutine(_musicTransition);
            _musicTransition = null;
            _requestedMusic = null;
            _musicFade = 0f;
            _musicSource.Stop();
        }

        public void PlayAmbient(AudioClip clip)
        {
            if (clip == null || _ambientSource == null) return;

            if (_ambientSource.isPlaying && _ambientSource.clip == clip) return;

            _ambientSource.clip = clip;
            _ambientSource.loop = true;
            _ambientSource.Play();
        }

        public void SetMasterVolume(float volume)
        {
            _masterVolume = Mathf.Clamp01(volume);
            if (_audioMixer != null && !string.IsNullOrEmpty(_masterVolumeParam))
            {
                _audioMixer.SetFloat(_masterVolumeParam, LinearToDecibel(_masterVolume));
            }
            else
            {
                AudioListener.volume = _masterVolume;
            }
        }

        public void SetMusicVolume(float volume)
        {
            _musicVolume = Mathf.Clamp01(volume);
            if (_audioMixer != null && !string.IsNullOrEmpty(_musicVolumeParam))
            {
                _audioMixer.SetFloat(_musicVolumeParam, LinearToDecibel(_musicVolume));
            }
            ApplyMusicGain();
        }

        private void ApplyMusicGain()
        {
            bool mixerControlsMusic = _audioMixer != null && !string.IsNullOrEmpty(_musicVolumeParam);
            if (_musicSource != null)
                _musicSource.volume = _musicFade * (mixerControlsMusic ? 1f : _musicVolume);
        }

        public void SetSFXVolume(float volume)
        {
            _sfxVolume = Mathf.Clamp01(volume);
            if (_audioMixer != null && !string.IsNullOrEmpty(_sfxVolumeParam))
            {
                _audioMixer.SetFloat(_sfxVolumeParam, LinearToDecibel(_sfxVolume));
            }
            else
            {
                if (_sfxSource != null) _sfxSource.volume = _sfxVolume;
                if (_ambientSource != null) _ambientSource.volume = _sfxVolume * 0.6f;
            }
        }

        private static float LinearToDecibel(float linear)
        {
            return Mathf.Log10(Mathf.Clamp(linear, 0.0001f, 1f)) * 20f;
        }

        public void PlayMenuAudio()
        {
            if (_menuMusic != null) PlayMusic(_menuMusic);
            PlayRoomTone();
        }

        public void PlayGameplayAudio()
        {
            if (_gameplayMusic != null) PlayMusic(_gameplayMusic);
            PlayRoomTone();
        }

        private void PlayRoomTone()
        {
            // Older scenes assign the title music to both the music and ambience buses.
            if (_ambientHum != null && _ambientHum != _menuMusic && _ambientHum != _gameplayMusic)
                PlayAmbient(_ambientHum);
        }

        public void PlayPlateActivate() => PlaySFX(_plateActivateSFX);
        public void PlaySwitchClick() => PlaySFX(_switchClickSFX);
        public void PlayDoorOpen() => PlaySFX(_doorOpenSFX);
        public void PlayResetWhoosh() => PlaySFX(_resetWhooshSFX);
        public void PlayWarningBeep() => PlaySFX(_warningBeepSFX);
        public void PlayLevelComplete() => PlaySFX(_levelCompleteSFX);
        public void PlayLaserReset() => PlaySFX(_laserResetSFX);
    }
}
