using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Centralized UI color palette and typography constants for Echo Protocol.
    /// </summary>
    public static class UITheme
    {
        // ------------------------------------------------------------------ //
        //  Color Palette
        // ------------------------------------------------------------------ //

        /// <summary>Primary light text and highlights (#E8EDF2).</summary>
        public static readonly Color PorcelainWhite = new Color(0.910f, 0.929f, 0.949f, 1f);

        /// <summary>Panel backgrounds and secondary surfaces (#26313D).</summary>
        public static readonly Color GraphiteGrey = new Color(0.149f, 0.192f, 0.239f, 1f);

        /// <summary>Deep backdrop and modal overlays (#111B2B).</summary>
        public static readonly Color DarkNavy = new Color(0.067f, 0.106f, 0.169f, 1f);

        /// <summary>Primary accent, active timer, and player highlights (#48D9FF).</summary>
        public static readonly Color TemporalCyan = new Color(0.282f, 0.851f, 1.000f, 1f);

        /// <summary>Echo-related indicators and secondary accent (#A879FF).</summary>
        public static readonly Color EchoViolet = new Color(0.659f, 0.475f, 1.000f, 1f);

        /// <summary>Completion, active switches, and positive feedback (#4CE0A0).</summary>
        public static readonly Color SuccessGreen = new Color(0.298f, 0.878f, 0.627f, 1f);

        /// <summary>Timer critical warning and hazard indicators (#FF5364).</summary>
        public static readonly Color HazardRed = new Color(1.000f, 0.325f, 0.392f, 1f);

        /// <summary>Timer warning threshold color (#FFB347).</summary>
        public static readonly Color WarningAmber = new Color(1.000f, 0.702f, 0.278f, 1f);

        // ------------------------------------------------------------------ //
        //  Font Sizes
        // ------------------------------------------------------------------ //

        public const float TitleFontSize = 64f;
        public const float HeaderFontSize = 36f;
        public const float BodyFontSize = 24f;
        public const float SmallFontSize = 16f;
    }
}
