using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>Moves a visual linkage between its authored resting pose and its engaged stop.</summary>
    [Serializable]
    internal sealed class ActuatorStroke
    {
        [Header("Moving linkage")]
        [Tooltip("Visual transform that moves when the mechanism engages.")]
        [SerializeField] private Transform _part;
        [Tooltip("Translation at full travel, in the parent's local coordinates.")]
        [SerializeField] private Vector3 _travel;
        [Tooltip("Rotation in degrees from the resting orientation at full travel.")]
        [SerializeField] private Vector3 _turn;

        [NonSerialized] private Transform _capturedPart;
        [NonSerialized] private Vector3 _restPosition;
        [NonSerialized] private Quaternion _restRotation;
        [NonSerialized] private float _stroke;

        internal void Snap(bool active)
        {
            if (_part == null) return;
            if (_capturedPart != _part)
            {
                _capturedPart = _part;
                _restPosition = _part.localPosition;
                _restRotation = _part.localRotation;
            }
            Apply(active ? 1f : 0f);
        }

        internal void Advance(bool active, float deltaTime)
        {
            float target = active ? 1f : 0f;
            if (_part == null || _stroke == target || deltaTime <= 0f) return;
            float duration = active ? .14f : .22f;
            Apply(Mathf.MoveTowards(_stroke, target, deltaTime / duration));
        }

        private void Apply(float stroke)
        {
            _stroke = stroke;
            float eased = Mathf.SmoothStep(0f, 1f, stroke);
            _part.localPosition = _restPosition + _travel * eased;
            _part.localRotation = _restRotation * Quaternion.Euler(_turn * eased);
        }
    }
}
