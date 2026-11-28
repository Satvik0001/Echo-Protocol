using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Replays a finalized <see cref="TimelineRecording"/> on an Echo instance,
    /// interpolating transforms and triggering recorded interactions in sync with <see cref="LoopClock"/>.
    /// </summary>
    public class EchoReplayController : MonoBehaviour
    {
        [Header("Animation")]
        [Tooltip("Optional Animator component driven by the recorded MoveState float parameter.")]
        [SerializeField] private Animator _animator;

        private static readonly int MoveStateHash = Animator.StringToHash("MoveState");

        private TimelineRecording _recording;
        private int _nextInteractionIndex;
        private bool _checkedAnimatorParams;
        private bool _hasMoveStateParam;
        private Transform _labelTransform;

        /// <summary>The timeline recording assigned to this Echo.</summary>
        public TimelineRecording Recording => _recording;

        /// <summary>Whether this Echo has been initialized with a recording.</summary>
        public bool IsInitialized => _recording != null;

        internal bool IsWalking { get; private set; }

        private void Awake()
        {
            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();

            _labelTransform = transform.Find("EchoNumber");
        }

        private void LateUpdate()
        {
            if (_labelTransform != null && Camera.main != null)
            {
                _labelTransform.rotation = Camera.main.transform.rotation;
            }
        }

        /// <summary>Assigns the recording and applies its first pose.</summary>
        internal void Initialize(TimelineRecording recording)
        {
            _recording = recording;
            ApplyFrameAtTime(0f);
        }

        /// <summary>Replays the recorded pose and interactions up to the Echo's lifetime limit.</summary>
        internal void AdvancePlayback(float elapsed)
        {
            if (_recording == null)
                return;

            ApplyFrameAtTime(Mathf.Min(elapsed, EchoManager.EchoLifetime));
            ProcessInteractions(elapsed);
        }

        private void ApplyFrameAtTime(float time)
        {
            if (_recording == null || _recording.Frames.Count == 0)
                return;

            RecordedFrame frame = _recording.GetInterpolatedFrame(time);
            transform.SetPositionAndRotation(frame.Position, frame.Rotation);

            float moveState = time <= _recording.Duration ? frame.MoveState : 0f;
            IsWalking = moveState > 0f;
            UpdateAnimator(moveState);
        }

        private void UpdateAnimator(float moveState)
        {
            if (_animator == null || !_animator.isActiveAndEnabled || _animator.runtimeAnimatorController == null)
                return;

            if (!_checkedAnimatorParams && _animator.isInitialized)
            {
                _checkedAnimatorParams = true;
                _hasMoveStateParam = false;
                AnimatorControllerParameter[] parameters = _animator.parameters;
                for (int i = 0; i < parameters.Length; i++)
                {
                    if (parameters[i].nameHash == MoveStateHash)
                    {
                        _hasMoveStateParam = true;
                        break;
                    }
                }
            }

            if (_hasMoveStateParam)
            {
                _animator.SetFloat(MoveStateHash, moveState);
            }
        }

        private void ProcessInteractions(float currentTime)
        {
            IReadOnlyList<RecordedInteraction> interactions = _recording.Interactions;
            if (interactions == null || interactions.Count == 0)
                return;

            while (_nextInteractionIndex < interactions.Count &&
                   interactions[_nextInteractionIndex].Timestamp <= currentTime &&
                   interactions[_nextInteractionIndex].Timestamp < EchoManager.EchoLifetime)
            {
                ExecuteInteraction(interactions[_nextInteractionIndex]);
                _nextInteractionIndex++;
            }
        }

        private void ExecuteInteraction(RecordedInteraction interaction)
        {
            if (string.IsNullOrEmpty(interaction.TargetId))
                return;

            ObjectIdentifier target = ObjectIdentifier.FindByGuid(interaction.TargetId);
            if (target == null)
                return;

            switch (interaction.Type)
            {
                case InteractionType.SwitchActivate:
                case InteractionType.SwitchDeactivate:
                case InteractionType.GenericInteract:
                    IInteractable interactable = target.GetComponent<IInteractable>();
                    if (interactable == null)
                        interactable = target.GetComponentInParent<IInteractable>();

                    if (interactable != null && interactable.CanInteract(gameObject))
                    {
                        interactable.Interact(gameObject);
                    }
                    break;

                case InteractionType.PressurePlateEnter:
                case InteractionType.PressurePlateExit:
                    // Handled physically by the Echo's trigger collider interacting with PressurePlate.
                    break;
            }
        }
    }
}
