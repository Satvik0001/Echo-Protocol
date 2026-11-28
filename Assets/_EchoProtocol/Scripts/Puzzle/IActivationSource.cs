using System;

namespace EchoProtocol
{
    /// <summary>
    /// Implement on any object that acts as an activation source (e.g. pressure plate, switch).
    /// Consumers (doors, barriers) listen to OnActivationChanged rather than polling.
    /// </summary>
    public interface IActivationSource
    {
        /// <summary>Fired whenever the active state changes. Parameter is the new state.</summary>
        event Action<bool> OnActivationChanged;

        /// <summary>Current activation state.</summary>
        bool IsActive { get; }
    }
}
