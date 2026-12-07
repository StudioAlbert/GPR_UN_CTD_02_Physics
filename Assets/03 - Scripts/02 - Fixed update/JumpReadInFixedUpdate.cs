using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter2FixedUpdate
{
    /// Wrong: the key is read in FixedUpdate. A press lasts one frame; a frame
    /// may hold zero physics steps (the jump is lost) or two (it jumps twice).
    public class JumpReadInFixedUpdate : MonoBehaviour
    {
        [SerializeField] private float impulse = 5f;

        private Rigidbody body;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void FixedUpdate()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                body.AddForce(Vector3.up * impulse, ForceMode.Impulse);
            }
        }
    }
}
