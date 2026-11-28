using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Renders a horizontal loop progress bar with a moving current-time playhead
    /// and markers for each recorded Echo's replayable interactions or expiry.
    /// </summary>
    public class TimelineVisualization : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private RectTransform _barContainer;
        [SerializeField] private Image _progressFillImage;
        [SerializeField] private RectTransform _currentTimeIndicator;
        [SerializeField] private GameObject _echoMarkerPrefab;

        [Header("System References")]
        [SerializeField] private LoopClock _loopClock;
        [SerializeField] private EchoManager _echoManager;

        [Header("Appearance")]
        [SerializeField] private float _markerSize = 10f;

        private readonly List<RectTransform> _spawnedMarkers = new List<RectTransform>();
        private TimelineRecording _lastRecording;

        private void Awake()
        {
            if (_loopClock == null) _loopClock = FindFirstObjectByType<LoopClock>();
            if (_echoManager == null) _echoManager = FindFirstObjectByType<EchoManager>();
        }

        private void Update()
        {
            UpdateProgress();
            SyncEchoMarkers();
        }

        private void UpdateProgress()
        {
            if (_loopClock == null) return;

            float duration = Mathf.Max(0.01f, _loopClock.LoopDuration);
            float normalized = Mathf.Clamp01(_loopClock.ElapsedTime / duration);

            if (_progressFillImage != null)
            {
                _progressFillImage.fillAmount = normalized;
            }

            if (_currentTimeIndicator != null && _barContainer != null)
            {
                float width = _barContainer.rect.width;
                Vector2 anchored = _currentTimeIndicator.anchoredPosition;
                anchored.x = (normalized - 0.5f) * width;
                _currentTimeIndicator.anchoredPosition = anchored;
            }
        }

        private void SyncEchoMarkers()
        {
            if (_echoManager == null || _barContainer == null) return;

            var recordings = _echoManager.Recordings;
            var latest = recordings.Count > 0 ? recordings[recordings.Count - 1] : null;
            if (latest == _lastRecording) return;

            _lastRecording = latest;
            RebuildEchoMarkers();
        }

        public void RebuildEchoMarkers()
        {
            for (int i = 0; i < _spawnedMarkers.Count; i++)
            {
                if (_spawnedMarkers[i] != null)
                {
                    Destroy(_spawnedMarkers[i].gameObject);
                }
            }
            _spawnedMarkers.Clear();

            if (_echoManager == null || _loopClock == null || _barContainer == null) return;

            float loopDuration = Mathf.Max(0.01f, _loopClock.LoopDuration);
            float barWidth = _barContainer.rect.width;
            IReadOnlyList<TimelineRecording> recordings = _echoManager.Recordings;

            for (int i = 0; i < recordings.Count; i++)
            {
                TimelineRecording rec = recordings[i];
                if (rec == null) continue;

                bool hasMarkers = false;
                for (int j = 0; j < rec.Interactions.Count; j++)
                {
                    float timestamp = rec.Interactions[j].Timestamp;
                    if (timestamp >= EchoManager.EchoLifetime)
                        continue;

                    float normalizedTime = Mathf.Clamp01(timestamp / loopDuration);
                    RectTransform marker = CreateMarker($"EchoMarker_{i + 1}_{j + 1}");
                    marker.anchoredPosition = new Vector2((normalizedTime - 0.5f) * barWidth, 0f);
                    _spawnedMarkers.Add(marker);
                    hasMarkers = true;
                }

                if (!hasMarkers)
                {
                    float normalizedTime = Mathf.Clamp01(EchoManager.EchoLifetime / loopDuration);
                    RectTransform marker = CreateMarker($"EchoMarker_{i + 1}");
                    marker.anchoredPosition = new Vector2((normalizedTime - 0.5f) * barWidth, 0f);
                    _spawnedMarkers.Add(marker);
                }
            }
        }

        private RectTransform CreateMarker(string markerName)
        {
            GameObject go;
            if (_echoMarkerPrefab != null)
            {
                go = Instantiate(_echoMarkerPrefab, _barContainer);
                go.name = markerName;
            }
            else
            {
                go = new GameObject(markerName, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(_barContainer, false);
                Image img = go.GetComponent<Image>();
                img.color = UITheme.EchoViolet;
            }

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(_markerSize, _markerSize);
            return rt;
        }
    }
}
