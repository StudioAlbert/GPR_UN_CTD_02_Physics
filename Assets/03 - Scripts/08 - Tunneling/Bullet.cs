using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter8Tunneling
{
    /// Space fires the bullet forward. Compare its speed and the Collision
    /// Detection of its Rigidbody with the bullets of the other lanes.
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float speed = 150f;

        private Rigidbody body;
        private bool fire;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                fire = true;
            }
        }

        private void FixedUpdate()
        {
            if (fire)
            {
                fire = false;
                body.linearVelocity = Vector3.forward * speed;
            }
        }
    }
}
