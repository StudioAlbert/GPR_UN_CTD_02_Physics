using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter12Explodable
{
    /// Space throws a copy of the grenade. Barrels that blew up stay gone:
    /// leave and re-enter Play to start again.
    public class GrenadeThrower : MonoBehaviour
    {
        [SerializeField] private Rigidbody grenade;
        [SerializeField] private Vector3 velocity = new Vector3(0f, 6f, 8f);

        private void Update()
        {
            if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                return;
            }

            Rigidbody thrown = Instantiate(grenade, transform.position, Quaternion.identity);
            thrown.gameObject.SetActive(true);
            thrown.linearVelocity = velocity;
        }
    }
}
