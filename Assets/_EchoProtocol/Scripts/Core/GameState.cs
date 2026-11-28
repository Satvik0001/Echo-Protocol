namespace EchoProtocol
{
    /// <summary>
    /// Top-level states of the game state machine.
    /// Transitions are managed exclusively by GameManager.
    /// </summary>
    public enum GameState
    {
        /// <summary>The main menu is displayed; no level is loaded.</summary>
        MainMenu,

        /// <summary>A level is being asynchronously loaded.</summary>
        Loading,

        /// <summary>The player is actively playing a level.</summary>
        Gameplay,

        /// <summary>The game is paused (pause menu open).</summary>
        Paused,

        /// <summary>The time-loop reset sequence is running (sub-state of Gameplay).</summary>
        Resetting,

        /// <summary>The level exit condition has been met; level-complete UI is shown.</summary>
        LevelComplete,

        /// <summary>Transitioning between levels (fade-out / fade-in).</summary>
        LevelTransition
    }
}
