using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Gameplay HUD controller displaying the loop countdown timer, loop number,
    /// remaining Echo slots, level info, and control hints.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Text References")]
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private TextMeshProUGUI _loopNumberText;
        [SerializeField] private TextMeshProUGUI _echoCountText;
        [SerializeField] private TextMeshProUGUI _levelNameText;
        [SerializeField] private TextMeshProUGUI _objectiveText;

        [Header("Control Hints")]
        [SerializeField] private TextMeshProUGUI _resetHintText;
        [SerializeField] private TextMeshProUGUI _restartHintText;

        [Header("System References")]
        [SerializeField] private LoopClock _loopClock;
        [SerializeField] private TimeLoopManager _timeLoopManager;
        [SerializeField] private EchoManager _echoManager;

        [Header("Timer Warning Settings")]
        [SerializeField] private float _amberThreshold = 5f;
        [SerializeField] private float _redThreshold = 3f;
        [SerializeField] private float _pulseSpeed = 8f;
        [SerializeField] private float _pulseAmplitude = 0.12f;

        private Vector3 _timerBaseScale = Vector3.one;

        private void Awake()
        {
            if (_timerText != null)
            {
                _timerBaseScale = _timerText.rectTransform.localScale;
            }

            ResolveReferences();
            StyleInstruments();
            InitializeStaticLabels();
        }

        private void StyleInstruments()
        {
            // Solid strips behind the instruments keep objectives legible over bright concrete.
            foreach (var label in GetComponentsInChildren<TextMeshProUGUI>(true)) label.color = StationPrint.Paper;
            if (_objectiveText != null)
            {
                _objectiveText.fontSize = 24f;
                _objectiveText.alignment = TextAlignmentOptions.TopRight;
                RectTransform rect = _objectiveText.rectTransform;
                rect.anchorMin = new Vector2(.55f, 1f);
                rect.anchorMax = Vector2.one;
                rect.offsetMin = new Vector2(12f, -124f);
                rect.offsetMax = new Vector2(-30f, -49f);
            }
            var controls = transform.Find("ControlsHintText")?.GetComponent<TextMeshProUGUI>();
            SizeControlHint(_resetHintText, false, 62f);
            SizeControlHint(_restartHintText, false, 33f);
            SizeControlHint(controls, true, 46f);
            foreach (bool top in new[] { true, false })
            {
                var strip = new GameObject(top ? "InstrumentPanel" : "RecorderPanel",
                    typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                strip.transform.SetParent(transform, false);
                strip.transform.SetAsFirstSibling();
                strip.color = StationPrint.Ink;
                strip.raycastTarget = false;
                float edge = top ? 1f : 0f;
                strip.rectTransform.anchorMin = new Vector2(0f, edge);
                strip.rectTransform.anchorMax = new Vector2(1f, edge);
                strip.rectTransform.pivot = new Vector2(.5f, edge);
                strip.rectTransform.sizeDelta = new Vector2(0f, top ? 126f : 84f);
                strip.rectTransform.anchoredPosition = Vector2.zero;
            }
            var timeline = transform.Find("TimelineBar") as RectTransform;
            if (timeline != null)
            {
                timeline.anchorMin = new Vector2(.015f, 0f);
                timeline.anchorMax = new Vector2(.985f, 0f);
                timeline.sizeDelta = new Vector2(0f, 6f);
                timeline.anchoredPosition = new Vector2(0f, 8f);
                var fill = timeline.Find("ProgressFill")?.GetComponent<Image>();
                if (fill != null) fill.color = StationPrint.Amber;
            }
        }

        private static void SizeControlHint(TextMeshProUGUI label, bool right, float centerY)
        {
            if (label == null) return;
            label.fontSize = 24f;
            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(right ? .5f : 0f, 0f);
            rect.anchorMax = new Vector2(right ? 1f : .5f, 0f);
            rect.offsetMin = new Vector2(25f, centerY - 16f);
            rect.offsetMax = new Vector2(-25f, centerY + 16f);
        }

        private void ResolveReferences()
        {
            if (_loopClock == null) _loopClock = FindFirstObjectByType<LoopClock>();
            if (_timeLoopManager == null) _timeLoopManager = FindFirstObjectByType<TimeLoopManager>();
            if (_echoManager == null) _echoManager = FindFirstObjectByType<EchoManager>();
        }

        private void InitializeStaticLabels()
        {
            if (_restartHintText != null)
                _restartHintText.text = "[Backspace] Restart Level";

            if (_levelNameText != null && GameManager.Instance != null)
                _levelNameText.text = GameManager.Instance.CurrentLevelName;
        }

        private void Update()
        {
            UpdateTimer();
            UpdateLoopAndEchoCounters();
        }

        private void UpdateTimer()
        {
            if (_timerText == null) return;

            float remaining = _loopClock != null ? _loopClock.RemainingTime : 15f;
            int minutes = Mathf.FloorToInt(remaining / 60f);
            float seconds = remaining % 60f;
            _timerText.text = $"{minutes:00}:{seconds:00.0}";

            if (remaining <= _redThreshold)
            {
                _timerText.color = UITheme.HazardRed;
                bool isPaused = GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Paused;
                float pulse = isPaused ? 1f : 1f + Mathf.Sin(Time.unscaledTime * _pulseSpeed) * _pulseAmplitude;
                _timerText.rectTransform.localScale = _timerBaseScale * pulse;
            }
            else if (remaining <= _amberThreshold)
            {
                _timerText.color = UITheme.WarningAmber;
                _timerText.rectTransform.localScale = _timerBaseScale;
            }
            else
            {
                _timerText.color = StationPrint.Paper;
                _timerText.rectTransform.localScale = _timerBaseScale;
            }
        }

        private void UpdateLoopAndEchoCounters()
        {
            if (_loopNumberText != null)
            {
                int loopNum = _timeLoopManager != null ? _timeLoopManager.CurrentLoopNumber : 1;
                _loopNumberText.text = $"LOOP {loopNum:00}";
            }

            int remaining = _echoManager != null ? _echoManager.EchoesRemaining : EchoManager.AttemptEchoLimit;
            if (_echoCountText != null)
            {
                _echoCountText.text = $"ECHOES LEFT: {remaining}/{EchoManager.AttemptEchoLimit}";
                _echoCountText.color = remaining > 0 ? StationPrint.Paper : UITheme.WarningAmber;
            }

            if (_resetHintText != null)
            {
                bool replaying = _echoManager != null && _echoManager.ActiveEchoCount > 0 && _loopClock != null;
                _resetHintText.text = replaying
                    ? $"[R] Rewind  |  Echo expiry {Mathf.Max(0f, EchoManager.EchoLifetime - _loopClock.ElapsedTime):0.0}s"
                    : remaining > 0
                    ? $"[R] Rewind / {EchoManager.EchoLifetime:0}s Echo"
                    : "[R] Rewind / No New Echo";
            }
        }

        public System.Collections.IEnumerator ShowTutorial(string[] pages)
        {
            var panel = new GameObject("TutorialCard", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)panel.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = new Vector2(0.23f, 0.33f);
            rect.anchorMax = new Vector2(0.77f, 0.67f);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = StationPrint.Paper;

            var label = new GameObject("Instructions", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            label.rectTransform.SetParent(rect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(36f, 18f);
            label.rectTransform.offsetMax = new Vector2(-36f, -72f);
            label.alignment = TextAlignmentOptions.MidlineLeft;
            label.color = StationPrint.Ink;
            label.enableAutoSizing = true;
            label.fontSizeMax = UITheme.HeaderFontSize;
            label.fontSizeMin = UITheme.SmallFontSize;
            if (_objectiveText != null) label.font = _objectiveText.font;

            var heading = StationPrint.Label(rect, "InstructionHeader", label.font, "OPERATOR'S HANDBOOK", 22f, StationPrint.Enamel);
            heading.rectTransform.anchorMin = new Vector2(0f, 1f);
            heading.rectTransform.anchorMax = Vector2.one;
            heading.rectTransform.offsetMin = new Vector2(36f, -64f);
            heading.rectTransform.offsetMax = new Vector2(-36f, -16f);

            for (int i = 0; i < pages.Length; i++)
            {
                string action = i == pages.Length - 1 ? "Start loop" : "Next";
                label.text = $"{pages[i]}\n\n<size=70%><b>{i + 1}/{pages.Length}    {action}  [Space / Click / A]</b></size>";
                do
                {
                    yield return null;
                } while (Keyboard.current?.spaceKey.wasPressedThisFrame != true
                    && Mouse.current?.leftButton.wasPressedThisFrame != true
                    && Gamepad.current?.buttonSouth.wasPressedThisFrame != true);
            }
            Destroy(panel);
        }

        public void SetLevelInfo(string levelName, string objective)
        {
            if (_levelNameText != null)
                _levelNameText.text = levelName ?? string.Empty;

            if (_objectiveText != null)
                _objectiveText.text = objective ?? string.Empty;
        }
    }
}
