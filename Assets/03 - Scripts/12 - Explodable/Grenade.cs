using UnityEngine;

namespace Chapter12Explodable
{
    /// A grenade is Explodable, and goes off at its first contact.
    [RequireComponent(typeof(Explodable))]
    public class Grenade : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision) =>
            GetComponent<Explodable>().Explode("contact with " + collision.gameObject.name);
    }
}
