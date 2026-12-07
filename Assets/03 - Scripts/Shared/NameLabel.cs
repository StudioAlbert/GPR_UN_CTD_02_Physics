using UnityEngine;

namespace Shared
{
    /// Writes the object's name above it. Turn on Gizmos in the Game view
    /// toolbar to read it there too.
    public class NameLabel : MonoBehaviour
    {
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            UnityEditor.Handles.Label(transform.position + Vector3.up, name);
        }
#endif
    }
}
