using UnityEngine;

namespace Chapter9Triggers
{
    /// A trigger box: it stops nothing, and reports what enters and leaves.
    /// Its pad turns green while something is inside.
    [RequireComponent(typeof(BoxCollider))]
    public class TriggerZone : MonoBehaviour
    {
        [SerializeField] private Renderer pad;

        private int inside;

        private void Start() => Paint();

        private void OnTriggerEnter(Collider other)
        {
            inside++;
            Debug.Log(name + ": " + other.name + " entered", this);
            Paint();
        }

        private void OnTriggerExit(Collider other)
        {
            inside--;
            Debug.Log(name + ": " + other.name + " left", this);
            Paint();
        }

        private void Paint() => pad.material.color = inside > 0 ? Color.green : Color.red;

        private void OnDrawGizmos()
        {
            Gizmos.color = inside > 0 ? Color.green : Color.red;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawWireCube(GetComponent<BoxCollider>().center, GetComponent<BoxCollider>().size);
        }
    }
}
