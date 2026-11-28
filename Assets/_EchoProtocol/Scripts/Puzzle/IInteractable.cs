using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Implement on any object that the player (or echo) can interact with.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Execute the interaction logic.</summary>
        /// <param name="interactor">The GameObject initiating the interaction (player or echo).</param>
        void Interact(GameObject interactor);

        /// <summary>Whether the interactor is allowed to interact right now.</summary>
        /// <param name="interactor">The GameObject requesting interaction.</param>
        bool CanInteract(GameObject interactor);
    }
}
