using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Controls a sliding door driven by one or more <see cref="IActivationSource"/> objects.
    /// Slides open and snaps closed when its sources deactivate and the doorway is clear.
    /// </summary>
    public class DoorController : ResettableObject
    {
        // ── Enums ────────────────────────────────────────────────────────────────
        public enum ActivationLogic { OR, AND }

        // ── Serialized ───────────────────────────────────────────────────────────
        [Header("Door — Activation Sources")]
        [Tooltip("MonoBehaviours that implement IActivationSource. Assign in the Inspector.")]
        [SerializeField] private List<MonoBehaviour> activationSources = new List<MonoBehaviour>();

        [Tooltip("OR: any source active opens the door. AND: all sources must be active.")]
        [SerializeField] private ActivationLogic logic = ActivationLogic.OR;

        [Header("Door — Movement")]
        [Tooltip("Optional child transform to slide (keeps root & safety trigger stationary). Moves root if null.")]
        [SerializeField] private Transform _movingPart;

        [Tooltip("Local-space positional offset when the door is fully closed (usually Vector3.zero).")]
        [SerializeField] private Vector3 closedLocalOffset = Vector3.zero;

        [Tooltip("Local-space positional offset when the door is fully open.")]
        [SerializeField] private Vector3 openLocalOffset = new Vector3(0f, 1.4f, 0f);

        [Tooltip("Units per second the door rises.")]
        [SerializeField] private float moveSpeed = 2f;

        [Header("Door — Safety")]
        [Tooltip("Tags of objects that prevent the door from closing.")]
        [SerializeField] private List<string> blockingTags = new List<string> { "Player", "Echo" };

        // ── State ────────────────────────────────────────────────────────────────
        private bool _shouldOpen;
        private float _lerpT; // 0 = closed, 1 = open
        private Vector3 _movingPartInitialLocalPos;
        private readonly HashSet<Collider> _blockingOccupants = new HashSet<Collider>();
        private readonly List<IActivationSource> _sources = new List<IActivationSource>();

        // ── Unity Events ─────────────────────────────────────────────────────────
        private void Awake()
        {
            if (_movingPart != null)
                _movingPartInitialLocalPos = _movingPart.localPosition;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            SubscribeSources();
            EvaluateAndSetTarget();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnsubscribeSources();
            _blockingOccupants.Clear();
        }

        private void Update()
        {
            if (!_shouldOpen)
            {
                TryClose();
                return;
            }

            if (_lerpT >= 1f) return;
            if (_lerpT == 0f && AudioManager.Instance != null)
                AudioManager.Instance.PlayDoorOpen();

            float travel = (openLocalOffset - closedLocalOffset).magnitude;
            _lerpT = Mathf.MoveTowards(_lerpT, 1f, moveSpeed * Time.deltaTime / Mathf.Max(0.001f, travel));
            ApplyPosition();
        }

        private void TryClose()
        {
            if (_shouldOpen || _lerpT == 0f) return;
            _blockingOccupants.RemoveWhere(col => col == null || !col.enabled || !col.gameObject.activeInHierarchy);
            if (_blockingOccupants.Count > 0) return;

            _lerpT = 0f;
            ApplyPosition();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (IsBlockingTag(other.gameObject))
                _blockingOccupants.Add(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (_blockingOccupants.Remove(other))
                TryClose();
        }

        // ── IResettable ──────────────────────────────────────────────────────────
        public override void CaptureInitialState()
        {
            base.CaptureInitialState();
            if (_movingPart != null)
                _movingPartInitialLocalPos = _movingPart.localPosition;
        }

        public override void ResetToInitialState()
        {
            base.ResetToInitialState();
            _blockingOccupants.Clear();
            _lerpT = 0f;
            ApplyPosition();
        }

        // ── Source Subscription ──────────────────────────────────────────────────
        private void SubscribeSources()
        {
            _sources.Clear();
            foreach (var mb in activationSources)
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

        private void OnSourceChanged(bool _) => EvaluateAndSetTarget();

        private void EvaluateAndSetTarget()
        {
            _shouldOpen = ShouldBeOpen();
            TryClose();
        }

        // ── Logic ────────────────────────────────────────────────────────────────
        private bool ShouldBeOpen()
        {
            if (_sources.Count == 0) return false;

            if (logic == ActivationLogic.OR)
            {
                foreach (var s in _sources)
                    if (s.IsActive) return true;
                return false;
            }
            else // AND
            {
                foreach (var s in _sources)
                    if (!s.IsActive) return false;
                return true;
            }
        }

        private void ApplyPosition()
        {
            Vector3 localOffset = Vector3.Lerp(closedLocalOffset, openLocalOffset, _lerpT);
            if (_movingPart != null)
                _movingPart.localPosition = _movingPartInitialLocalPos + localOffset;
            else
                transform.position = InitialPosition + transform.rotation * localOffset;
        }

        private bool IsBlockingTag(GameObject go)
        {
            foreach (var tag in blockingTags)
                if (go.CompareTag(tag)) return true;
            return false;
        }

        // ── Gizmos ───────────────────────────────────────────────────────────────
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(transform.position + openLocalOffset, Vector3.one * 0.2f);
        }
    }
}
