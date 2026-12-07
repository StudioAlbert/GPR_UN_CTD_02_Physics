using UnityEngine;

namespace Chapter10ContactInfo
{
    /// Reads what OnCollisionEnter receives and draws it: the contact point,
    /// the normal (green), the relative velocity (yellow), and the other
    /// object's name and tag. Turn on Gizmos to see it in the Game view.
    public class ContactProbe : MonoBehaviour
    {
        [SerializeField] private Renderer body;

        private bool touched;
        private Vector3 point;
        private Vector3 normal;
        private Vector3 relativeVelocity;
        private string other;

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.GetContact(0);
            touched = true;
            point = contact.point;
            normal = contact.normal;
            relativeVelocity = collision.relativeVelocity;
            other = collision.gameObject.name + " (tag " + collision.gameObject.tag + ")";
            Debug.Log(name + " hit " + other + ", relative speed " + relativeVelocity.magnitude.ToString("0.0"), this);

            // A tag is a string: misspell it and the test is silently false.
            if (collision.gameObject.CompareTag("Hazard"))
            {
                body.material.color = Color.red;
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!touched)
            {
                return;
            }

            Gizmos.color = Color.white;
            Gizmos.DrawSphere(point, 0.12f);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(point, point + normal * 2f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(point, point + relativeVelocity * 0.3f);
            UnityEditor.Handles.Label(point + Vector3.up * 1.5f,
                other + "\nnormal " + normal.ToString("0.0") + "\nrelative velocity " + relativeVelocity.ToString("0.0"));
        }
#endif
    }
}
