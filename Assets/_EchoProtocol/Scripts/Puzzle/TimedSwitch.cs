using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// A switch that activates when interacted with and stays active for a configurable duration.
    /// Timer is synchronized to <see cref="LoopClock"/> elapsed time for deterministic replay.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TimedSwitch : ResettableObject, IInteractable, IActivationSource
    {
        // ── IActivationSource ────────────────────────────────────────────────
        public event Action<bool> OnActivationChanged;
        public bool IsActive => _isActive;

        // ── Serialized ───────────────────────────────────────────────────────
        [Header("Timed Switch — Timing")]
        [Tooltip("How long the switch stays active after interaction (seconds).")]
        [SerializeField] private float _activeDuration = 5f;

        [Header("Timed Switch — References")]
        [Tooltip("LoopClock used for synchronized timing. Auto-resolved if unassigned.")]
        [SerializeField] private LoopClock _loopClock;

        [Header("Timed Switch — Visuals")]
        [Tooltip("Material applied when the switch is active.")]
        [SerializeField] private Material _activeMaterial;

        [Tooltip("Material applied when the switch is inactive.")]
        [SerializeField] private Material _inactiveMaterial;

        [Tooltip("MeshRenderer whose material changes on activation. Auto-detected if null.")]
        [SerializeField] private MeshRenderer _meshRenderer;

        [Tooltip("Travel of the switch lever between its two stops.")]
        [SerializeField] private ActuatorStroke _actuator = new ActuatorStroke();

        [Tooltip("Optional world-space TextMeshPro showing remaining time.")]
        [SerializeField] private TMPro.TMP_Text _countdownText;

        // ── State ────────────────────────────────────────────────────────────
        private bool _isActive;
        private float _activationTime;
        private float _deactivationTime;

        /// <summary>Remaining activation time in seconds (0 when inactive).</summary>
        public float RemainingActiveTime
        {
            get
            {
                if (!_isActive || _loopClock == null) return 0f;
                return Mathf.Max(0f, _deactivationTime - _loopClock.ElapsedTime);
            }
        }

        /// <summary>Configured duration the switch stays active.</summary>
        public float ActiveDuration => _activeDuration;

        // ── Unity Events ─────────────────────────────────────────────────────
        protected override void OnEnable()
        {
            base.OnEnable();
            if (_loopClock == null) _loopClock = FindAnyObjectByType<LoopClock>();
            if (_meshRenderer == null) _meshRenderer = GetComponentInChildren<MeshRenderer>();
            ApplyVisual();
            _actuator.Snap(_isActive);
        }

        private void Update()
        {
            _actuator.Advance(_isActive, Time.deltaTime);
            if (!_isActive || _loopClock == null) return;

            // Update countdown display
            if (_countdownText != null)
            {
                float remaining = RemainingActiveTime;
                _countdownText.text = remaining > 0f ? remaining.ToString("F1") : "";
            }

            // Check if timer expired
            if (_loopClock.ElapsedTime >= _deactivationTime)
            {
                SetActive(false);
            }
        }

        // ── IInteractable ────────────────────────────────────────────────────
        public bool CanInteract(GameObject interactor)
        {
            return !_isActive;
        }

        public void Interact(GameObject interactor)
        {
            if (_isActive) return;

            if (_loopClock == null) _loopClock = FindAnyObjectByType<LoopClock>();
            if (_loopClock == null)
            {
                Debug.LogWarning("[TimedSwitch] No LoopClock found; cannot activate.", this);
                return;
            }

            _activationTime = _loopClock.ElapsedTime;
            _deactivationTime = _activationTime + _activeDuration;
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySwitchClick();
            SetActive(true);
        }

        // ── IResettable ──────────────────────────────────────────────────────
        public override void ResetToInitialState()
        {
            base.ResetToInitialState();
            SetActive(false);
            _actuator.Snap(false);
            _activationTime = 0f;
            _deactivationTime = 0f;
            if (_countdownText != null) _countdownText.text = "";
        }

        // ── Helpers ──────────────────────────────────────────────────────────
        private void SetActive(bool active)
        {
            if (_isActive == active) return;
            _isActive = active;
            ApplyVisual();
            OnActivationChanged?.Invoke(_isActive);
        }

        private void ApplyVisual()
        {
            if (_meshRenderer == null) return;
            var mat = _isActive ? _activeMaterial : _inactiveMaterial;
            if (mat != null) _meshRenderer.material = mat;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = _isActive ? Color.green : Color.gray;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
        }
    }
}
