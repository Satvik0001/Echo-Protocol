using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Controls the Pause Menu overlay, responding to GameManager state transitions
    /// and the Escape key.
    /// </summary>
    public class PauseMenuController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private GameObject _settingsPanel;

        [Header("Buttons")]
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _restartLevelButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;

        [Header("System References")]
        [SerializeField] private TimeLoopManager _timeLoopManager;

        private bool _subscribed;

        private void Awake()
        {
            if (_timeLoopManager == null)
                _timeLoopManager = FindFirstObjectByType<TimeLoopManager>();

            StationPrint.StylePanel(_pausePanel);
            StationPrint.StylePanel(_settingsPanel);
            BindButtons();
            SetPausePanelVisible(false);
            if (_settingsPanel != null) _settingsPanel.SetActive(false);
        }

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void Start()
        {
            TrySubscribe();
        }

        private void TrySubscribe()
        {
            if (_subscribed || GameManager.Instance == null) return;
            GameManager.Instance.OnGameStateChanged += HandleGameStateChanged;
            _subscribed = true;
            // Sync with current state in case we missed the initial transition
            HandleGameStateChanged(GameManager.Instance.CurrentState);
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
            }
            _subscribed = false;
        }

        private void OnDestroy()
        {
            UnbindButtons();
        }

        public bool TryCloseSettingsPanel()
        {
            if (_settingsPanel != null && _settingsPanel.activeSelf)
            {
                var sc = _settingsPanel.GetComponent<SettingsController>();
                if (sc != null) sc.RevertUnsavedChanges();

                _settingsPanel.SetActive(false);
                SetPausePanelVisible(true);
                return true;
            }
            return false;
        }

        private void HandleGameStateChanged(GameState newState)
        {
            bool isPaused = newState == GameState.Paused;
            SetPausePanelVisible(isPaused);

            if (!isPaused && _settingsPanel != null)
            {
                _settingsPanel.SetActive(false);
            }
        }

        private void SetPausePanelVisible(bool visible)
        {
            if (_pausePanel != null)
            {
                _pausePanel.SetActive(visible);
                if (visible) _resumeButton?.Select();
            }
        }

        private void BindButtons()
        {
            if (_resumeButton != null) _resumeButton.onClick.AddListener(OnResumeClicked);
            if (_restartLevelButton != null) _restartLevelButton.onClick.AddListener(OnRestartLevelClicked);
            if (_settingsButton != null) _settingsButton.onClick.AddListener(OnSettingsClicked);
            if (_mainMenuButton != null) _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void UnbindButtons()
        {
            if (_resumeButton != null) _resumeButton.onClick.RemoveListener(OnResumeClicked);
            if (_restartLevelButton != null) _restartLevelButton.onClick.RemoveListener(OnRestartLevelClicked);
            if (_settingsButton != null) _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            if (_mainMenuButton != null) _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        public void OnResumeClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        public void OnRestartLevelClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RestartCurrentLevel();
                return;
            }

            if (_timeLoopManager == null)
                _timeLoopManager = FindFirstObjectByType<TimeLoopManager>();

            if (_timeLoopManager != null)
            {
                _timeLoopManager.RestartLevel();
            }
        }

        public void OnSettingsClicked()
        {
            SetPausePanelVisible(false);
            if (_settingsPanel != null) _settingsPanel.SetActive(true);
        }

        public void OnMainMenuClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMenu();
            }
        }
    }
}
