namespace EchoProtocol
{
    /// <summary>
    /// Categories of interaction that can be recorded and replayed by an echo.
    /// </summary>
    public enum InteractionType
    {
        /// <summary>Player / echo stepped onto a pressure plate.</summary>
        PressurePlateEnter,

        /// <summary>Player / echo stepped off a pressure plate.</summary>
        PressurePlateExit,

        /// <summary>Player / echo activated a timed switch.</summary>
        SwitchActivate,

        /// <summary>Player / echo deactivated a timed switch.</summary>
        SwitchDeactivate,

        /// <summary>A generic interaction (e.g. button press, lever pull).</summary>
        GenericInteract,
    }

    /// <summary>
    /// A timestamped interaction event captured during a recording.
    /// Stored separately from RecordedFrame to keep frame data compact.
    /// </summary>
    [System.Serializable]
    public struct RecordedInteraction
    {
        /// <summary>Seconds since loop start when the interaction occurred.</summary>
        public float Timestamp;

        /// <summary>The ObjectIdentifier.Guid of the target scene object.</summary>
        public string TargetId;

        /// <summary>What kind of interaction happened.</summary>
        public InteractionType Type;

        public RecordedInteraction(float timestamp, string targetId, InteractionType type)
        {
            Timestamp = timestamp;
            TargetId  = targetId;
            Type      = type;
        }
    }
}
