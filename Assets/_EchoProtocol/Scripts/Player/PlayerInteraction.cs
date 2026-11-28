using System;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Detects the closest nearby <see cref="IInteractable"/> within range using a non-allocating
    /// physics sphere overlap and executes interactions when triggered.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        [Tooltip("Maximum distance in meters at which the player can detect and trigger interactables.")]
        [SerializeField] private float _interactionRange = 2f;

        [Tooltip("Physics layers queried when scanning for nearby interactable objects.")]
        [SerializeField] private LayerMask _interactionMask = ~0;

        /// <summary>Fired whenever the closest detected interactable changes (may be null).</summary>
        public event Action<IInteractable> OnTargetChanged;

        /// <summary>Fired after an interaction is successfully executed on the current target.</summary>
        public event Action<IInteractable> OnInteractionPerformed;

        private IInteractable _currentTarget;
        private readonly Collider[] _overlapResults = new Collider[16];

        /// <summary>True when a valid interactable target is currently within range.</summary>
        public bool HasTarget => IsTargetAlive(_currentTarget);

        /// <summary>The closest detected <see cref="IInteractable"/> in range, or null if none.</summary>
        public IInteractable CurrentTarget => IsTargetAlive(_currentTarget) ? _currentTarget : null;

        private void OnDisable()
        {
            if (_currentTarget != null)
            {
                _currentTarget = null;
                OnTargetChanged?.Invoke(null);
            }
        }

        private void FixedUpdate()
        {
            IInteractable closest = FindClosestInteractable();
            bool hadDeadTarget = _currentTarget != null && !IsTargetAlive(_currentTarget);

            if (hadDeadTarget || !Equals(closest, _currentTarget))
            {
                _currentTarget = closest;
                OnTargetChanged?.Invoke(_currentTarget);
            }
        }

        /// <summary>
        /// Attempts to interact with the current target if one exists and <see cref="IInteractable.CanInteract"/> allows it.
        /// </summary>
        public void TryInteract()
        {
            if (!IsTargetAlive(_currentTarget))
            {
                if (_currentTarget != null)
                {
                    _currentTarget = null;
                    OnTargetChanged?.Invoke(null);
                }
                return;
            }

            if (_currentTarget.CanInteract(gameObject))
            {
                _currentTarget.Interact(gameObject);
                OnInteractionPerformed?.Invoke(_currentTarget);
            }
        }

        private IInteractable FindClosestInteractable()
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                _interactionRange,
                _overlapResults,
                _interactionMask,
                QueryTriggerInteraction.Collide);

            IInteractable closest = null;
            float closestSqrDist = float.MaxValue;
            Vector3 origin = transform.position;

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _overlapResults[i];
                _overlapResults[i] = null;

                if (col == null)
                {
                    continue;
                }

                if (col.gameObject == gameObject || col.transform.IsChildOf(transform))
                {
                    continue;
                }

                IInteractable interactable = col.GetComponentInParent<IInteractable>();
                if (!IsTargetAlive(interactable))
                {
                    continue;
                }

                float sqrDist = (col.transform.position - origin).sqrMagnitude;
                if (sqrDist < closestSqrDist)
                {
                    closestSqrDist = sqrDist;
                    closest = interactable;
                }
            }

            return closest;
        }

        private static bool IsTargetAlive(IInteractable target)
        {
            if (target == null)
            {
                return false;
            }

            if (target is UnityEngine.Object unityObj)
            {
                return unityObj != null;
            }

            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = HasTarget ? Color.green : Color.cyan;
            Gizmos.DrawWireSphere(transform.position, _interactionRange);
        }
    }
}
