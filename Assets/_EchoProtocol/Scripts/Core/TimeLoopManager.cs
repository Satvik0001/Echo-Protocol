using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Orchestrates the time-loop lifecycle: starting loops, handling timer expiry or manual resets,
    /// spawning Echoes, resetting world state via <see cref="ResettableRegistry"/>, and restarting/completing levels.
    /// </summary>
    public class TimeLoopManager : MonoBehaviour
    {
        [Header("Core System References")]
        [Tooltip("Authoritative LoopClock controlling loop duration and timer expiry.")]
        [SerializeField] private LoopClock _loopClock;

        [Tooltip("Recorder capturing the player's timeline during each loop.")]
        [SerializeField] private ActionRecorder _actionRecorder;

        [Tooltip("Manager responsible for spawning and resetting Echoes.")]
        [SerializeField] private EchoManager _echoManager;

        [Tooltip("PlayerController in the active level.")]
        [SerializeField] private PlayerController _playerController;

        private int _currentLoop = 0;
        private bool _isResetting = false;
        private Vector3 _playerSpawnPosition;
        private Quaternion _playerSpawnRotation = Quaternion.identity;
        private float _totalLevelTime;

        /// <summary>Fired after a loop reset finishes. Parameter is the new loop number.</summary>
        public event Action<int> OnLoopReset;

        /// <summary>Fired after the entire level is restarted from loop 1 with all Echoes cleared.</summary>
        public event Action OnLevelRestarted;

        /// <summary>Fired when level completion stops the loop clock and recording.</summary>
        public event Action OnLevelCompleted;

        /// <summary>1-based index of the current loop.</summary>
        public int CurrentLoop => _currentLoop;

        /// <summary>Alias for CurrentLoop used by HUD and summary UI components.</summary>
        public int CurrentLoopNumber => _currentLoop;

        /// <summary>Cumulative active gameplay time spent across loops in the current level attempt.</summary>
        public float TotalLevelTime => _totalLevelTime;

        /// <summary>True while a reset or restart sequence is executing.</summary>
        public bool IsResetting => _isResetting;

        private void Awake()
        {
            ResolveReferences();

            if (_playerController != null)
            {
                _playerSpawnPosition = _playerController.Position;
                _playerSpawnRotation = _playerController.Rotation;
            }
        }

        private void OnEnable()
        {
            ResolveReferences();
            SubscribeToClock();
        }

        private void OnDisable()
        {
            UnsubscribeFromClock();
        }

        private void Update()
        {
            if (_loopClock != null && _loopClock.IsRunning)
            {
                _totalLevelTime += Time.deltaTime;
            }
        }

        /// <summary>
        /// Initializes level spawn transform, captures baseline state for all resettables,
        /// and starts the first loop.
        /// </summary>
        /// <param name="spawnPos">World-space player spawn position.</param>
        /// <param name="spawnRot">World-space player spawn rotation.</param>
        public void InitializeLevel(Vector3 spawnPos, Quaternion spawnRot)
        {
            ResolveReferences();
            if (isActiveAndEnabled)
                SubscribeToClock();

            _playerSpawnPosition = spawnPos;
            _playerSpawnRotation = spawnRot;
            _currentLoop = 0;
            _totalLevelTime = 0f;
            _isResetting = false;

            if (_echoManager != null)
                _echoManager.ClearAllEchoes();

            if (_playerController != null)
                _playerController.TeleportTo(_playerSpawnPosition, _playerSpawnRotation);

            ResettableRegistry.CaptureAll();
            StartLoop();
        }

        /// <summary>
        /// Advances the loop counter, restarts the clock and Echoes, and starts recording if a slot is available.
        /// </summary>
        public void StartLoop()
        {
            ResolveReferences();

            _currentLoop++;

            if (_loopClock != null)
            {
                _loopClock.ResetClock();
                _loopClock.StartClock();
            }

            if (_echoManager != null)
                _echoManager.SpawnRecordedEchoes();

            // A full set of echoes can expire before the player saves this route.
            if (_actionRecorder != null)
                _actionRecorder.StartRecording();

            if (_playerController != null)
                _playerController.SetInputEnabled(true);
        }

        /// <summary>
        /// Triggers a manual time-loop reset if not already resetting and the game is in Gameplay state.
        /// </summary>
        public void ManualReset()
        {
            bool isGameplay = GameManager.Instance == null || GameManager.Instance.CurrentState == GameState.Gameplay;
            if (_isResetting || !isGameplay)
                return;

            PerformReset(true);
        }

        /// <summary>
        /// Stores the completed recording if available, resets the world and player, then starts another loop.
        /// </summary>
        /// <param name="wasManual">True if triggered manually before timer expiration.</param>
        public void PerformReset(bool wasManual)
        {
            if (_isResetting)
                return;

            _isResetting = true;

            try
            {
                ResolveReferences();

                if (_playerController != null)
                    _playerController.SetInputEnabled(false);

                if (_loopClock != null)
                    _loopClock.PauseClock();

                if (_echoManager != null && (!wasManual || (_loopClock != null && _loopClock.ElapsedTime >= EchoManager.EchoLifetime)))
                    _echoManager.FlushAllEchoInteractions();

                TimelineRecording recording = _actionRecorder != null
                    ? _actionRecorder.StopRecording(wasManual)
                    : null;

                if (recording != null && _echoManager != null)
                    _echoManager.StoreRecording(recording);

                if (_echoManager != null)
                    _echoManager.RemoveLiveEchoes();

                ResettableRegistry.ResetAll();

                if (_playerController != null)
                    _playerController.TeleportTo(_playerSpawnPosition, _playerSpawnRotation);

                StartLoop();
            }
            finally
            {
                _isResetting = false;
            }

            OnLoopReset?.Invoke(_currentLoop);
        }

        /// <summary>
        /// Clears all Echoes, resets loop count and world objects to baseline,
        /// teleports the player to spawn, and begins loop 1.
        /// </summary>
        public void RestartLevel()
        {
            if (_isResetting)
                return;

            _isResetting = true;

            try
            {
                ResolveReferences();

                if (_playerController != null)
                    _playerController.SetInputEnabled(false);

                if (_loopClock != null)
                    _loopClock.PauseClock();

                if (_actionRecorder != null && _actionRecorder.IsRecording)
                    _actionRecorder.StopRecording(true);

                if (_echoManager != null)
                    _echoManager.ClearAllEchoes();

                _currentLoop = 0;
                _totalLevelTime = 0f;

                ResettableRegistry.ResetAll();

                var portals = FindObjectsByType<ExitPortal>(FindObjectsSortMode.None);
                for (int i = 0; i < portals.Length; i++)
                {
                    if (portals[i] != null)
                        portals[i].FullReset();
                }

                if (_playerController != null)
                    _playerController.TeleportTo(_playerSpawnPosition, _playerSpawnRotation);

                StartLoop();
            }
            finally
            {
                _isResetting = false;
            }

            OnLevelRestarted?.Invoke();
        }

        /// <summary>
        /// Stops the clock and discards the in-progress recording when the level is completed.
        /// </summary>
        public void CompleteLevelInternal()
        {
            ResolveReferences();

            if (_loopClock != null)
                _loopClock.PauseClock();

            if (_actionRecorder != null && _actionRecorder.IsRecording)
                _actionRecorder.StopRecording(false);

            if (_playerController != null)
                _playerController.SetInputEnabled(false);

            OnLevelCompleted?.Invoke();
        }

        private void HandleTimerExpired()
        {
            PerformReset(false);
        }

        private void ResolveReferences()
        {
            if (_loopClock == null)
                _loopClock = FindAnyObjectByType<LoopClock>();

            if (_actionRecorder == null)
                _actionRecorder = FindAnyObjectByType<ActionRecorder>();

            if (_echoManager == null)
                _echoManager = FindAnyObjectByType<EchoManager>();

            if (_playerController == null)
                _playerController = FindAnyObjectByType<PlayerController>();
        }

        private void SubscribeToClock()
        {
            if (_loopClock == null)
                return;

            _loopClock.OnTimerExpired -= HandleTimerExpired;
            _loopClock.OnTimerExpired += HandleTimerExpired;
        }

        private void UnsubscribeFromClock()
        {
            if (_loopClock == null)
                return;

            _loopClock.OnTimerExpired -= HandleTimerExpired;
        }
    }
}
