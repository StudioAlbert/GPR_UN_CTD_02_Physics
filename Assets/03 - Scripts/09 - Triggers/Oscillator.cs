using UnityEngine;

namespace Chapter9Triggers
{
    /// Slides left and right through the zones. Both movers run this script and
    /// move by Transform: only the Rigidbody differs between them.
    public class Oscillator : MonoBehaviour
    {
        [SerializeField] private float halfWidth = 7f;
        [SerializeField] private float speed = 3f;

        private Vector3 start;

        private void Awake() => start = transform.position;

        private void Update()
        {
            float x = Mathf.PingPong(Time.time * speed, halfWidth * 2f) - halfWidth;
            transform.position = start + Vector3.right * x;
        }
    }
}
