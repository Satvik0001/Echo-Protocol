using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Per-level MonoBehaviour that bootstraps all gameplay systems on scene start:
    /// wires the TimeLoopManager, PlayerInputHandler, HUD, and camera to the level's
    /// spawn point and configuration. Place one in every level scene.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class LevelInitializer : MonoBehaviour
    {
        [Header("Level Setup")]
        [Tooltip("The ScriptableObject configuration for this level.")]
        [SerializeField] private LevelConfiguration _levelConfig;

        [Tooltip("Transform marking the player spawn position/rotation. Auto-found by name 'PlayerSpawn' if null.")]
        [SerializeField] private Transform _spawnPoint;

        [Header("Optional Overrides")]
        [Tooltip("Custom loop duration for this level. 0 = use LevelConfiguration default (15s).")]
        [SerializeField] private float _loopDurationOverride = 0f;

        [Tooltip("Custom camera orthographic size. 0 = keep default (8).")]
        [SerializeField] private float _cameraSizeOverride = 0f;

        [Header("UI Hints")]
        [Tooltip("Level display name shown in HUD.")]
        [SerializeField] private string _levelDisplayName = "Level";

        [Tooltip("Objective text shown in HUD.")]
        [SerializeField] private string _objectiveText = "Reach the Exit Portal";

        // ── Resolved references ──────────────────────────────────────────────
        private TimeLoopManager _timeLoopManager;
        private PlayerController _playerController;
        private PlayerInputHandler _playerInputHandler;
        private LoopClock _loopClock;
        private HUDController _hudController;
        private TemporalEffectsController _temporalEffects;
        private PauseMenuController _pauseMenuController;

        /// <summary>Exposes the level config for LevelManager auto-detection.</summary>
        public LevelConfiguration LevelConfig => _levelConfig;

        private void Awake()
        {
            EnsureCoreManagers();
        }

        private System.Collections.IEnumerator Start()
        {
            ResolveReferences();
            ResolveSpawnPoint();
            ApplyLevelConfiguration();
            WireInputEvents();
            InitializeHUD();
            if (_hudController != null && _levelConfig != null && _levelConfig.TutorialMessages.Length > 0)
            {
                bool restoreInput = _playerInputHandler != null && _playerInputHandler.enabled;
                if (restoreInput) _playerInputHandler.enabled = false;
                yield return _hudController.ShowTutorial(_levelConfig.TutorialMessages);
                if (restoreInput) _playerInputHandler.enabled = true;
            }
            StartLevel();
        }

        private void OnDestroy()
        {
            UnwireInputEvents();
        }

        private void EnsureCoreManagers()
        {
            if (Application.isPlaying && GameManager.Instance == null)
            {
                var gmObj = new GameObject("GameManager (Auto)");
                gmObj.AddComponent<GameManager>();
            }

            if (Application.isPlaying && AudioManager.Instance == null)
            {
                var amObj = new GameObject("AudioManager (Auto)");
                amObj.AddComponent<AudioManager>();
            }
        }

        private void ResolveReferences()
        {
            EnsureCoreManagers();

            _timeLoopManager = FindAnyObjectByType<TimeLoopManager>();
            _playerController = FindAnyObjectByType<PlayerController>();
            _playerInputHandler = FindAnyObjectByType<PlayerInputHandler>();
            _loopClock = FindAnyObjectByType<LoopClock>();
            _hudController = FindAnyObjectByType<HUDController>();
            _temporalEffects = FindAnyObjectByType<TemporalEffectsController>();
            _pauseMenuController = FindAnyObjectByType<PauseMenuController>();
        }

        private void ResolveSpawnPoint()
        {
            if (_spawnPoint != null) return;

            GameObject spawnObj = GameObject.Find("PlayerSpawn");
            if (spawnObj != null)
            {
                _spawnPoint = spawnObj.transform;
            }
            else
            {
                Debug.LogWarning("[LevelInitializer] No 'PlayerSpawn' object found. Using origin.");
            }
        }

        private void ApplyLevelConfiguration()
        {
            // Apply loop duration
            float loopDuration = _loopDurationOverride > 0f
                ? _loopDurationOverride
                : (_levelConfig != null ? _levelConfig.LoopDuration : 15f);

            if (_loopClock != null)
            {
                _loopClock.SetLoopDuration(loopDuration);
            }

            // Apply camera size
            float cameraSize = _cameraSizeOverride > 0f
                ? _cameraSizeOverride
                : (_levelConfig != null ? _levelConfig.CameraOrthoSize : 0f);

            if (cameraSize > 0f)
            {
                Camera cam = Camera.main;
                if (cam != null && cam.orthographic)
                {
                    cam.orthographicSize = cameraSize;
                }
            }
        }

        private void WireInputEvents()
        {
            if (_playerInputHandler != null)
            {
                _playerInputHandler.OnResetTimePressed += HandleResetTime;
                _playerInputHandler.OnRestartLevelPressed += HandleRestartLevel;
                _playerInputHandler.OnPausePressed += HandlePauseToggle;
            }

            if (_timeLoopManager != null)
                _timeLoopManager.OnLoopReset += HandleLoopReset;

            if (_loopClock != null)
                _loopClock.OnTimeWarning += HandleTimeWarning;
        }

        private void UnwireInputEvents()
        {
            if (_playerInputHandler != null)
            {
                _playerInputHandler.OnResetTimePressed -= HandleResetTime;
                _playerInputHandler.OnRestartLevelPressed -= HandleRestartLevel;
                _playerInputHandler.OnPausePressed -= HandlePauseToggle;
            }

            if (_timeLoopManager != null)
                _timeLoopManager.OnLoopReset -= HandleLoopReset;

            if (_loopClock != null)
                _loopClock.OnTimeWarning -= HandleTimeWarning;
        }

        private void InitializeHUD()
        {
            if (_hudController != null)
            {
                string levelName = _levelConfig != null && !string.IsNullOrEmpty(_levelConfig.LevelName)
                    ? _levelConfig.LevelName
                    : _levelDisplayName;
                string objective = _levelConfig != null && !string.IsNullOrEmpty(_levelConfig.ObjectiveText)
                    ? _levelConfig.ObjectiveText
                    : _objectiveText;
                _hudController.SetLevelInfo(levelName, objective);
            }
        }

        private void StartLevel()
        {
            if (_timeLoopManager == null)
            {
                Debug.LogError("[LevelInitializer] TimeLoopManager not found in scene!");
                return;
            }

            Vector3 spawnPos = _spawnPoint != null ? _spawnPoint.position : Vector3.zero;
            Quaternion spawnRot = _spawnPoint != null ? _spawnPoint.rotation : Quaternion.identity;

            if (GameManager.Instance != null)
                GameManager.Instance.SetState(GameState.Gameplay);
            else
                Time.timeScale = 1f;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayGameplayAudio();

            _timeLoopManager.InitializeLevel(spawnPos, spawnRot);
        }

        // ── Event Handlers ───────────────────────────────────────────────────

        private void HandleLoopReset(int _)
        {
            if (_temporalEffects != null)
                _temporalEffects.PlayResetEffect();

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayResetWhoosh();
        }

        private void HandleTimeWarning(float _)
        {
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWarningBeep();
        }

        private void HandleResetTime()
        {
            if (_timeLoopManager != null)
                _timeLoopManager.ManualReset();
        }

        private void HandleRestartLevel()
        {
            if (_timeLoopManager != null)
            {
                _timeLoopManager.RestartLevel();

                // Also reset all ExitPortals
                var portals = FindObjectsByType<ExitPortal>(FindObjectsSortMode.None);
                foreach (var portal in portals)
                    portal.FullReset();
            }
        }

        private void HandlePauseToggle()
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.CurrentState == GameState.Gameplay)
            {
                GameManager.Instance.PauseGame();
            }
            else if (GameManager.Instance.CurrentState == GameState.Paused)
            {
                if (_pauseMenuController == null)
                    _pauseMenuController = FindAnyObjectByType<PauseMenuController>();

                if (_pauseMenuController != null && _pauseMenuController.TryCloseSettingsPanel())
                    return;

                GameManager.Instance.ResumeGame();
            }
        }
    }
}
