using UnityEngine;

namespace Chapter12Explodable
{
    /// Something that can blow up. When it does, it pushes every Rigidbody in
    /// range, and sets off whatever in range is Explodable too: the question is
    /// "can it explode?", not "what is its tag?".
    public class Explodable : MonoBehaviour
    {
        [SerializeField] private float radius = 3f;
        [SerializeField] private float force = 300f;
        [SerializeField] private float chainDelay = 0.2f;

        private bool exploded;

        public void Explode()
        {
            if (exploded)
            {
                return;
            }

            exploded = true;
            foreach (Collider hit in Physics.OverlapSphere(transform.position, radius))
            {
                if (hit.TryGetComponent(out Explodable other))
                {
                    other.Invoke(nameof(Explode), chainDelay);
                }

                if (hit.attachedRigidbody != null)
                {
                    hit.attachedRigidbody.AddExplosionForce(force, transform.position, radius, 0.5f);
                }
            }

            Debug.Log(name + " exploded", this);
            gameObject.SetActive(false);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
