using UnityEngine;

namespace Chapter5Vehicle
{
    /// A kinematic platform: it moves by MovePosition, nothing pushes it back,
    /// and it shoves whatever stands in its way.
    public class Sweeper : MonoBehaviour
    {
        [SerializeField] private Vector3 travel = new Vector3(0f, 0f, 10f);
        [SerializeField] private float period = 6f;

        private Rigidbody body;
        private Vector3 start;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            start = body.position;
        }

        private void FixedUpdate()
        {
            float t = Mathf.PingPong(Time.time * 2f / period, 1f);
            body.MovePosition(start + travel * t);
        }
    }
}
