using UnityEngine;

namespace EchoProtocol
{
    /// <summary>
    /// Provides a stable, serialized GUID string identifier for a GameObject.
    /// Used by the recording system to match recorded interactions to scene objects.
    /// The GUID is auto-generated when Reset() is called (i.e. when first added
    /// to a GameObject in the Editor). It persists across sessions via serialization.
    /// </summary>
    public class ObjectIdentifier : MonoBehaviour
    {
        [Header("Identifier")]
        [Tooltip("Stable GUID that uniquely identifies this object. Auto-generated; do not edit manually.")]
        [SerializeField] private string _guid = string.Empty;

        /// <summary>The stable GUID string for this object.</summary>
        public string Guid => _guid;

        private void Awake()
        {
            if (string.IsNullOrEmpty(_guid))
                GenerateNewGuid();
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(_guid))
                GenerateNewGuid();
        }

        /// <summary>
        /// Auto-generate a GUID when the component is first added in the Editor.
        /// Also used by the Reset context-menu command.
        /// </summary>
        private void Reset()
        {
            GenerateNewGuid();
        }

        /// <summary>Generate and assign a new GUID. Use sparingly — existing recording references will break.</summary>
        public void GenerateNewGuid()
        {
            _guid = System.Guid.NewGuid().ToString();
        }

        /// <summary>
        /// Find the ObjectIdentifier with the given GUID in the loaded scene(s).
        /// Returns null if not found.
        /// </summary>
        public static ObjectIdentifier FindByGuid(string guid)
        {
            if (string.IsNullOrEmpty(guid)) return null;

            var allIdentifiers = FindObjectsByType<ObjectIdentifier>(FindObjectsSortMode.None);
            foreach (var id in allIdentifiers)
            {
                if (id._guid == guid)
                    return id;
            }
            return null;
        }
    }
}
