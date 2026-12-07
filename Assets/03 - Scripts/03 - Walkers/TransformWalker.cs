using UnityEngine;

namespace Chapter3Walkers
{
    /// No Rigidbody: the position is written every frame, and the physics is
    /// never asked.
    public class TransformWalker : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;

        private void Update()
        {
            transform.position += MoveInput.Read() * (speed * Time.deltaTime);
        }
    }
}
