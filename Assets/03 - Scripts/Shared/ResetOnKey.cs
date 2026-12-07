using UnityEngine;
using UnityEngine.InputSystem;

namespace Shared
{
    /// Press R to put the object back where it started, at rest.
    public class ResetOnKey : MonoBehaviour
    {
        private Vector3 startPosition;
        private Quaternion startRotation;
        private Rigidbody body;

        private void Awake()
        {
            startPosition = transform.position;
            startRotation = transform.rotation;
            body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            if (!Keyboard.current.rKey.wasPressedThisFrame)
            {
                return;
            }

            transform.SetPositionAndRotation(startPosition, startRotation);
            if (body != null && !body.isKinematic)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }
        }
    }
}
