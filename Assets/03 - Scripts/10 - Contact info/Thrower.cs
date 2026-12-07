using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter10ContactInfo
{
    /// Space puts the ball back at its start and throws it forward.
    public class Thrower : MonoBehaviour
    {
        [SerializeField] private float speed = 8f;

        private Rigidbody body;
        private Vector3 start;
        private bool fire;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            start = transform.position;
        }

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                fire = true;
            }
        }

        private void FixedUpdate()
        {
            if (!fire)
            {
                return;
            }

            fire = false;
            body.position = start;
            body.angularVelocity = Vector3.zero;
            body.linearVelocity = Vector3.forward * speed;
        }
    }
}
