using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoProtocol
{
    /// <summary>
    /// Persistent singleton managing the top-level <see cref="GameState"/> state machine,
    /// pause/resume timing, and asynchronous level loading transitions.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class GameManager : MonoBehaviour
    {
        /// <summary>Active singleton instance of the GameManager.</summary>
        public static GameManager Instance { get; private set; }

        [Header("References")]
        [Tooltip("Reference to the current level's TimeLoopManager. Auto-resolved on scene load if unset.")]
        [SerializeField] private TimeLoopManager _timeLoopManager;

        [Header("State Configuration")]
        [Tooltip("Initial state assigned when the GameManager awakes.")]
        [SerializeField] private GameState _initialState = GameState.MainMenu;

        private GameState _currentState = GameState.MainMenu;
        private AsyncOperation _pendingLoadOperation;

        /// <summary>Fired whenever <see cref="CurrentState"/> changes.</summary>
        public event Action<GameState> OnGameStateChanged;

        /// <summary>Current top-level game state.</summary>
        public GameState CurrentState => _currentState;

        /// <summary>Build index of the most recently requested level.</summary>
        public int CurrentLevelIndex { get; private set; }

        /// <summary>Name of the currently active Unity scene.</summary>
        public string CurrentLevelName => SceneManager.GetActiveScene().name;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            _currentState = _initialState;
            CurrentLevelIndex = SceneManager.GetActiveScene().buildIndex;

            if (Application.isPlaying)
            {
                if (transform.parent != null)
                {
                    transform.SetParent(null);
                }
                DontDestroyOnLoad(gameObject);
                SettingsManager.ApplyDisplaySettings();
            }
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
            ClearPendingLoadOperation();
        }

        private void OnDestroy()
        {
            ClearPendingLoadOperation();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Transitions <see cref="CurrentState"/> to <paramref name="newState"/> and notifies listeners.
        /// </summary>
        /// <param name="newState">Target state to enter.</param>
        public void ChangeState(GameState newState)
        {
            if (_currentState == newState)
                return;

            _currentState = newState;
            OnGameStateChanged?.Invoke(_currentState);
        }

        /// <summary>
        /// Compatibility wrapper for UI callers that also ensures <see cref="Time.timeScale"/> matches pause state.
        /// </summary>
        /// <param name="newState">Target state to enter.</param>
        public void SetState(GameState newState)
        {
            Time.timeScale = newState == GameState.Paused ? 0f : 1f;
            ChangeState(newState);
        }

        /// <summary>
        /// Pauses gameplay when in the <see cref="GameState.Gameplay"/> state.
        /// </summary>
        public void PauseGame()
        {
            if (_currentState != GameState.Gameplay)
                return;

            Time.timeScale = 0f;
            ChangeState(GameState.Paused);
        }

        /// <summary>
        /// Resumes gameplay when in the <see cref="GameState.Paused"/> state.
        /// </summary>
        public void ResumeGame()
        {
            if (_currentState != GameState.Paused)
                return;

            Time.timeScale = 1f;
            ChangeState(GameState.Gameplay);
        }

        /// <summary>
        /// Asynchronously loads a level by build index and transitions to <see cref="GameState.Gameplay"/> on completion.
        /// </summary>
        /// <param name="index">Scene build index to load.</param>
        public void LoadLevel(int index)
        {
            CurrentLevelIndex = index;
            Time.timeScale = 1f;
            ChangeState(GameState.Loading);

            if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogWarning($"[GameManager] Scene build index {index} is out of range ({SceneManager.sceneCountInBuildSettings} scenes in build settings).");
                return;
            }

            BeginAsyncSceneLoad(SceneManager.LoadSceneAsync(index), $"index {index}");
        }

        /// <summary>
        /// Asynchronously loads a level by scene name and transitions to <see cref="GameState.Gameplay"/> on completion.
        /// </summary>
        /// <param name="sceneName">Name or path of the scene to load.</param>
        public void LoadLevel(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("[GameManager] Cannot load a null or empty scene name.");
                return;
            }

            Time.timeScale = 1f;
            ChangeState(GameState.Loading);

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"[GameManager] Scene '{sceneName}' cannot be loaded. Check Build Settings.");
                return;
            }

            BeginAsyncSceneLoad(SceneManager.LoadSceneAsync(sceneName), $"'{sceneName}'");
        }

        /// <summary>
        /// Restores time scale, transitions to <see cref="GameState.MainMenu"/>, and loads scene build index 0.
        /// </summary>
        public void ReturnToMenu()
        {
            ClearPendingLoadOperation();
            Time.timeScale = 1f;
            ChangeState(GameState.MainMenu);

            if (SceneManager.sceneCountInBuildSettings > 0)
            {
                SceneManager.LoadScene(0);
            }
            else
            {
                Debug.LogWarning("[GameManager] Cannot return to menu: no scenes configured in Build Settings.");
            }
        }

        /// <summary>
        /// Transitions the game state to <see cref="GameState.LevelComplete"/>.
        /// </summary>
        public void CompleteLevel()
        {
            Time.timeScale = 1f;
            ChangeState(GameState.LevelComplete);
        }

        /// <summary>
        /// Restarts the active level via <see cref="TimeLoopManager.RestartLevel"/> and enters <see cref="GameState.Gameplay"/>.
        /// </summary>
        public void RestartCurrentLevel()
        {
            Time.timeScale = 1f;

            if (_timeLoopManager == null)
                _timeLoopManager = FindAnyObjectByType<TimeLoopManager>();

            if (_timeLoopManager != null)
            {
                _timeLoopManager.RestartLevel();
            }
            else
            {
                Debug.LogWarning("[GameManager] RestartCurrentLevel called, but no TimeLoopManager was found.");
            }

            ChangeState(GameState.Gameplay);
        }

        private void BeginAsyncSceneLoad(AsyncOperation asyncOp, string label)
        {
            ClearPendingLoadOperation();

            if (asyncOp == null)
            {
                Debug.LogWarning($"[GameManager] LoadSceneAsync({label}) returned null.");
                return;
            }

            _pendingLoadOperation = asyncOp;
            _pendingLoadOperation.completed += HandleLevelLoadCompleted;
        }

        private void HandleLevelLoadCompleted(AsyncOperation op)
        {
            if (op != null)
                op.completed -= HandleLevelLoadCompleted;

            if (_pendingLoadOperation == op)
                _pendingLoadOperation = null;

            _timeLoopManager = FindAnyObjectByType<TimeLoopManager>();
            ChangeState(GameState.Gameplay);
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.buildIndex >= 0)
                CurrentLevelIndex = scene.buildIndex;
            _timeLoopManager = FindAnyObjectByType<TimeLoopManager>();
        }

        private void ClearPendingLoadOperation()
        {
            if (_pendingLoadOperation != null)
            {
                _pendingLoadOperation.completed -= HandleLevelLoadCompleted;
                _pendingLoadOperation = null;
            }
        }
    }
}
