using System.Collections.Generic;
using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Static registry for all IResettable objects in the current level.
    /// Objects register themselves in OnEnable and unregister in OnDisable.
    /// </summary>
    public static class ResettableRegistry
    {
        private static readonly HashSet<IResettable> _registry = new HashSet<IResettable>();

        /// <summary>Register an IResettable object so it participates in world resets.</summary>
        public static void Register(IResettable resettable)
        {
            if (resettable == null)
            {
                Debug.LogWarning("[ResettableRegistry] Attempted to register a null IResettable.");
                return;
            }
            _registry.Add(resettable);
        }

        /// <summary>Unregister an IResettable object (call from OnDisable/OnDestroy).</summary>
        public static void Unregister(IResettable resettable)
        {
            if (resettable == null) return;
            _registry.Remove(resettable);
        }

        /// <summary>Tell every registered object to reset to its captured initial state.</summary>
        public static void ResetAll()
        {
            var snapshot = new List<IResettable>(_registry);
            foreach (var resettable in snapshot)
            {
                if (resettable == null || (resettable is Object unityObj && unityObj == null))
                {
                    _registry.Remove(resettable);
                    continue;
                }

                try
                {
                    resettable.ResetToInitialState();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[ResettableRegistry] ResetToInitialState failed on {resettable}: {ex}");
                }
            }
        }

        /// <summary>Tell every registered object to capture its current state as the baseline.</summary>
        public static void CaptureAll()
        {
            var snapshot = new List<IResettable>(_registry);
            foreach (var resettable in snapshot)
            {
                if (resettable == null || (resettable is Object unityObj && unityObj == null))
                {
                    _registry.Remove(resettable);
                    continue;
                }

                try
                {
                    resettable.CaptureInitialState();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[ResettableRegistry] CaptureInitialState failed on {resettable}: {ex}");
                }
            }
        }

        /// <summary>Number of currently registered objects. Useful for debugging.</summary>
        public static int Count => _registry.Count;

        /// <summary>Clear the entire registry (call on scene unload).</summary>
        public static void Clear()
        {
            _registry.Clear();
        }
    }
}
