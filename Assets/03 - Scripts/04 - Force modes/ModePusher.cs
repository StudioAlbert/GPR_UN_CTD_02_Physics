using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter4ForceModes
{
    /// Every cube gets the same amount, each with its own ForceMode.
    /// Space: applied once, in a single physics step (a kick).
    /// Hold P: applied in every physics step (a steady push).
    public class ModePusher : MonoBehaviour
    {
        [SerializeField] private ForceMode mode = ForceMode.Force;
        [SerializeField] private float amount = 2f;

        private Rigidbody body;
        private bool kick;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                kick = true;
            }
        }

        private void FixedUpdate()
        {
            if (kick || Keyboard.current.pKey.isPressed)
            {
                body.AddForce(Vector3.right * amount, mode);
            }

            kick = false;
        }
    }
}
