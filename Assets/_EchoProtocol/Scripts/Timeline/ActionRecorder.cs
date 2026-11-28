using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Samples player movement, orientation, and interaction events at ~30 Hz synced to
    /// <see cref="LoopClock.ElapsedTime"/> and seals them into an immutable
    /// <see cref="TimelineRecording"/> when the loop ends.
    /// </summary>
    public class ActionRecorder : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("PlayerController whose transform and locomotion states are recorded.")]
        [SerializeField] private PlayerController _playerController;

        [Tooltip("Authoritative LoopClock used for timestamps. Auto-resolved if unassigned.")]
        [SerializeField] private LoopClock _loopClock;

        [Tooltip("PlayerInteraction whose interaction events are captured during recording. Auto-resolved if unassigned.")]
        [SerializeField] private PlayerInteraction _playerInteraction;

        [Header("Sampling Settings")]
        [Tooltip("Sampling interval in seconds (~30 Hz by default).")]
        [SerializeField] private float _recordInterval = 1f / 30f;

        private TimelineRecording _currentRecording;
        private float _lastRecordedTimestamp;
        private bool _isRecording;

        /// <summary>Whether the recorder is currently capturing frames.</summary>
        public bool IsRecording => _isRecording;

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnEnable()
        {
            ResolveReferences();
            SubscribeInteraction();
        }

        private void OnDisable()
        {
            UnsubscribeInteraction();
        }

        private void Update()
        {
            if (!_isRecording || _currentRecording == null || _playerController == null)
                return;

            float timestamp = GetCurrentTimestamp();
            float interval = Mathf.Max(0.001f, _recordInterval);

            if (timestamp - _lastRecordedTimestamp >= interval)
            {
                CaptureFrame(timestamp);
            }
        }

        /// <summary>
        /// Begins a fresh <see cref="TimelineRecording"/> and captures the initial frame at loop start.
        /// </summary>
        public void StartRecording()
        {
            ResolveReferences();

            _currentRecording = new TimelineRecording();
            _lastRecordedTimestamp = -1f;
            _isRecording = true;

            if (_playerController != null)
            {
                CaptureFrame();
            }
            else
            {
                Debug.LogWarning("[ActionRecorder] Started recording without a PlayerController reference.");
            }
        }

        /// <summary>
        /// Stops capturing, finalizes the active recording, and returns it.
        /// Returns null if recording was not active.
        /// </summary>
        /// <param name="wasManualReset">True if the player manually reset the loop before timer expiry.</param>
        /// <returns>The finalized <see cref="TimelineRecording"/>, or null if none was active.</returns>
        public TimelineRecording StopRecording(bool wasManualReset)
        {
            if (!_isRecording || _currentRecording == null)
            {
                _isRecording = false;
                _currentRecording = null;
                return null;
            }

            _isRecording = false;

            if (_playerController != null)
            {
                float timestamp = GetCurrentTimestamp();
                var frames = _currentRecording.Frames;
                if (frames.Count == 0 || timestamp > frames[frames.Count - 1].Timestamp + 0.0001f)
                {
                    CaptureFrame(timestamp);
                }
            }

            _currentRecording.Finalize(wasManualReset);
            TimelineRecording finalized = _currentRecording;
            _currentRecording = null;
            return finalized;
        }

        /// <summary>
        /// Appends a timestamped interaction event to the active recording.
        /// </summary>
        /// <param name="interaction">The recorded interaction event.</param>
        public void RecordInteraction(RecordedInteraction interaction)
        {
            if (!_isRecording || _currentRecording == null)
                return;

            _currentRecording.AddInteraction(interaction);
        }

        /// <summary>
        /// Convenience overload that creates and records an interaction using the current LoopClock timestamp.
        /// </summary>
        /// <param name="targetId">The ObjectIdentifier GUID of the target object.</param>
        /// <param name="type">The category of interaction.</param>
        public void RecordInteraction(string targetId, InteractionType type)
        {
            if (!_isRecording || _currentRecording == null)
                return;

            _currentRecording.AddInteraction(new RecordedInteraction(GetCurrentTimestamp(), targetId, type));
        }

        private void ResolveReferences()
        {
            if (_playerController == null)
                _playerController = FindAnyObjectByType<PlayerController>();

            if (_loopClock == null)
                _loopClock = FindAnyObjectByType<LoopClock>();

            if (_playerInteraction == null)
                _playerInteraction = _playerController != null
                    ? _playerController.GetComponent<PlayerInteraction>()
                    : FindAnyObjectByType<PlayerInteraction>();
        }

        private void SubscribeInteraction()
        {
            if (_playerInteraction == null) return;
            _playerInteraction.OnInteractionPerformed -= HandleInteractionPerformed;
            _playerInteraction.OnInteractionPerformed += HandleInteractionPerformed;
        }

        private void UnsubscribeInteraction()
        {
            if (_playerInteraction == null) return;
            _playerInteraction.OnInteractionPerformed -= HandleInteractionPerformed;
        }

        private void HandleInteractionPerformed(IInteractable target)
        {
            if (!_isRecording || _currentRecording == null || target == null)
                return;

            Component targetComponent = target as Component;
            if (targetComponent == null)
                return;

            ObjectIdentifier identifier = targetComponent.GetComponent<ObjectIdentifier>();
            if (identifier == null)
                identifier = targetComponent.GetComponentInParent<ObjectIdentifier>();

            if (identifier == null || string.IsNullOrEmpty(identifier.Guid))
            {
                Debug.LogWarning($"[ActionRecorder] Interaction target '{targetComponent.name}' has no valid ObjectIdentifier.", targetComponent);
                return;
            }

            InteractionType type = target is TimedSwitch
                ? InteractionType.SwitchActivate
                : InteractionType.GenericInteract;

            RecordInteraction(identifier.Guid, type);
        }

        private float GetCurrentTimestamp()
        {
            if (_loopClock == null)
                _loopClock = FindAnyObjectByType<LoopClock>();

            return _loopClock != null ? _loopClock.ElapsedTime : 0f;
        }

        private void CaptureFrame()
        {
            CaptureFrame(GetCurrentTimestamp());
        }

        private void CaptureFrame(float timestamp)
        {
            if (_currentRecording == null || _playerController == null)
                return;

            _lastRecordedTimestamp = timestamp;
            RecordedFrame frame = new RecordedFrame(
                timestamp,
                _playerController.Position,
                _playerController.Rotation,
                _playerController.MoveState,
                _playerController.AnimState
            );
            _currentRecording.AddFrame(frame);
        }
    }
}
