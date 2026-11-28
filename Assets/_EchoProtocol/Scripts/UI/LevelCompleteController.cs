using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Displays the Level Complete summary panel with stats and fade-in animation.
    /// </summary>
    public class LevelCompleteController : MonoBehaviour
    {
        [Header("Panel & Animation")]
        [SerializeField] private GameObject _panel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private float _fadeDuration = 0.4f;

        [Header("Stat Texts")]
        [SerializeField] private TextMeshProUGUI _levelNameText;
        [SerializeField] private TextMeshProUGUI _loopsUsedText;
        [SerializeField] private TextMeshProUGUI _echoesCreatedText;
        [SerializeField] private TextMeshProUGUI _totalTimeText;

        [Header("Buttons")]
        [SerializeField] private Button _replayButton;
        [SerializeField] private Button _nextLevelButton;
        [SerializeField] private Button _mainMenuButton;

        [Header("System References")]
        [SerializeField] private TimeLoopManager _timeLoopManager;
        [SerializeField] private EchoManager _echoManager;

        private Coroutine _fadeCoroutine;
        private bool _subscribed;

        // M. Vale's shift recorder, recovered in campaign order at the chamber exits.
        private static readonly string[] ShiftRecordings =
        {
            "I put the recorder in the dry locker. If you're hearing me, the intake door still works.",
            "The second lamp needs a body on the plate. I left my boots there. Turns out it wants the rest of me too.",
            "When the relay clicks, count from the click. The clock on the wall stopped at quarter past.",
            "Security sealed the wet side with two fitters still down there. I can hear them knocking on the pipe.",
            "I sent the ferry back empty. There's a chalk cross on the rail where you can hear the knocking best.",
            "Three knocks from the east wall. I gave them three back. First thing tonight that's gone to plan.",
            "Override's through. The fitters have the hatch open about a hand's width. They need the headwater down.",
            "Their coats are on the far landing. I watched both of them wring the river out of their sleeves.",
            "Only the outfall left. Five handles and one pair of hands. I'm leaving the reels threaded for you.",
            "Day shift found both fitters asleep on the office floor. The gauge is below the red line. You can stop the tape."
        };

        private void Awake()
        {
            if (_timeLoopManager == null) _timeLoopManager = FindFirstObjectByType<TimeLoopManager>();
            if (_echoManager == null) _echoManager = FindFirstObjectByType<EchoManager>();

            StationPrint.StylePanel(_panel);
            BindButtons();
            HideImmediate();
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
            if (GameManager.Instance.CurrentState == GameState.LevelComplete)
            {
                ShowCompletionStats();
            }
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

        private void HandleGameStateChanged(GameState newState)
        {
            if (newState == GameState.LevelComplete)
            {
                ShowCompletionStats();
            }
            else
            {
                HideImmediate();
            }
        }

        public void ShowCompletionStats()
        {
            if (_panel != null && _panel.activeSelf)
                return;

            var init = FindFirstObjectByType<LevelInitializer>();
            string levelName = init != null && init.LevelConfig != null && !string.IsNullOrEmpty(init.LevelConfig.LevelName)
                ? init.LevelConfig.LevelName
                : (GameManager.Instance != null ? GameManager.Instance.CurrentLevelName : "Level");
            int loops = _timeLoopManager != null ? _timeLoopManager.CurrentLoopNumber : 1;
            int echoes = _echoManager != null ? _echoManager.EchoesCreated : 0;
            float totalTime = _timeLoopManager != null ? _timeLoopManager.TotalLevelTime : 0f;

            ShowCompletionStats(levelName, loops, echoes, totalTime);
        }

        private string GetNextCampaignScene()
        {
            int index = LevelManager.GetCampaignLevelIndex(gameObject.scene.name);
            return index >= 0 && index + 1 < LevelManager.CampaignLevelCount
                ? LevelManager.GetCampaignSceneName(index + 1)
                : null;
        }

        private void UpdateNextButtonLabel()
        {
            if (_nextLevelButton == null) return;

            var label = _nextLevelButton.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null)
            {
                label.text = GetNextCampaignScene() != null ? "NEXT LEVEL" : "END SHIFT";
            }
        }

        public void ShowCompletionStats(string levelName, int loopsUsed, int echoesCreated, float totalTime)
        {
            UpdateNextButtonLabel();
            if (_levelNameText != null)
            {
                int chamber = LevelManager.GetCampaignLevelIndex(gameObject.scene.name) + 1;
                _levelNameText.text = levelName ?? string.Empty;
                if (chamber >= 1 && chamber <= ShiftRecordings.Length)
                {
                    var heading = _panel != null ? _panel.transform.Find("HeaderText")?.GetComponent<TextMeshProUGUI>() : null;
                    if (heading != null)
                    {
                        heading.text = $"SHIFT RECORD  /  {chamber:00}";
                        heading.color = StationPrint.Amber;
                    }
                    _levelNameText.rectTransform.sizeDelta = new Vector2(840f, 105f);
                    _levelNameText.rectTransform.anchoredPosition = new Vector2(0f, 144f);
                    _levelNameText.fontSize = 22f;
                    _levelNameText.text = $"<b>{levelName}  /  M. Vale</b>\n{ShiftRecordings[chamber - 1]}";
                }
            }

            if (_loopsUsedText != null)
            {
                _loopsUsedText.rectTransform.anchoredPosition = new Vector2(0f, 66f);
                _loopsUsedText.text = $"Loops Used: {loopsUsed}";
            }

            if (_echoesCreatedText != null)
            {
                _echoesCreatedText.rectTransform.anchoredPosition = new Vector2(0f, 24f);
                _echoesCreatedText.text = $"Echoes Created: {echoesCreated}";
            }

            if (_totalTimeText != null)
            {
                int minutes = Mathf.FloorToInt(totalTime / 60f);
                float seconds = totalTime % 60f;
                _totalTimeText.rectTransform.anchoredPosition = new Vector2(0f, -18f);
                _totalTimeText.text = $"Total Time: {minutes:00}:{seconds:00.0}";
            }

            if (_panel != null) _panel.SetActive(true);
            _nextLevelButton?.Select();

            if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
            _fadeCoroutine = StartCoroutine(FadeInRoutine());
        }

        private void HideImmediate()
        {
            if (_fadeCoroutine != null)
            {
                StopCoroutine(_fadeCoroutine);
                _fadeCoroutine = null;
            }

            if (_canvasGroup != null) _canvasGroup.alpha = 0f;
            if (_panel != null) _panel.SetActive(false);
        }

        private IEnumerator FadeInRoutine()
        {
            if (_canvasGroup == null) yield break;

            _canvasGroup.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < _fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                _canvasGroup.alpha = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, _fadeDuration));
                yield return null;
            }
            _canvasGroup.alpha = 1f;
        }

        private void BindButtons()
        {
            if (_replayButton != null) _replayButton.onClick.AddListener(OnReplayClicked);
            if (_nextLevelButton != null) _nextLevelButton.onClick.AddListener(OnNextLevelClicked);
            if (_mainMenuButton != null) _mainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void UnbindButtons()
        {
            if (_replayButton != null) _replayButton.onClick.RemoveListener(OnReplayClicked);
            if (_nextLevelButton != null) _nextLevelButton.onClick.RemoveListener(OnNextLevelClicked);
            if (_mainMenuButton != null) _mainMenuButton.onClick.RemoveListener(OnMainMenuClicked);
        }

        public void OnReplayClicked()
        {
            HideImmediate();
            if (_timeLoopManager == null) _timeLoopManager = FindFirstObjectByType<TimeLoopManager>();
            if (_timeLoopManager != null)
            {
                _timeLoopManager.RestartLevel();
                var portals = FindObjectsByType<ExitPortal>(FindObjectsSortMode.None);
                foreach (var portal in portals) portal.FullReset();
            }
            if (GameManager.Instance != null) GameManager.Instance.SetState(GameState.Gameplay);
        }

        public void OnNextLevelClicked()
        {
            HideImmediate();
            string nextScene = GetNextCampaignScene();
            if (GameManager.Instance != null)
            {
                if (nextScene != null)
                {
                    GameManager.Instance.LoadLevel(nextScene);
                }
                else
                {
                    GameManager.Instance.ReturnToMenu();
                }
            }
        }

        public void OnMainMenuClicked()
        {
            HideImmediate();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMenu();
            }
        }
    }
}
