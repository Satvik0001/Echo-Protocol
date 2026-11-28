using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// A pressure plate that activates when one or more objects with the "Player" or "Echo" tag
    /// (or the configured physics layer) stand on it. Supports multiple simultaneous occupants
    /// (player + echoes). Fires <see cref="OnActivationChanged"/> and changes material when
    /// the active state flips.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PressurePlate : ResettableObject, IActivationSource
    {
        // ── IActivationSource ────────────────────────────────────────────────────
        public event System.Action<bool> OnActivationChanged;

        // ── Serialized ───────────────────────────────────────────────────────────
        [Header("Pressure Plate — Detection")]
        [Tooltip("Tags that count as valid occupants. Defaults to Player and Echo.")]
        [SerializeField] private List<string> validTags = new List<string> { "Player", "Echo" };

        [Header("Pressure Plate — Visuals")]
        [Tooltip("Material applied to the mesh when the plate is active (occupied).")]
        [SerializeField] private Material activeMaterial;

        [Tooltip("Material applied to the mesh when the plate is inactive.")]
        [SerializeField] private Material inactiveMaterial;

        [Tooltip("MeshRenderer whose material will be swapped. Auto-detected if not set.")]
        [SerializeField] private MeshRenderer plateRenderer;

        [Tooltip("Stroke of the sprung treadle above the fixed plate frame.")]
        [SerializeField] private ActuatorStroke _actuator = new ActuatorStroke();

        // ── State ────────────────────────────────────────────────────────────────
        private readonly HashSet<Collider> _occupants = new HashSet<Collider>();
        private readonly List<Collider> _staleOccupants = new List<Collider>();
        public bool IsActive => _occupants.Count > 0;

        // ── Unity Events ─────────────────────────────────────────────────────────
        protected override void OnEnable()
        {
            base.OnEnable();
            if (plateRenderer == null)
                plateRenderer = GetComponentInChildren<MeshRenderer>();

            // Make sure the trigger flag is set
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            ApplyVisual();
            _actuator.Snap(IsActive);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _occupants.Clear();
        }

        private void FixedUpdate() => RemoveStaleOccupants();

        private void Update() => _actuator.Advance(IsActive, Time.deltaTime);

        internal void RemoveStaleOccupants()
        {
            if (_occupants.Count == 0) return;

            _staleOccupants.Clear();
            foreach (var col in _occupants)
            {
                if (col == null || !col.enabled || !col.gameObject.activeInHierarchy)
                    _staleOccupants.Add(col);
            }

            if (_staleOccupants.Count > 0)
            {
                bool wasActive = IsActive;
                foreach (var stale in _staleOccupants)
                    _occupants.Remove(stale);

                if (IsActive != wasActive)
                    NotifyActivationChanged();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!IsValidOccupant(other.gameObject)) return;

            bool wasActive = IsActive;
            if (_occupants.Add(other) && IsActive != wasActive)
                NotifyActivationChanged();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!IsValidOccupant(other.gameObject)) return;

            bool wasActive = IsActive;
            if (_occupants.Remove(other) && IsActive != wasActive)
                NotifyActivationChanged();
        }

        // ── IResettable ──────────────────────────────────────────────────────────
        public override void ResetToInitialState()
        {
            base.ResetToInitialState();

            bool wasActive = IsActive;
            _occupants.Clear();
            if (IsActive != wasActive)
                NotifyActivationChanged();
            else
                ApplyVisual(); // ensure visual is correct even if state did not change
            _actuator.Snap(false);
        }

        // ── Helpers ──────────────────────────────────────────────────────────────
        private bool IsValidOccupant(GameObject go)
        {
            foreach (var tag in validTags)
            {
                if (go.CompareTag(tag)) return true;
            }
            return false;
        }

        private void NotifyActivationChanged()
        {
            ApplyVisual();
            if (IsActive && AudioManager.Instance != null)
                AudioManager.Instance.PlayPlateActivate();
            OnActivationChanged?.Invoke(IsActive);
        }

        private void ApplyVisual()
        {
            if (plateRenderer == null) return;
            var mat = IsActive ? activeMaterial : inactiveMaterial;
            if (mat != null)
                plateRenderer.material = mat;
        }

        // ── Editor Gizmos ────────────────────────────────────────────────────────
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = IsActive ? Color.cyan : Color.gray;
            Gizmos.DrawWireCube(transform.position, Vector3.one * 0.1f);
        }
    }
}
