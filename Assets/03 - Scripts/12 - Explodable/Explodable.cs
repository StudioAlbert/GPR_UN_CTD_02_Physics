using System.Collections;
using UnityEngine;

namespace Chapter12Explodable
{
    /// Something that can blow up. When it does, it pushes every Rigidbody in
    /// range, and sets off whatever in range is Explodable too: the question is
    /// "can it explode?", not "what is its tag?". The Console tells who set off whom.
    public class Explodable : MonoBehaviour
    {
        [SerializeField] private float radius = 3f;
        [SerializeField] private float force = 300f;
        [SerializeField] private float chainDelay = 0.2f;

        private bool exploded;

        public void Explode(string cause)
        {
            if (exploded)
            {
                return;
            }

            exploded = true;
            Debug.Log(name + " exploded, set off by " + cause, this);
            foreach (Collider hit in Physics.OverlapSphere(transform.position, radius))
            {
                if (hit.TryGetComponent(out Explodable other) && other != this)
                {
                    other.StartCoroutine(other.ExplodeLater(name));
                }

                if (hit.attachedRigidbody != null)
                {
                    hit.attachedRigidbody.AddExplosionForce(force, transform.position, radius, 0.5f);
                }
            }

            gameObject.SetActive(false);
        }

        private IEnumerator ExplodeLater(string cause)
        {
            yield return new WaitForSeconds(chainDelay);
            Explode(cause);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
