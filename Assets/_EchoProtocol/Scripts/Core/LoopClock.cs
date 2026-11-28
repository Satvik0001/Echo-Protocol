using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Countdown timer that is the authoritative time source for the time-loop.
    /// All Echoes and timed puzzle objects read ElapsedTime from this component.
    /// Default loop duration is 15 seconds.
    /// </summary>
    public class LoopClock : MonoBehaviour
    {
        // ------------------------------------------------------------------ //
        //  Inspector
        // ------------------------------------------------------------------ //

        [Header("Timer Settings")]
        [Tooltip("Total duration of one time-loop in seconds.")]
        [SerializeField] private float _loopDuration = 15f;

        [Tooltip("Time remaining below which OnTimeWarning is fired (seconds).")]
        [SerializeField] private float _warningThreshold = 5f;

        // ------------------------------------------------------------------ //
        //  Events
        // ------------------------------------------------------------------ //

        /// <summary>Fired once when the countdown reaches zero.</summary>
        public event Action OnTimerExpired;

        /// <summary>
        /// Fired once per loop when RemainingTime first drops below the warning threshold.
        /// Parameter is the threshold value that was crossed.
        /// </summary>
        public event Action<float> OnTimeWarning;

        // ------------------------------------------------------------------ //
        //  State
        // ------------------------------------------------------------------ //

        private float _elapsed;
        private bool _isRunning;
        private bool _warningFired;

        // ------------------------------------------------------------------ //
        //  Public API
        // ------------------------------------------------------------------ //

        /// <summary>Seconds elapsed since the clock was last started.</summary>
        public float ElapsedTime => _elapsed;

        /// <summary>Seconds remaining until the loop expires.</summary>
        public float RemainingTime => Mathf.Max(0f, _loopDuration - _elapsed);

        /// <summary>Whether the clock is currently counting down.</summary>
        public bool IsRunning => _isRunning;

        /// <summary>Total configured loop duration.</summary>
        public float LoopDuration => _loopDuration;

        /// <summary>Configures the loop duration safely without requiring reflection.</summary>
        public void SetLoopDuration(float duration)
        {
            _loopDuration = Mathf.Max(0.1f, duration);
        }

        /// <summary>Start (or resume) the countdown.</summary>
        public void StartClock()
        {
            _isRunning = true;
        }

        /// <summary>Pause the countdown without resetting elapsed time.</summary>
        public void PauseClock()
        {
            _isRunning = false;
        }

        /// <summary>Stop and reset elapsed time to zero, ready for a new loop.</summary>
        public void ResetClock()
        {
            _isRunning = false;
            _elapsed = 0f;
            _warningFired = false;
        }

        /// <summary>Stop, reset, and immediately start the clock.</summary>
        public void RestartClock()
        {
            ResetClock();
            StartClock();
        }

        // ------------------------------------------------------------------ //
        //  Unity Lifecycle
        // ------------------------------------------------------------------ //

        private void Update()
        {
            if (!_isRunning) return;

            _elapsed += Time.deltaTime;

            // Fire warning once per loop (only if not expiring on this same tick)
            if (_elapsed < _loopDuration && !_warningFired && RemainingTime <= _warningThreshold)
            {
                _warningFired = true;
                OnTimeWarning?.Invoke(_warningThreshold);
            }

            // Check expiry
            if (_elapsed >= _loopDuration)
            {
                _elapsed = _loopDuration;
                _isRunning = false;
                OnTimerExpired?.Invoke();
            }
        }
    }
}
