using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Implement on any object that needs to be reset when the time loop restarts.
    /// Register with ResettableRegistry in OnEnable, unregister in OnDisable.
    /// </summary>
    public interface IResettable
    {
        /// <summary>Capture and store the initial/baseline state before loop begins.</summary>
        void CaptureInitialState();

        /// <summary>Restore the object to its captured initial state.</summary>
        void ResetToInitialState();
    }
}
