using UnityEngine;

namespace Chapter3Walkers
{
    /// Imposes the horizontal velocity and leaves the vertical one to gravity.
    public class VelocityWalker : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            Vector3 velocity = MoveInput.Read() * speed;
            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;
        }
    }
}
