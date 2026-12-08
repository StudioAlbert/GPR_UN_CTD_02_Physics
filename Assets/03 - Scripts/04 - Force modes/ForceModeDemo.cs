using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter4ForceModes
{
    /// The orange object runs the demo: pick the mode, the mass and the amount
    /// here, even during Play. Space applies the amount once, in a single
    /// physics step (a kick). Hold P to apply it in every physics step (a push).
    public class ForceModeDemo : MonoBehaviour
    {
        [SerializeField] private Rigidbody cube;
        [SerializeField] private ForceMode mode = ForceMode.Force;
        [SerializeField] private float mass = 1f;
        [SerializeField] private float amount = 10f;

        private bool kick;

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                kick = true;
            }
        }

        private void FixedUpdate()
        {
            cube.mass = mass;
            if (kick || Keyboard.current.pKey.isPressed)
            {
                cube.AddForce(Vector3.right * amount, mode);
            }

            kick = false;
        }
    }
}
