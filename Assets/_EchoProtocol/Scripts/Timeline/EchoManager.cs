using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Retains recordings for the current level attempt and owns the live Echoes for each loop.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public class EchoManager : MonoBehaviour
    {
        public const int AttemptEchoLimit = 5;
        public const float EchoLifetime = 6f;

        [Header("Prefabs & References")]
        [Tooltip("Prefab instantiated for each stored Echo recording at the start of a loop.")]
        [SerializeField] private GameObject _echoPrefab;

        [Tooltip("Authoritative LoopClock controlling when Echoes replay and expire. Auto-resolved if unassigned.")]
        [SerializeField] private LoopClock _loopClock;

        private readonly List<EchoReplayController> _activeEchoes = new();
        private readonly List<TimelineRecording> _recordings = new();
        private EchoTapeEnd _tapeEnd;

        /// <summary>Fired whenever the number of live Echoes changes.</summary>
        public event Action<int> OnEchoCountChanged;

        public int EchoCount => _activeEchoes.Count;
        public int ActiveEchoCount => _activeEchoes.Count;
        public int EchoesCreated { get; private set; }
        public int EchoesRemaining => AttemptEchoLimit - _recordings.Count;

        /// <summary>Unexpired recordings available to replay on rewind.</summary>
        public IReadOnlyList<TimelineRecording> Recordings => _recordings;

        private void Awake()
        {
            if (_loopClock == null)
                _loopClock = FindAnyObjectByType<LoopClock>();
        }

        private void Update()
        {
            if (_loopClock != null && _loopClock.IsRunning)
                FlushAllEchoInteractions();
        }

        /// <summary>Stores a finalized recording if the attempt has an available Echo slot.</summary>
        public void StoreRecording(TimelineRecording recording)
        {
            if (EchoesRemaining == 0 || recording == null || !recording.IsFinalized || recording.Frames.Count == 0)
                return;

            if (_echoPrefab == null)
            {
                Debug.LogWarning("[EchoManager] Echo prefab is not assigned; cannot store Echo.");
                return;
            }

            _recordings.Add(recording);
            EchoesCreated++;
        }

        /// <summary>Catches up playback to the clock, including the final tick on natural loop expiry.</summary>
        public void FlushAllEchoInteractions()
        {
            if (_activeEchoes.Count == 0 || _loopClock == null)
                return;

            float elapsed = _loopClock.ElapsedTime;
            foreach (EchoReplayController echo in _activeEchoes)
            {
                if (echo != null)
                    echo.AdvancePlayback(elapsed);
            }

            if (elapsed >= EchoLifetime)
            {
                _recordings.Clear();
                if (Application.isPlaying && _loopClock.IsRunning)
                    _tapeEnd = EchoTapeEnd.Capture(_activeEchoes, transform, _loopClock);
                DestroyLiveEchoes();
            }
        }

        /// <summary>Starts replay for all the attempt's recordings at the start of a new loop.</summary>
        public void SpawnRecordedEchoes()
        {
            if (_echoPrefab == null || _activeEchoes.Count > 0 || _recordings.Count == 0)
                return;

            for (int i = 0; i < _recordings.Count; i++)
            {
                int echoNumber = i + 1;
                GameObject echoObj = Instantiate(_echoPrefab, transform);
                echoObj.name = $"Echo_{echoNumber}";

                EchoReplayController controller = echoObj.GetComponent<EchoReplayController>();
                if (controller == null)
                    controller = echoObj.AddComponent<EchoReplayController>();

                controller.Initialize(_recordings[i]);
                _activeEchoes.Add(controller);
                UpdateEchoNumberLabel(echoObj, echoNumber);
            }

            OnEchoCountChanged?.Invoke(_activeEchoes.Count);
        }

        /// <summary>Removes this loop's Echo instances, preserving recordings for the next loop.</summary>
        public void RemoveLiveEchoes()
        {
            if (_tapeEnd != null)
            {
                _tapeEnd.gameObject.SetActive(false);
                Destroy(_tapeEnd.gameObject);
                _tapeEnd = null;
            }
            DestroyLiveEchoes();
        }

        private void DestroyLiveEchoes()
        {
            if (_activeEchoes.Count == 0)
                return;

            foreach (EchoReplayController echo in _activeEchoes)
            {
                if (echo == null)
                    continue;

                // Unity does not send trigger exit when a collider is disabled or destroyed.
                echo.gameObject.SetActive(false);
                if (Application.isPlaying)
                    Destroy(echo.gameObject);
                else
                    DestroyImmediate(echo.gameObject);
            }

            _activeEchoes.Clear();
            foreach (PressurePlate plate in FindObjectsByType<PressurePlate>(FindObjectsSortMode.None))
                plate.RemoveStaleOccupants();

            OnEchoCountChanged?.Invoke(0);
        }

        /// <summary>Starts a fresh level attempt by resetting the budget and removing all Echoes.</summary>
        public void ClearAllEchoes()
        {
            EchoesCreated = 0;
            _recordings.Clear();
            RemoveLiveEchoes();
        }

        private static void UpdateEchoNumberLabel(GameObject echoObj, int echoNumber)
        {
            if (echoObj == null) return;

            Transform labelTransform = echoObj.transform.Find("EchoNumber");
            if (labelTransform != null)
            {
                TMP_Text label = labelTransform.GetComponent<TMP_Text>();
                if (label != null)
                {
                    label.text = $"#{echoNumber}";
                    return;
                }
            }

            TMP_Text[] childTexts = echoObj.GetComponentsInChildren<TMP_Text>(true);
            for (int i = 0; i < childTexts.Length; i++)
            {
                if (childTexts[i] != null && childTexts[i].gameObject.name == "EchoNumber")
                {
                    childTexts[i].text = $"#{echoNumber}";
                    return;
                }
            }
        }
    }
}
