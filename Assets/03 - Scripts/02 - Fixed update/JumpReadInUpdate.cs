using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter2FixedUpdate
{
    /// Right: the key is read in Update, remembered, and applied once in the
    /// next FixedUpdate.
    public class JumpReadInUpdate : MonoBehaviour
    {
        [SerializeField] private float impulse = 5f;

        private Rigidbody body;
        private bool jump;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                jump = true;
            }
        }

        private void FixedUpdate()
        {
            if (jump)
            {
                jump = false;
                body.AddForce(Vector3.up * impulse, ForceMode.Impulse);
            }
        }
    }
}
