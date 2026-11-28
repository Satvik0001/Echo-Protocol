using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EchoProtocol
{
    /// <summary>
    /// Controls full-screen temporal reset and level-complete visual overlay effects.
    /// Respects the ReducedVFX accessibility setting.
    /// </summary>
    public class TemporalEffectsController : MonoBehaviour
    {
        [Header("Overlay References")]
        [SerializeField] private Image _overlayImage;
        [SerializeField] private CanvasGroup _overlayCanvasGroup;
        [SerializeField] private RectTransform _pulseTarget;

        [Header("Effect Settings")]
        [SerializeField] private float _resetEffectDuration = 0.5f;
        [SerializeField] private float _levelCompleteDuration = 0.6f;
        [SerializeField] private float _maxPulseScale = 1.04f;

        private Coroutine _activeEffect;

        private void Awake()
        {
            SettingsManager.EnsureLoaded();
            if (_overlayCanvasGroup != null)
            {
                _overlayCanvasGroup.alpha = 0f;
                _overlayCanvasGroup.blocksRaycasts = false;
            }
        }

        public void PlayResetEffect(Action onComplete = null)
        {
            if (_activeEffect != null)
            {
                StopCoroutine(_activeEffect);
            }

            SettingsManager.EnsureLoaded();
            if (SettingsManager.ReducedVFX)
            {
                _activeEffect = StartCoroutine(ReducedResetRoutine(onComplete));
            }
            else
            {
                _activeEffect = StartCoroutine(ResetEffectRoutine(onComplete));
            }
        }

        public void PlayLevelCompleteEffect()
        {
            if (_activeEffect != null)
            {
                StopCoroutine(_activeEffect);
            }

            SettingsManager.EnsureLoaded();
            _activeEffect = StartCoroutine(LevelCompleteRoutine(SettingsManager.ReducedVFX));
        }

        private IEnumerator ResetEffectRoutine(Action onComplete)
        {
            float half = _resetEffectDuration * 0.5f;
            Vector3 baseScale = _pulseTarget != null ? _pulseTarget.localScale : Vector3.one;

            if (_overlayImage != null) _overlayImage.color = UITheme.TemporalCyan;

            // Phase 1: Flash in (Cyan -> Violet) & scale pulse up
            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / Mathf.Max(0.01f, half));

                if (_overlayImage != null)
                    _overlayImage.color = Color.Lerp(UITheme.TemporalCyan, UITheme.EchoViolet, p);

                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(0f, 0.65f, p);

                if (_pulseTarget != null)
                    _pulseTarget.localScale = Vector3.Lerp(baseScale, baseScale * _maxPulseScale, p);

                yield return null;
            }

            onComplete?.Invoke();

            // Phase 2: Fade out & settle scale
            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / Mathf.Max(0.01f, half));

                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(0.65f, 0f, p);

                if (_pulseTarget != null)
                    _pulseTarget.localScale = Vector3.Lerp(baseScale * _maxPulseScale, baseScale, p);

                yield return null;
            }

            if (_overlayCanvasGroup != null) _overlayCanvasGroup.alpha = 0f;
            if (_pulseTarget != null) _pulseTarget.localScale = baseScale;
            _activeEffect = null;
        }

        private IEnumerator ReducedResetRoutine(Action onComplete)
        {
            // Gentle short fade without flash or scale pulse
            if (_overlayImage != null) _overlayImage.color = UITheme.DarkNavy;

            float half = 0.15f;
            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(0f, 0.25f, t / half);
                yield return null;
            }

            onComplete?.Invoke();

            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(0.25f, 0f, t / half);
                yield return null;
            }

            if (_overlayCanvasGroup != null) _overlayCanvasGroup.alpha = 0f;
            _activeEffect = null;
        }

        private IEnumerator LevelCompleteRoutine(bool reducedVFX)
        {
            if (_overlayImage != null) _overlayImage.color = UITheme.SuccessGreen;
            float peakAlpha = reducedVFX ? 0.15f : 0.4f;
            float half = _levelCompleteDuration * 0.5f;

            float t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(0f, peakAlpha, t / Mathf.Max(0.01f, half));
                yield return null;
            }

            t = 0f;
            while (t < half)
            {
                t += Time.unscaledDeltaTime;
                if (_overlayCanvasGroup != null)
                    _overlayCanvasGroup.alpha = Mathf.Lerp(peakAlpha, 0f, t / Mathf.Max(0.01f, half));
                yield return null;
            }

            if (_overlayCanvasGroup != null) _overlayCanvasGroup.alpha = 0f;
            _activeEffect = null;
        }
    }
}
