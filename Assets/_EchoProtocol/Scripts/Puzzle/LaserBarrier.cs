using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// A laser barrier that blocks access and triggers a loop reset on player contact.
    /// Deactivates when all linked <see cref="IActivationSource"/> objects are active.
    /// Echoes pass through without triggering a reset.
    /// </summary>
    public class LaserBarrier : ResettableObject
    {
        // ── Serialized ───────────────────────────────────────────────────────
        [Header("Laser Barrier — Activation Sources")]
        [Tooltip("MonoBehaviours implementing IActivationSource. When ALL are active, laser deactivates.")]
        [SerializeField] private List<MonoBehaviour> _activationSources = new List<MonoBehaviour>();

        [Header("Laser Barrier — Endpoints")]
        [Tooltip("Start point of the laser beam.")]
        [SerializeField] private Transform _startPoint;

        [Tooltip("End point of the laser beam.")]
        [SerializeField] private Transform _endPoint;

        [Header("Laser Barrier — Visuals")]
        [Tooltip("LineRenderer displaying the laser beam.")]
        [SerializeField] private LineRenderer _lineRenderer;

        [Tooltip("Color when the laser is active (dangerous). Default: Hazard Red.")]
        [SerializeField] private Color _activeColor = new Color(1f, 0.325f, 0.392f, 1f); // #FF5364

        [Tooltip("Color when the laser is deactivated (safe).")]
        [SerializeField] private Color _inactiveColor = new Color(0.5f, 0.5f, 0.5f, 0.1f);

        [Header("Laser Barrier — Gameplay")]
        [Tooltip("Tags that trigger a loop reset on contact with an active laser.")]
        [SerializeField] private List<string> _resetTags = new List<string> { "Player" };

        // ── State ────────────────────────────────────────────────────────────
        private readonly List<IActivationSource> _sources = new List<IActivationSource>();
        private bool _isLaserActive = true;

        /// <summary>True when the laser is on and dangerous.</summary>
        public bool IsLaserActive => _isLaserActive;

        // ── Unity Events ─────────────────────────────────────────────────────
        protected override void OnEnable()
        {
            base.OnEnable();
            SubscribeSources();
            UpdateLaserState();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnsubscribeSources();
        }

        private void LateUpdate()
        {
            UpdateLineRenderer();
        }

        private void OnTriggerEnter(Collider other)
        {
            TryResetTarget(other);
        }

        private void OnTriggerStay(Collider other)
        {
            TryResetTarget(other);
        }

        private void TryResetTarget(Collider other)
        {
            if (!_isLaserActive) return;
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay) return;

            // Only reset for player tags, not echoes
            foreach (var tag in _resetTags)
            {
                if (other.CompareTag(tag))
                {
                    if (other.GetComponent<EchoReplayController>() != null) return;

                    var tlm = FindAnyObjectByType<TimeLoopManager>();
                    if (tlm == null || tlm.IsResetting) return;

                    if (AudioManager.Instance != null)
                        AudioManager.Instance.PlayLaserReset();

                    tlm.ManualReset();
                    return;
                }
            }
        }

        // ── IResettable ──────────────────────────────────────────────────────
        public override void ResetToInitialState()
        {
            base.ResetToInitialState();
            UpdateLaserState();
        }

        // ── Source Subscription ──────────────────────────────────────────────
        private void SubscribeSources()
        {
            _sources.Clear();
            foreach (var mb in _activationSources)
            {
                if (mb == null) continue;
                if (mb is IActivationSource src)
                {
                    _sources.Add(src);
                    src.OnActivationChanged += OnSourceChanged;
                }
            }
        }

        private void UnsubscribeSources()
        {
            foreach (var src in _sources)
                src.OnActivationChanged -= OnSourceChanged;
            _sources.Clear();
        }

        private void OnSourceChanged(bool _) => UpdateLaserState();

        private void UpdateLaserState()
        {
            // Laser deactivates when ALL sources are active
            bool allActive = _sources.Count > 0;
            foreach (var s in _sources)
            {
                if (!s.IsActive)
                {
                    allActive = false;
                    break;
                }
            }

            _isLaserActive = !allActive;
            UpdateLineRenderer();
        }

        private void UpdateLineRenderer()
        {
            if (_lineRenderer == null) return;

            Vector3 start = _startPoint != null ? _startPoint.position : transform.position;
            Vector3 end = _endPoint != null ? _endPoint.position : transform.position + transform.forward * 5f;

            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, start);
            _lineRenderer.SetPosition(1, end);

            Color color = _isLaserActive ? _activeColor : _inactiveColor;
            _lineRenderer.startColor = color;
            _lineRenderer.endColor = color;
            _lineRenderer.enabled = _isLaserActive;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 start = _startPoint != null ? _startPoint.position : transform.position;
            Vector3 end = _endPoint != null ? _endPoint.position : transform.position + transform.forward * 5f;
            Gizmos.color = _isLaserActive ? Color.red : Color.gray;
            Gizmos.DrawLine(start, end);
        }
    }
}
