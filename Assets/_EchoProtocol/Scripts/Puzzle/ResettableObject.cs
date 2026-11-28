using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Abstract base MonoBehaviour for any object that participates in the time-loop reset system.
    /// Automatically registers/unregisters with ResettableRegistry and captures initial
    /// world position and rotation so subclasses can restore them.
    /// </summary>
    public abstract class ResettableObject : MonoBehaviour, IResettable
    {
        // ── Serialized ───────────────────────────────────────────────────────────
        [Header("Resettable Object")]
        [Tooltip("When true, position and rotation are captured once on first enable. " +
                 "Disable if the object's initial transform is set dynamically at runtime.")]
        [SerializeField] private bool captureOnFirstEnable = true;

        // ── State ────────────────────────────────────────────────────────────────
        private Vector3    _initialPosition;
        private Quaternion _initialRotation;
        private bool       _hasCaptured;

        // ── Unity Events ─────────────────────────────────────────────────────────
        protected virtual void OnEnable()
        {
            ResettableRegistry.Register(this);
            if (captureOnFirstEnable && !_hasCaptured)
                CaptureInitialState();
        }

        protected virtual void OnDisable()
        {
            ResettableRegistry.Unregister(this);
        }

        // ── IResettable ──────────────────────────────────────────────────────────
        /// <summary>
        /// Stores the current world position and rotation as the baseline.
        /// Call this once when the puzzle is fully set up.
        /// </summary>
        public virtual void CaptureInitialState()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
            _hasCaptured = true;
        }

        /// <summary>
        /// Restores position and rotation to the captured values.
        /// Override in subclasses to also reset gameplay state; call base first.
        /// </summary>
        public virtual void ResetToInitialState()
        {
            if (!_hasCaptured) return;
            transform.position = _initialPosition;
            transform.rotation = _initialRotation;
        }

        // ── Helpers ──────────────────────────────────────────────────────────────
        /// <summary>Stored world position at the moment of capture.</summary>
        protected Vector3 InitialPosition => _initialPosition;

        /// <summary>Stored world rotation at the moment of capture.</summary>
        protected Quaternion InitialRotation => _initialRotation;

        /// <summary>True if CaptureInitialState has been called at least once.</summary>
        protected bool HasCaptured => _hasCaptured;
    }
}
