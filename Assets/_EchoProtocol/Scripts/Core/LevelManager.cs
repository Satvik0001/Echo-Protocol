using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EchoProtocol
{
    /// <summary>
    /// Manages level loading, progression, and scene transitions.
    /// Works with <see cref="LevelConfiguration"/> ScriptableObjects and
    /// <see cref="GameManager"/> for state management.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        /// <summary>Active singleton instance if present.</summary>
        public static LevelManager Instance { get; private set; }

        private static readonly (string Scene, string Title)[] CampaignLevels =
        {
            ("Level_01_FirstEcho", "First Echo"),
            ("Level_02_TwoOfMe", "Two of Me"),
            ("Level_03_PerfectTiming", "Perfect Timing"),
            ("Level_04_SecurityBreach", "Security Breach"),
            ("Level_05_TheParadox", "The Paradox"),
            ("Level_06_RelayRun", "Relay Run"),
            ("Level_07_RemoteOverride", "Remote Override"),
            ("Level_08_CrossCurrent", "Cross Current"),
            ("Level_09_PhaseLock", "Phase Lock"),
            ("Level_10_Convergence", "Convergence")
        };

        public static int CampaignLevelCount => CampaignLevels.Length;

        public static string GetCampaignSceneName(int index) => CampaignLevels[index].Scene;

        public static string GetCampaignTitle(int index) => CampaignLevels[index].Title;

        public static int GetCampaignLevelIndex(string sceneName) =>
            Array.FindIndex(CampaignLevels, level => level.Scene == sceneName);

        [Header("Level Configuration")]
        [Tooltip("Scene name of the main menu.")]
        [SerializeField] private string _mainMenuSceneName = "MainMenu";

        [Tooltip("Current level's configuration asset. Set per-scene or auto-found.")]
        [SerializeField] private LevelConfiguration _currentLevelConfig;

        // ── State ────────────────────────────────────────────────────────────
        private int _currentLevelIndex = -1;

        // ── Events ───────────────────────────────────────────────────────────
        /// <summary>Fired after a level scene finishes loading. Parameter is the level index (0-based).</summary>
        public event Action<int> OnLevelLoaded;

        // ── Public API ───────────────────────────────────────────────────────

        /// <summary>0-based index of the current level.</summary>
        public int CurrentLevelIndex => _currentLevelIndex;

        /// <summary>Total number of configured levels.</summary>
        public int LevelCount => CampaignLevelCount;

        /// <summary>Current level's configuration ScriptableObject.</summary>
        public LevelConfiguration CurrentLevelConfig => _currentLevelConfig;

        /// <summary>True if there is a next level after the current one.</summary>
        public bool HasNextLevel => _currentLevelIndex >= 0 && _currentLevelIndex < LevelCount - 1;

        /// <summary>
        /// Loads a level by its 0-based index.
        /// </summary>
        public void LoadLevel(int index)
        {
            if (index < 0 || index >= LevelCount)
            {
                Debug.LogWarning($"[LevelManager] Level index {index} is out of range (0-{LevelCount - 1}).");
                return;
            }

            _currentLevelIndex = index;
            string sceneName = GetCampaignSceneName(index);

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogWarning($"[LevelManager] Scene '{sceneName}' is not in Build Settings.");
                return;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadLevel(sceneName);
            }
            else
            {
                SceneManager.LoadScene(sceneName);
            }
        }

        /// <summary>
        /// Loads the next level in sequence if available.
        /// </summary>
        public void LoadNextLevel()
        {
            if (HasNextLevel)
            {
                LoadLevel(_currentLevelIndex + 1);
            }
            else
            {
                Debug.Log("[LevelManager] No more levels. Returning to menu.");
                ReturnToMainMenu();
            }
        }

        /// <summary>
        /// Reloads the current level scene.
        /// </summary>
        public void ReloadCurrentLevel()
        {
            if (_currentLevelIndex >= 0 && _currentLevelIndex < LevelCount)
            {
                LoadLevel(_currentLevelIndex);
            }
        }

        /// <summary>
        /// Returns to the main menu scene.
        /// </summary>
        public void ReturnToMainMenu()
        {
            _currentLevelIndex = -1;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMenu();
            }
            else if (Application.CanStreamedLevelBeLoaded(_mainMenuSceneName))
            {
                SceneManager.LoadScene(_mainMenuSceneName);
            }
        }

        /// <summary>
        /// Returns the scene name for a given level index.
        /// </summary>
        public string GetLevelSceneName(int index)
        {
            if (index < 0 || index >= LevelCount)
                return null;
            return GetCampaignSceneName(index);
        }

        // ── Unity Events ─────────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            if (Application.isPlaying)
            {
                if (transform.parent != null)
                    transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += HandleSceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleSceneLoaded;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            // Auto-detect LevelConfiguration holder in loaded scene
            var initializer = FindAnyObjectByType<LevelInitializer>();
            _currentLevelConfig = initializer != null ? initializer.LevelConfig : null;

            _currentLevelIndex = GetCampaignLevelIndex(scene.name);

            if (_currentLevelIndex >= 0)
            {
                OnLevelLoaded?.Invoke(_currentLevelIndex);
            }
        }
    }
}
