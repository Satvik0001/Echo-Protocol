using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Drives Animator parameters from <see cref="PlayerController"/> state.
    /// Silently does nothing when no Animator or AnimatorController is present (safe for prototype setups).
    /// </summary>
    public class PlayerAnimationController : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("PlayerController providing movement state and speed values.")]
        [SerializeField] private PlayerController _playerController;

        private Animator _animator;

        private static readonly int MoveStateHash = Animator.StringToHash("MoveState");
        private static readonly int SpeedHash = Animator.StringToHash("Speed");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            if (_animator == null)
            {
                _animator = GetComponentInChildren<Animator>();
            }

            if (_playerController == null)
            {
                _playerController = GetComponent<PlayerController>();
            }
        }

        private void Update()
        {
            if (_animator == null || !_animator.isActiveAndEnabled || _animator.runtimeAnimatorController == null || _playerController == null)
            {
                return;
            }

            _animator.SetFloat(MoveStateHash, _playerController.MoveState);
            _animator.SetFloat(SpeedHash, _playerController.CurrentSpeed);
        }
    }
}
