using UnityEngine;

namespace Chapter3Walkers
{
    /// Pushes: the body speeds up, drifts, and takes time to stop.
    public class ForceWalker : MonoBehaviour
    {
        [SerializeField] private float force = 20f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            body.AddForce(MoveInput.Read() * force);
        }
    }
}
