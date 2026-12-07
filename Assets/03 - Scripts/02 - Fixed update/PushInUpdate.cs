using UnityEngine;

namespace Chapter2FixedUpdate
{
    /// Wrong: a continuous force added once per frame. The physics adds up
    /// every call it receives before its next step, so the push depends on the
    /// frame rate.
    public class PushInUpdate : MonoBehaviour
    {
        [SerializeField] private float force = 5f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update() => body.AddForce(Vector3.right * force);
    }
}
