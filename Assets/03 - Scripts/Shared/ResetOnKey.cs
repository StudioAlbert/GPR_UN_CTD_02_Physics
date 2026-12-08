using UnityEngine;
using UnityEngine.InputSystem;

namespace Shared
{
    /// Press the key (R by default) to put the object back where it started, at rest.
    public class ResetOnKey : MonoBehaviour
    {
        [SerializeField] private Key key = Key.R;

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
            if (!Keyboard.current[key].wasPressedThisFrame)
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
