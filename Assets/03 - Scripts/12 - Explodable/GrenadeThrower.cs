using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter12Explodable
{
    /// Space throws a numbered copy of the grenade prefab. Barrels that blew up
    /// stay gone: leave and re-enter Play to start again.
    public class GrenadeThrower : MonoBehaviour
    {
        [SerializeField] private Rigidbody grenadePrefab;
        [SerializeField] private Vector3 velocity = new Vector3(0f, 6f, 8f);

        private int count;

        private void Update()
        {
            if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                return;
            }

            Rigidbody thrown = Instantiate(grenadePrefab, transform.position, Quaternion.identity);
            count++;
            thrown.name = "Grenade." + count.ToString("00");
            thrown.linearVelocity = velocity;
        }
    }
}
