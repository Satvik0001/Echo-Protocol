using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// CharacterController-based player movement controller tuned for a 45-degree isometric camera.
    /// Supports smooth acceleration/deceleration, diagonal normalization, gravity, and deterministic teleportation.
    /// </summary>
    // MovingPlatform supplies the frame displacement before the controller applies movement.
    [DefaultExecutionOrder(10)]
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [Tooltip("Maximum horizontal movement speed in meters per second.")]
        [SerializeField] private float _moveSpeed = 5f;

        [Tooltip("Rate of speed change when accelerating or decelerating (m/s^2).")]
        [SerializeField] private float _acceleration = 20f;

        [Tooltip("Maximum angular turn speed toward the movement direction (degrees/second).")]
        [SerializeField] private float _rotationSpeed = 720f;

        [Header("Physics")]
        [Tooltip("Downward gravitational acceleration applied to the character (m/s^2).")]
        [SerializeField] private float _gravity = -20f;

        private static readonly Quaternion IsometricRotation = Quaternion.Euler(0f, 45f, 0f);

        private CharacterController _controller;
        private Vector3 _velocity;
        private Vector3 _platformDisplacement;
        private Vector3 _moveInput;
        private Vector3 _moveDirection;
        private float _currentSpeed;
        private bool _inputEnabled = true;

        /// <summary>True when the player's horizontal movement speed exceeds the idle threshold.</summary>
        public bool IsMoving => _currentSpeed > 0.1f;

        /// <summary>Current movement state byte (0 = idle, 1 = moving) for timeline recording.</summary>
        public byte MoveState => IsMoving ? (byte)1 : (byte)0;

        /// <summary>Current animation state index for timeline recording.</summary>
        public byte AnimState => MoveState;

        /// <summary>Current world-space position.</summary>
        public Vector3 Position => transform.position;

        /// <summary>Current world-space rotation.</summary>
        public Quaternion Rotation => transform.rotation;

        /// <summary>Current horizontal movement speed in meters per second.</summary>
        public float CurrentSpeed => _currentSpeed;

        /// <summary>Whether movement input is currently accepted.</summary>
        public bool InputEnabled => _inputEnabled;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _moveDirection = transform.forward;
        }

        private void OnDisable()
        {
            _moveInput = Vector3.zero;
            _velocity = Vector3.zero;
            _platformDisplacement = Vector3.zero;
            _currentSpeed = 0f;
        }

        /// <summary>
        /// Stores raw 2D movement input (clamped to unit magnitude to normalize diagonals).
        /// </summary>
        /// <param name="input">2D movement vector from the input system.</param>
        public void SetMoveInput(Vector2 input)
        {
            Vector2 clamped = Vector2.ClampMagnitude(input, 1f);
            _moveInput = new Vector3(clamped.x, 0f, clamped.y);
        }

        /// <summary>
        /// Enables or disables player movement input processing.
        /// </summary>
        /// <param name="enabled">True to accept movement input; false to ignore it and decelerate.</param>
        public void SetInputEnabled(bool enabled)
        {
            _inputEnabled = enabled;
            if (!enabled)
            {
                _moveInput = Vector3.zero;
            }
        }

        /// <summary>
        /// Immediately relocates and rotates the player, safely toggling the CharacterController
        /// and clearing residual velocity so loop resets are deterministic.
        /// </summary>
        /// <param name="pos">Target world-space position.</param>
        /// <param name="rot">Target world-space rotation.</param>
        public void TeleportTo(Vector3 pos, Quaternion rot)
        {
            if (_controller == null)
            {
                _controller = GetComponent<CharacterController>();
            }

            if (_controller != null)
            {
                _controller.enabled = false;
            }

            transform.SetPositionAndRotation(pos, rot);
            _velocity = Vector3.zero;
            _platformDisplacement = Vector3.zero;
            _currentSpeed = 0f;
            _moveDirection = rot * Vector3.forward;

            if (_controller != null)
            {
                _controller.enabled = true;
            }
        }

        internal void AddPlatformDisplacement(Vector3 displacement)
        {
            _platformDisplacement += displacement;
        }

        private void Update()
        {
            Vector3 platformDisplacement = _platformDisplacement;
            _platformDisplacement = Vector3.zero;
            if (_controller == null || !_controller.enabled || Time.deltaTime <= 0f)
            {
                return;
            }

            Vector3 clampedInput = Vector3.ClampMagnitude(_moveInput, 1f);
            bool hasInput = _inputEnabled && clampedInput.sqrMagnitude > 0.0001f;

            if (hasInput)
            {
                Vector3 isometricDirection = IsometricRotation * clampedInput;
                _moveDirection = isometricDirection.normalized;

                float targetSpeed = _moveSpeed * clampedInput.magnitude;
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, _acceleration * Time.deltaTime);

                if (_moveDirection.sqrMagnitude > 0.0001f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(_moveDirection, Vector3.up);
                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        _rotationSpeed * Time.deltaTime);
                }
            }
            else
            {
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0f, _acceleration * Time.deltaTime);
            }

            _velocity.x = _moveDirection.x * _currentSpeed;
            _velocity.z = _moveDirection.z * _currentSpeed;

            if (_controller.isGrounded && _velocity.y < 0f)
            {
                _velocity.y = -2f;
            }

            _velocity.y += _gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime + platformDisplacement);
        }
    }
}
