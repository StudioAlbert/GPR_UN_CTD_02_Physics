using UnityEngine;

namespace Chapter10ContactInfo
{
    /// One contact, frozen where it happened: the normal in green, the relative
    /// velocity in yellow. Turn on Gizmos to see it in the Game view.
    public class ContactProbe : MonoBehaviour
    {
        [SerializeField] private Vector3 normal;
        [SerializeField] private Vector3 relativeVelocity;

        public void Show(Vector3 contactNormal, Vector3 contactRelativeVelocity)
        {
            normal = contactNormal;
            relativeVelocity = contactRelativeVelocity;
        }

        private void OnDrawGizmos()
        {
            Vector3 point = transform.position;
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(point, 0.12f);
            Gizmos.color = Color.green;
            Gizmos.DrawLine(point, point + normal * 2f);
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(point, point + relativeVelocity * 0.3f);
        }
    }
}
