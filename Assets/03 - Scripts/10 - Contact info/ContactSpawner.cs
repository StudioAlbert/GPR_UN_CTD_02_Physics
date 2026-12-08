using UnityEngine;

namespace Chapter10ContactInfo
{
    /// Reads what OnCollisionEnter receives and leaves a ContactProbe at the
    /// contact point, named after the object hit and its tag.
    public class ContactSpawner : MonoBehaviour
    {
        [SerializeField] private Renderer body;

        private int count;

        private void OnCollisionEnter(Collision collision)
        {
            ContactPoint contact = collision.GetContact(0);
            count++;
            var probe = new GameObject(name + " contact." + count.ToString("00") + " - " +
                                       collision.gameObject.name + " (tag " + collision.gameObject.tag + ")");
            probe.transform.position = contact.point;
            probe.AddComponent<ContactProbe>().Show(contact.normal, collision.relativeVelocity);
            Debug.Log(probe.name + ", relative speed " + collision.relativeVelocity.magnitude.ToString("0.0"), probe);

            // A tag is a string: misspell it and the test is silently false.
            if (collision.gameObject.CompareTag("Hazard"))
            {
                body.material.color = Color.red;
            }
        }
    }
}
