using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// A platform that moves between waypoints on a deterministic schedule
    /// synchronized to <see cref="LoopClock"/>. Carries the player while aboard.
    /// </summary>
    public class MovingPlatform : ResettableObject
    {
        public enum MovementMode { PingPong, Loop }

        // ── Serialized ───────────────────────────────────────────────────────
        [Header("Moving Platform — Waypoints")]
        [Tooltip("Ordered waypoint positions the platform travels between.")]
        [SerializeField] private Transform[] _waypoints;

        [Header("Moving Platform — Movement")]
        [Tooltip("Speed in meters per second.")]
        [SerializeField] private float _speed = 2f;

        [Tooltip("Seconds to wait at each end of a PingPong path before departing.")]
        [SerializeField, Min(0f)] private float _dockDuration;

        [Tooltip("PingPong reverses at each end. Loop wraps back to start.")]
        [SerializeField] private MovementMode _mode = MovementMode.PingPong;

        [Header("Moving Platform — References")]
        [Tooltip("LoopClock for deterministic timing. Auto-resolved if unassigned.")]
        [SerializeField] private LoopClock _loopClock;

        private PlayerController _rider;
        private Vector3[] _waypointPositions;
        private float _totalPathLength;
        private float[] _cumulativeDistances;

        // ── Unity Events ─────────────────────────────────────────────────────
        protected override void OnEnable()
        {
            base.OnEnable();
            if (_loopClock == null) _loopClock = FindAnyObjectByType<LoopClock>();
            CacheWaypointData();
        }

        private void Update()
        {
            if (_loopClock == null || !_loopClock.IsRunning) return;
            if (_waypointPositions == null || _waypointPositions.Length < 2) return;

            float distanceTraveled = _loopClock.ElapsedTime * _speed;
            Vector3 destination = GetPositionAlongPath(distanceTraveled);
            Vector3 displacement = destination - transform.position;
            transform.position = destination;

            if (_rider != null)
                _rider.AddPlatformDisplacement(displacement);
        }

        protected override void OnDisable()
        {
            _rider = null;
            base.OnDisable();
        }

        private void OnTriggerStay(Collider other)
        {
            if (other is CharacterController && other.TryGetComponent(out PlayerController rider))
                _rider = rider;
        }

        private void OnTriggerExit(Collider other)
        {
            if (_rider != null && other is CharacterController && other.gameObject == _rider.gameObject)
                _rider = null;
        }

        // ── IResettable ──────────────────────────────────────────────────────
        public override void ResetToInitialState()
        {
            _rider = null;
            base.ResetToInitialState();
        }

        // ── Path Calculation ─────────────────────────────────────────────────
        private void CacheWaypointData()
        {
            if (_waypoints == null || _waypoints.Length < 2)
            {
                _waypointPositions = null;
                return;
            }

            _waypointPositions = new Vector3[_waypoints.Length];
            _cumulativeDistances = new float[_waypoints.Length];
            _totalPathLength = 0f;

            for (int i = 0; i < _waypoints.Length; i++)
            {
                _waypointPositions[i] = _waypoints[i] != null ? _waypoints[i].position : transform.position;
                if (i > 0)
                {
                    _totalPathLength += Vector3.Distance(_waypointPositions[i - 1], _waypointPositions[i]);
                }
                _cumulativeDistances[i] = _totalPathLength;
            }
        }

        private Vector3 GetPositionAlongPath(float distance)
        {
            if (_waypointPositions.Length < 2) return transform.position;

            if (_mode == MovementMode.PingPong)
            {
                float dockDistance = _dockDuration * Mathf.Max(0f, _speed);
                float outboundEnd = dockDistance + _totalPathLength;
                float cycle = outboundEnd * 2f;
                if (cycle <= 0f) return _waypointPositions[0];

                float progress = distance % cycle;
                float alongPath = progress <= outboundEnd ? progress - dockDistance : cycle - progress;
                return InterpolateAlongPath(alongPath);
            }
            else // Loop
            {
                if (_totalPathLength <= 0f) return _waypointPositions[0];
                float t = distance % _totalPathLength;
                return InterpolateAlongPath(t);
            }
        }

        private Vector3 InterpolateAlongPath(float distance)
        {
            distance = Mathf.Clamp(distance, 0f, _totalPathLength);

            for (int i = 1; i < _cumulativeDistances.Length; i++)
            {
                if (distance <= _cumulativeDistances[i])
                {
                    float segStart = _cumulativeDistances[i - 1];
                    float segEnd = _cumulativeDistances[i];
                    float segLength = segEnd - segStart;
                    float t = segLength > 0f ? (distance - segStart) / segLength : 0f;
                    return Vector3.Lerp(_waypointPositions[i - 1], _waypointPositions[i], t);
                }
            }

            return _waypointPositions[_waypointPositions.Length - 1];
        }

        private void OnDrawGizmosSelected()
        {
            if (_waypoints == null || _waypoints.Length < 2) return;
            Gizmos.color = Color.yellow;
            for (int i = 0; i < _waypoints.Length - 1; i++)
            {
                if (_waypoints[i] != null && _waypoints[i + 1] != null)
                {
                    Gizmos.DrawLine(_waypoints[i].position, _waypoints[i + 1].position);
                    Gizmos.DrawSphere(_waypoints[i].position, 0.15f);
                }
            }
            if (_waypoints[_waypoints.Length - 1] != null)
                Gizmos.DrawSphere(_waypoints[_waypoints.Length - 1].position, 0.15f);
        }
    }
}
