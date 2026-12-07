using UnityEngine;

namespace Chapter2FixedUpdate
{
    /// Right: the same force, added once per physics step.
    public class PushInFixedUpdate : MonoBehaviour
    {
        [SerializeField] private float force = 5f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate() => body.AddForce(Vector3.right * force);
    }
}
