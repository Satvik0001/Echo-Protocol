using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Trigger zone placed beneath chasm gaps to immediately reset the time loop
    /// if the player steps off a ledge. Ignores Echoes.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class HazardZone : MonoBehaviour
    {
        [Tooltip("Tag that identifies the active player (not Echoes).")]
        [SerializeField] private string _playerTag = "Player";

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null)
                col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Gameplay) return;
            if (!other.CompareTag(_playerTag)) return;
            if (other.GetComponent<EchoReplayController>() != null) return;

            var tlm = FindAnyObjectByType<TimeLoopManager>();
            if (tlm == null || tlm.IsResetting) return;

            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayLaserReset();

            tlm.ManualReset();
        }
    }
}
