using UnityEngine;

namespace Chapter3Walkers
{
    /// Asks the physics to put the body at the next position, step by step.
    public class MovePositionWalker : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            body.MovePosition(body.position + MoveInput.Read() * (speed * Time.fixedDeltaTime));
        }
    }
}
