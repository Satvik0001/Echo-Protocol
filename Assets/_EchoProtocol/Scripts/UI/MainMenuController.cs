using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Controls the Main Menu UI: Play, Continue, Level Select, Settings, Quit,
    /// and the flood station title screen.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Title")]
        [SerializeField] private TextMeshProUGUI _titleText;

        [Header("Buttons")]
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _continueButton;
        [SerializeField] private Button _levelSelectButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _quitButton;

        [Header("Panels")]
        [SerializeField] private GameObject _mainPanel;
        [SerializeField] private GameObject _levelSelectPanel;
        [SerializeField] private GameObject _settingsPanel;

        [Header("Level Select")]
        [SerializeField] private Button[] _levelButtons;
        [SerializeField] private Button _levelSelectBackButton;

        private void Awake()
        {
            DesignMenu();
            BindButtons();
            RefreshContinueButton();
            HideLevelSelect();

            if (_settingsPanel != null)
                _settingsPanel.SetActive(false);
        }

        private void Start()
        {
            _playButton?.Select();
            if (GameManager.Instance != null)
                GameManager.Instance.SetState(GameState.MainMenu);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayMenuAudio();
        }

        private void OnDestroy()
        {
            UnbindButtons();
        }

        private void DesignMenu()
        {
            StationPrint.StylePanel(_mainPanel);
            StationPrint.StylePanel(_levelSelectPanel);
            StationPrint.StylePanel(_settingsPanel);
            if (_mainPanel == null || _titleText == null) return;
            var parent = _mainPanel.transform;
            var stock = new GameObject("StationPrint", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            stock.transform.SetParent(parent, false);
            stock.transform.SetAsFirstSibling();
            stock.color = StationPrint.Paper;
            stock.raycastTarget = false;
            StationPrint.Place(stock.rectTransform, 0f, 0f, .62f, 1f);

            _titleText.text = "Echo\nProtocol";
            _titleText.fontStyle = FontStyles.Bold;
            _titleText.alignment = TextAlignmentOptions.MidlineLeft;
            _titleText.color = StationPrint.Ink;
            _titleText.enableAutoSizing = true;
            _titleText.fontSizeMin = 48f;
            _titleText.fontSizeMax = 148f;
            _titleText.lineSpacing = -18f;
            StationPrint.Place(_titleText.rectTransform, .055f, .57f, .60f, .87f);

            var masthead = StationPrint.Label(parent, "StationName", _titleText.font,
                "LOWER REACH  /  FLOOD CONTROL", 24f, StationPrint.Ink);
            masthead.characterSpacing = 3f;
            StationPrint.Place(masthead.rectTransform, .055f, .88f, .60f, .94f);
            var plate = new GameObject("SluiceElevation", typeof(RectTransform)).AddComponent<FloodgatePlate>();
            plate.transform.SetParent(parent, false);
            plate.raycastTarget = false;
            StationPrint.Place(plate.rectTransform, .055f, .22f, .57f, .55f);

            var subtitle = parent.Find("SubtitleText")?.GetComponent<TextMeshProUGUI>();
            if (subtitle != null)
            {
                subtitle.text = "The river is at the doors. The night shift left you a recorder and ten chambers to bring back online.";
                subtitle.color = StationPrint.Ink;
                subtitle.alignment = TextAlignmentOptions.MidlineLeft;
                subtitle.fontSize = 30f;
                StationPrint.Place(subtitle.rectTransform, .055f, .055f, .56f, .21f);
            }
            var shift = StationPrint.Label(parent, "ShiftDesk", _titleText.font, "Night desk", 46f, StationPrint.Paper);
            StationPrint.Place(shift.rectTransform, .68f, .73f, .94f, .83f);
        }

        private void BindButtons()
        {
            if (_playButton != null) _playButton.onClick.AddListener(OnPlayClicked);
            if (_continueButton != null) _continueButton.onClick.AddListener(OnContinueClicked);
            if (_levelSelectButton != null) _levelSelectButton.onClick.AddListener(ShowLevelSelect);
            if (_settingsButton != null) _settingsButton.onClick.AddListener(OnSettingsClicked);
            if (_quitButton != null) _quitButton.onClick.AddListener(OnQuitClicked);
            if (_levelSelectBackButton != null) _levelSelectBackButton.onClick.AddListener(HideLevelSelect);

            if (_levelButtons != null)
            {
                for (int i = 0; i < _levelButtons.Length; i++)
                {
                    if (_levelButtons[i] == null) continue;
                    int buildIndex = i + 1;
                    _levelButtons[i].onClick.AddListener(() => LoadSelectedLevel(buildIndex));
                }
            }
        }

        private void UnbindButtons()
        {
            if (_playButton != null) _playButton.onClick.RemoveListener(OnPlayClicked);
            if (_continueButton != null) _continueButton.onClick.RemoveListener(OnContinueClicked);
            if (_levelSelectButton != null) _levelSelectButton.onClick.RemoveListener(ShowLevelSelect);
            if (_settingsButton != null) _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            if (_quitButton != null) _quitButton.onClick.RemoveListener(OnQuitClicked);
            if (_levelSelectBackButton != null) _levelSelectBackButton.onClick.RemoveListener(HideLevelSelect);

            if (_levelButtons != null)
            {
                for (int i = 0; i < _levelButtons.Length; i++)
                {
                    if (_levelButtons[i] != null)
                        _levelButtons[i].onClick.RemoveAllListeners();
                }
            }
        }

        public void LoadSelectedLevel(int buildIndex)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadLevel(buildIndex);
            }
        }

        public void RefreshContinueButton()
        {
            if (_continueButton != null)
            {
                _continueButton.gameObject.SetActive(SaveManager.HasSaveData());
            }

            float top = .68f;
            foreach (var button in new[] { _playButton, _continueButton, _levelSelectButton, _settingsButton, _quitButton })
            {
                if (button == null || !button.gameObject.activeSelf) continue;
                StationPrint.Place((RectTransform)button.transform, .68f, top - .068f, .94f, top);
                var label = button.GetComponentInChildren<TextMeshProUGUI>();
                if (label != null)
                {
                    label.margin = new Vector4(22f, 0f, 12f, 0f);
                    label.alignment = TextAlignmentOptions.MidlineLeft;
                    if (button == _playButton) label.text = "START SHIFT";
                    if (button == _continueButton) label.text = "RESUME SHIFT";
                }
                top -= .081f;
            }
        }

        public void OnPlayClicked()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadLevel(1);
            }
        }

        public void OnContinueClicked()
        {
            int targetLevel = SaveManager.HasSaveData() ? Mathf.Clamp(SaveManager.CurrentLevel, 1, LevelManager.CampaignLevelCount) : 1;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoadLevel(targetLevel);
            }
        }

        public void ShowLevelSelect()
        {
            if (_levelSelectPanel != null) _levelSelectPanel.SetActive(true);
            if (_mainPanel != null) _mainPanel.SetActive(false);

            if (_levelButtons != null)
            {
                if (_levelButtons.Length > 0) _levelButtons[0]?.Select();
                for (int i = 0; i < _levelButtons.Length; i++)
                {
                    if (_levelButtons[i] == null) continue;
                    int lvl = i + 1;
                    var tmp = _levelButtons[i].GetComponentInChildren<TextMeshProUGUI>();
                    if (tmp != null)
                    {
                        bool done = SaveManager.IsLevelCompleted(lvl);
                        int bestLoops = SaveManager.GetBestLoopCount(lvl);
                        string suffix = done ? $"  [CLEARED - {bestLoops}L]" : "";
                        tmp.text = $"{lvl:00}  {LevelManager.GetCampaignTitle(i).ToUpperInvariant()}{suffix}";
                    }
                }
            }
        }

        public void HideLevelSelect()
        {
            bool returning = _levelSelectPanel != null && _levelSelectPanel.activeInHierarchy;
            if (_levelSelectPanel != null) _levelSelectPanel.SetActive(false);
            if (_mainPanel != null) _mainPanel.SetActive(true);
            if (returning) _levelSelectButton?.Select();
        }

        public void OnSettingsClicked()
        {
            if (_settingsPanel != null) _settingsPanel.SetActive(true);
            if (_mainPanel != null) _mainPanel.SetActive(false);
        }

        public void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
