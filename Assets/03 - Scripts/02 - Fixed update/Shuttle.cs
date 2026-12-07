using UnityEngine;

namespace Chapter2FixedUpdate
{
    /// Goes back and forth at a steady speed. Two shuttles run this script:
    /// one Rigidbody interpolates, the other does not.
    public class Shuttle : MonoBehaviour
    {
        [SerializeField] private float speed = 6f;
        [SerializeField] private float halfWidth = 6f;

        private Rigidbody body;
        private float startX;
        private float direction = 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            startX = body.position.x;
        }

        private void FixedUpdate()
        {
            float offset = body.position.x - startX;
            if (offset > halfWidth)
            {
                direction = -1f;
            }
            else if (offset < -halfWidth)
            {
                direction = 1f;
            }

            body.linearVelocity = Vector3.right * (direction * speed);
        }
    }
}
