using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Immutable record of a single time-loop run.
    /// Finalize() seals the recording; after that the lists should not be mutated.
    /// </summary>
    public class TimelineRecording
    {
        // ------------------------------------------------------------------ //
        //  Data
        // ------------------------------------------------------------------ //

        private readonly List<RecordedFrame> _frames;
        private readonly List<RecordedInteraction> _interactions;

        /// <summary>All captured frames, ordered by timestamp.</summary>
        public IReadOnlyList<RecordedFrame> Frames => _frames;

        /// <summary>All captured interaction events, ordered by timestamp.</summary>
        public IReadOnlyList<RecordedInteraction> Interactions => _interactions;

        /// <summary>Actual recording length in seconds (set during Finalize).</summary>
        public float Duration { get; private set; }

        /// <summary>True if the loop ended because the player pressed Reset (R), not timer expiry.</summary>
        public bool WasManualReset { get; private set; }

        /// <summary>True after Finalize() has been called.</summary>
        public bool IsFinalized { get; private set; }

        // ------------------------------------------------------------------ //
        //  Construction
        // ------------------------------------------------------------------ //

        public TimelineRecording()
        {
            _frames       = new List<RecordedFrame>(512);
            _interactions = new List<RecordedInteraction>(32);
        }

        // ------------------------------------------------------------------ //
        //  Recording
        // ------------------------------------------------------------------ //

        /// <summary>Append a frame. No-op if already finalized.</summary>
        public void AddFrame(RecordedFrame frame)
        {
            if (IsFinalized)
            {
                Debug.LogWarning("[TimelineRecording] Cannot add frame after finalization.");
                return;
            }
            _frames.Add(frame);
        }

        /// <summary>Append an interaction event. No-op if already finalized.</summary>
        public void AddInteraction(RecordedInteraction interaction)
        {
            if (IsFinalized)
            {
                Debug.LogWarning("[TimelineRecording] Cannot add interaction after finalization.");
                return;
            }
            _interactions.Add(interaction);
        }

        // ------------------------------------------------------------------ //
        //  Finalization
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Seal the recording. Sets Duration and WasManualReset, marks IsFinalized.
        /// </summary>
        public void Finalize(bool wasManualReset)
        {
            if (IsFinalized)
            {
                Debug.LogWarning("[TimelineRecording] Already finalized.");
                return;
            }

            WasManualReset = wasManualReset;
            Duration = _frames.Count > 0
                ? _frames[_frames.Count - 1].Timestamp
                : 0f;

            IsFinalized = true;
        }

        // ------------------------------------------------------------------ //
        //  Playback helpers
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Return an interpolated frame for the given playback time.
        /// If time is before the first frame, returns the first frame.
        /// If time is after the last frame, returns the last frame.
        /// Uses linear interpolation between adjacent frames.
        /// </summary>
        public RecordedFrame GetInterpolatedFrame(float time)
        {
            if (_frames.Count == 0)
                return default;

            if (_frames.Count == 1 || time <= _frames[0].Timestamp)
                return _frames[0];

            var last = _frames[_frames.Count - 1];
            if (time >= last.Timestamp)
                return last;

            // Binary search for the surrounding pair
            int lo = 0;
            int hi = _frames.Count - 1;
            while (hi - lo > 1)
            {
                int mid = (lo + hi) / 2;
                if (_frames[mid].Timestamp <= time)
                    lo = mid;
                else
                    hi = mid;
            }

            RecordedFrame a = _frames[lo];
            RecordedFrame b = _frames[hi];

            float span = b.Timestamp - a.Timestamp;
            float t    = span > 0f ? (time - a.Timestamp) / span : 0f;

            return new RecordedFrame(
                time,
                Vector3.Lerp(a.Position, b.Position, t),
                Quaternion.Slerp(a.Rotation, b.Rotation, t),
                t < 0.5f ? a.MoveState : b.MoveState,
                t < 0.5f ? a.AnimState : b.AnimState
            );
        }
    }
}
