using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// ScriptableObject asset defining configuration, spawn transform, loop constraints,
    /// and UI metadata for an Echo Protocol level.
    /// </summary>
    [CreateAssetMenu(fileName = "NewLevel", menuName = "Echo Protocol/Level Configuration")]
    public class LevelConfiguration : ScriptableObject
    {
        [Header("Level Identity")]
        [Tooltip("Display name of the level shown on the HUD and level complete screen.")]
        [SerializeField] private string _levelName = "New Level";

        [Tooltip("1-based sequential level number.")]
        [SerializeField] private int _levelNumber = 1;

        [Header("Loop Constraints")]
        [Tooltip("Duration of a single time loop in seconds.")]
        [SerializeField] private float _loopDuration = 15f;

        [Header("Camera & Player Spawn")]
        [Tooltip("Orthographic size for the isometric level camera.")]
        [SerializeField] private float _cameraOrthoSize = 8f;

        [Tooltip("World-space spawn position for the player at the start of each loop.")]
        [SerializeField] private Vector3 _playerSpawnPosition = Vector3.zero;

        [Tooltip("World-space spawn rotation for the player at the start of each loop.")]
        [SerializeField] private Quaternion _playerSpawnRotation = Quaternion.identity;

        [Header("UI & Narrative")]
        [Tooltip("Objective summary displayed on the gameplay HUD.")]
        [SerializeField] private string _objectiveText = string.Empty;

        [Tooltip("Optional tutorial messages shown to the player during this level.")]
        [SerializeField] private string[] _tutorialMessages = Array.Empty<string>();

        /// <summary>Display name of the level.</summary>
        public string LevelName => _levelName;

        /// <summary>1-based sequential level number.</summary>
        public int LevelNumber => _levelNumber;

        /// <summary>Duration of each time loop in seconds.</summary>
        public float LoopDuration => _loopDuration;

        /// <summary>Orthographic size for the isometric camera.</summary>
        public float CameraOrthoSize => _cameraOrthoSize;

        /// <summary>World-space spawn position for the player.</summary>
        public Vector3 PlayerSpawnPosition => _playerSpawnPosition;

        /// <summary>World-space spawn rotation for the player.</summary>
        public Quaternion PlayerSpawnRotation => _playerSpawnRotation;

        /// <summary>Short objective description displayed in the HUD.</summary>
        public string ObjectiveText => _objectiveText;

        /// <summary>Optional sequence of tutorial messages for this level.</summary>
        public string[] TutorialMessages => _tutorialMessages ?? Array.Empty<string>();

        private void OnValidate()
        {
            _levelNumber = Mathf.Max(1, _levelNumber);
            _loopDuration = Mathf.Max(0.1f, _loopDuration);
            _cameraOrthoSize = Mathf.Max(0.5f, _cameraOrthoSize);
        }
    }
}
