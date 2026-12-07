using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter5Vehicle
{
    /// W/S push forward and back, A/D turn by torque, Space boosts.
    /// The Rigidbody freezes rotation on X and Z: untick them in Play and
    /// drive into the ramp.
    public class Vehicle : MonoBehaviour
    {
        [SerializeField] private float acceleration = 15f;
        [SerializeField] private float turnAcceleration = 8f;
        [SerializeField] private float boost = 10f;

        private Rigidbody body;
        private bool boostRequested;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                boostRequested = true;
            }
        }

        private void FixedUpdate()
        {
            Keyboard keyboard = Keyboard.current;
            float throttle = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            float steer = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);

            body.AddForce(transform.forward * (throttle * acceleration), ForceMode.Acceleration);
            body.AddTorque(Vector3.up * (steer * turnAcceleration), ForceMode.Acceleration);

            // The boost: one impulse forward.
            if (boostRequested)
            {
                boostRequested = false;
                body.AddForce(transform.forward * boost, ForceMode.Impulse);
            }
        }
    }
}
