using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter1MassAndDrag
{
    /// Space gives every body the same kick: the same impulse forward and up,
    /// and the same spin. Only their Rigidbody settings differ.
    public class Launcher : MonoBehaviour
    {
        [SerializeField] private Rigidbody[] bodies;
        [SerializeField] private Vector3 impulse = new Vector3(0f, 6f, 6f);
        [SerializeField] private Vector3 spin = new Vector3(3f, 0f, 0f);

        private bool launch;

        // Read the key in Update, where every press is seen...
        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                launch = true;
            }
        }

        // ...and talk to the physics in FixedUpdate.
        private void FixedUpdate()
        {
            if (!launch)
            {
                return;
            }

            launch = false;
            foreach (Rigidbody body in bodies)
            {
                body.AddForce(impulse, ForceMode.Impulse);
                body.AddTorque(spin, ForceMode.Impulse);
            }
        }
    }
}
