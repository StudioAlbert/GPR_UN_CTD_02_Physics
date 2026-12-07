using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter11CollisionMatrix
{
    /// Space fires one projectile from each muzzle. The projectiles are on the
    /// Projectile layer: the collision matrix (Project Settings > Physics)
    /// makes them ignore the Player layer and each other.
    public class ProjectileGun : MonoBehaviour
    {
        [SerializeField] private Rigidbody projectile;
        [SerializeField] private Transform[] muzzles;
        [SerializeField] private float speed = 20f;

        private void Update()
        {
            if (!Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                return;
            }

            foreach (Transform muzzle in muzzles)
            {
                Rigidbody shot = Instantiate(projectile, muzzle.position, muzzle.rotation);
                shot.gameObject.SetActive(true);
                shot.linearVelocity = muzzle.forward * speed;
                Destroy(shot.gameObject, 4f);
            }
        }
    }
}
