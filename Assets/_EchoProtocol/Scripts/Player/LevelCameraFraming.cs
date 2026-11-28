using UnityEngine;

namespace EchoProtocol
{
    /// <summary>Fits the playable room inside the isometric viewport when its aspect changes.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class LevelCameraFraming : MonoBehaviour
    {
        [Header("Projected Room Bounds")]
        [Tooltip("Half-width of the room measured along the camera's right axis, including margins.")]
        [SerializeField, Min(0f)] private float _halfWidth;

        [Tooltip("Half-height of the room measured along the camera's up axis, including HUD clearance.")]
        [SerializeField, Min(0f)] private float _halfHeight;

        private Camera _camera;
        private float _minimumSize;
        private float _lastAspect;

        public void Configure(float halfWidth, float halfHeight)
        {
            _halfWidth = halfWidth;
            _halfHeight = halfHeight;
            GetComponent<Camera>().orthographicSize = FitSize(16f / 9f);
        }

        private void Start()
        {
            _camera = GetComponent<Camera>();
            // LevelInitializer applies the configured minimum before this component starts.
            _minimumSize = _camera.orthographicSize;
            UpdateFraming();
        }

        private void LateUpdate()
        {
            if (!Mathf.Approximately(_lastAspect, _camera.aspect))
                UpdateFraming();
        }

        private void UpdateFraming()
        {
            _lastAspect = _camera.aspect;
            _camera.orthographicSize = Mathf.Max(_minimumSize, FitSize(_lastAspect));
        }

        private float FitSize(float aspect)
        {
            return Mathf.Max(_halfHeight, _halfWidth / Mathf.Max(0.01f, aspect));
        }
    }
}
