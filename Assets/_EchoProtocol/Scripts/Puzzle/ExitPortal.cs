using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Exit portal that triggers level completion when all activation conditions are met
    /// and the current player enters its trigger zone. Ignores Echoes.
    /// Can only trigger once per level attempt (not per loop).
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ExitPortal : ResettableObject, IActivationSource
    {
        // ── IActivationSource (portal readiness) ─────────────────────────────
        public event Action<bool> OnActivationChanged;
        public bool IsActive => _isPortalReady;

        // ── Events ───────────────────────────────────────────────────────────
        /// <summary>Fired when the player successfully enters the activated portal.</summary>
        public event Action OnLevelComplete;

        // ── Serialized ───────────────────────────────────────────────────────
        [Header("Exit Portal — Activation Sources")]
        [Tooltip("MonoBehaviours implementing IActivationSource. ALL must be active for the portal to open.")]
        [SerializeField] private List<MonoBehaviour> _activationSources = new List<MonoBehaviour>();

        [Header("Exit Portal — Visuals")]
        [Tooltip("Material when the portal is ready (all conditions met).")]
        [SerializeField] private Material _activeMaterial;

        [Tooltip("Material when the portal is locked.")]
        [SerializeField] private Material _inactiveMaterial;

        [Tooltip("MeshRenderer for the portal. Auto-detected if null.")]
        [SerializeField] private MeshRenderer _meshRenderer;

        [Header("Exit Portal — Detection")]
        [Tooltip("Tag that identifies the player (not echoes).")]
        [SerializeField] private string _playerTag = "Player";

        // ── State ────────────────────────────────────────────────────────────
        private readonly List<IActivationSource> _sources = new List<IActivationSource>();
        private bool _isPortalReady;
        private bool _hasTriggered;

        /// <summary>True if the portal has already triggered level completion this attempt.</summary>
        public bool HasTriggered => _hasTriggered;

        // ── Unity Events ─────────────────────────────────────────────────────
        protected override void OnEnable()
        {
            base.OnEnable();
            if (_meshRenderer == null) _meshRenderer = GetComponentInChildren<MeshRenderer>();

            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            SubscribeSources();
            EvaluateReadiness();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            UnsubscribeSources();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hasTriggered) return;
            if (!_isPortalReady) return;
            if (!other.CompareTag(_playerTag)) return;

            // Verify it's actually the player, not an echo
            if (other.GetComponent<EchoReplayController>() != null) return;

            _hasTriggered = true;

            var tlm = FindAnyObjectByType<TimeLoopManager>();
            if (tlm != null) tlm.CompleteLevelInternal();

            SaveCompletionProgress(tlm);

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayLevelComplete();

            var vfx = FindAnyObjectByType<TemporalEffectsController>();
            if (vfx != null)
                vfx.PlayLevelCompleteEffect();

            OnLevelComplete?.Invoke();

            // Notify GameManager — LevelCompleteController subscribes to OnGameStateChanged
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CompleteLevel();
            }
            else
            {
                // Fallback when GameManager is absent (standalone testing)
                var lcc = FindAnyObjectByType<LevelCompleteController>();
                if (lcc != null) lcc.ShowCompletionStats();
            }
        }

        private static void SaveCompletionProgress(TimeLoopManager tlm)
        {
            int levelNum = 1;
            var init = FindAnyObjectByType<LevelInitializer>();
            if (init != null && init.LevelConfig != null)
            {
                levelNum = init.LevelConfig.LevelNumber;
            }
            else if (LevelManager.Instance != null && LevelManager.Instance.CurrentLevelIndex >= 0)
            {
                levelNum = LevelManager.Instance.CurrentLevelIndex + 1;
            }
            else
            {
                int buildIdx = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
                if (buildIdx > 0) levelNum = buildIdx;
            }

            int loops = tlm != null ? Mathf.Max(1, tlm.CurrentLoopNumber) : 1;
            var echoMgr = FindAnyObjectByType<EchoManager>();
            int echoes = echoMgr != null ? echoMgr.EchoesCreated : 0;
            float totalTime = tlm != null ? tlm.TotalLevelTime : 0f;

            SaveManager.SaveProgress(levelNum, loops, echoes, totalTime);
        }

        // ── IResettable ──────────────────────────────────────────────────────
        public override void ResetToInitialState()
        {
            base.ResetToInitialState();
            // Note: hasTriggered is NOT reset on loop reset — only on level restart
            EvaluateReadiness();
        }

        /// <summary>
        /// Called by TimeLoopManager.RestartLevel to fully reset the portal
        /// including the hasTriggered flag.
        /// </summary>
        public void FullReset()
        {
            _hasTriggered = false;
            ResetToInitialState();
        }

        // ── Source Subscription ──────────────────────────────────────────────
        private void SubscribeSources()
        {
            _sources.Clear();
            foreach (var mb in _activationSources)
            {
                if (mb == null) continue;
                if (mb is IActivationSource src)
                {
                    _sources.Add(src);
                    src.OnActivationChanged += OnSourceChanged;
                }
            }
        }

        private void UnsubscribeSources()
        {
            foreach (var src in _sources)
                src.OnActivationChanged -= OnSourceChanged;
            _sources.Clear();
        }

        private void OnSourceChanged(bool _) => EvaluateReadiness();

        private void EvaluateReadiness()
        {
            bool allActive;
            if (_sources.Count == 0)
            {
                // No sources means portal is always ready (for testing)
                allActive = true;
            }
            else
            {
                allActive = true;
                foreach (var s in _sources)
                {
                    if (!s.IsActive)
                    {
                        allActive = false;
                        break;
                    }
                }
            }

            if (_isPortalReady != allActive)
            {
                _isPortalReady = allActive;
                ApplyVisual();
                OnActivationChanged?.Invoke(_isPortalReady);
            }
        }

        private void ApplyVisual()
        {
            if (_meshRenderer == null) return;
            var mat = _isPortalReady ? _activeMaterial : _inactiveMaterial;
            if (mat != null) _meshRenderer.material = mat;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = _isPortalReady ? Color.green : Color.gray;
            Gizmos.DrawWireSphere(transform.position, 1f);
        }
    }
}
