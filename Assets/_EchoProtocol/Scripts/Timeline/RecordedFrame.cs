using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// A single frame of recorded player state captured by ActionRecorder at ~30 Hz.
    /// Kept as a struct to minimise GC pressure.
    /// </summary>
    [System.Serializable]
    public struct RecordedFrame
    {
        /// <summary>Seconds since loop start when this frame was captured.</summary>
        public float Timestamp;

        /// <summary>World-space position of the player.</summary>
        public Vector3 Position;

        /// <summary>World-space rotation of the player.</summary>
        public Quaternion Rotation;

        /// <summary>Movement state byte: 0 = idle, 1 = walking.</summary>
        public byte MoveState;

        /// <summary>Animation state index (maps to an animator state hash table).</summary>
        public byte AnimState;

        public RecordedFrame(float timestamp, Vector3 position, Quaternion rotation,
                             byte moveState, byte animState)
        {
            Timestamp = timestamp;
            Position  = position;
            Rotation  = rotation;
            MoveState = moveState;
            AnimState = animState;
        }
    }
}
