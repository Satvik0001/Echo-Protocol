using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoProtocol
{
    /// <summary>
    /// Bridges Unity's Input System Gameplay action map to player movement, interaction,
    /// and loop/game control events.
    /// </summary>
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Player References")]
        [Tooltip("PlayerController that receives movement input each frame.")]
        [SerializeField] private PlayerController _playerController;

        [Tooltip("PlayerInteraction component triggered when the Interact action is performed.")]
        [SerializeField] private PlayerInteraction _playerInteraction;

        [Header("Input Actions")]
        [Tooltip("InputActionAsset containing the 'Gameplay' action map.")]
        [SerializeField] private InputActionAsset _inputActions;

        /// <summary>Fired when the player presses the ResetTime action (default: R).</summary>
        public event Action OnResetTimePressed;

        /// <summary>Fired when the player presses the RestartLevel action (default: Backspace).</summary>
        public event Action OnRestartLevelPressed;

        /// <summary>Fired when the player presses the Pause action (default: Escape / Start).</summary>
        public event Action OnPausePressed;

        private InputActionMap _gameplayMap;
        private InputAction _moveAction;
        private InputAction _interactAction;
        private InputAction _resetTimeAction;
        private InputAction _restartLevelAction;
        private InputAction _pauseAction;

        private void Awake()
        {
            if (_playerController == null)
            {
                _playerController = GetComponent<PlayerController>();
            }

            if (_playerInteraction == null)
            {
                _playerInteraction = GetComponent<PlayerInteraction>();
            }
        }

        private void OnEnable()
        {
            if (_inputActions == null)
            {
                Debug.LogWarning("[PlayerInputHandler] InputActionAsset is not assigned.", this);
                return;
            }

            _gameplayMap = _inputActions.FindActionMap("Gameplay", throwIfNotFound: false);
            if (_gameplayMap == null)
            {
                Debug.LogWarning("[PlayerInputHandler] 'Gameplay' action map not found in InputActionAsset.", this);
                return;
            }

            _moveAction = _gameplayMap.FindAction("Move", throwIfNotFound: false);
            _interactAction = _gameplayMap.FindAction("Interact", throwIfNotFound: false);
            _resetTimeAction = _gameplayMap.FindAction("ResetTime", throwIfNotFound: false);
            _restartLevelAction = _gameplayMap.FindAction("RestartLevel", throwIfNotFound: false);
            _pauseAction = _gameplayMap.FindAction("Pause", throwIfNotFound: false);

            if (_interactAction != null) _interactAction.performed += HandleInteractPerformed;
            if (_resetTimeAction != null) _resetTimeAction.performed += HandleResetTimePerformed;
            if (_restartLevelAction != null) _restartLevelAction.performed += HandleRestartLevelPerformed;
            if (_pauseAction != null) _pauseAction.performed += HandlePausePerformed;

            _gameplayMap.Enable();
        }

        private void OnDisable()
        {
            if (_interactAction != null) _interactAction.performed -= HandleInteractPerformed;
            if (_resetTimeAction != null) _resetTimeAction.performed -= HandleResetTimePerformed;
            if (_restartLevelAction != null) _restartLevelAction.performed -= HandleRestartLevelPerformed;
            if (_pauseAction != null) _pauseAction.performed -= HandlePausePerformed;

            if (_gameplayMap != null)
            {
                _gameplayMap.Disable();
            }

            _gameplayMap = null;
            _moveAction = null;
            _interactAction = null;
            _resetTimeAction = null;
            _restartLevelAction = null;
            _pauseAction = null;

            if (_playerController != null)
            {
                _playerController.SetMoveInput(Vector2.zero);
            }
        }

        private void Update()
        {
            if (_playerController == null)
            {
                return;
            }

            // Zero out movement when not in Gameplay state
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay)
            {
                _playerController.SetMoveInput(Vector2.zero);
                return;
            }

            Vector2 moveInput = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            _playerController.SetMoveInput(moveInput);
        }

        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay) return;

            if (_playerInteraction != null)
            {
                _playerInteraction.TryInteract();
            }
        }

        private void HandleResetTimePerformed(InputAction.CallbackContext context)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay) return;

            OnResetTimePressed?.Invoke();
        }

        private void HandleRestartLevelPerformed(InputAction.CallbackContext context)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay) return;

            OnRestartLevelPressed?.Invoke();
        }

        private void HandlePausePerformed(InputAction.CallbackContext context)
        {
            OnPausePressed?.Invoke();
        }
    }
}
