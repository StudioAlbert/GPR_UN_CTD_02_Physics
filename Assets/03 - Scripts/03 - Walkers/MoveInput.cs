using UnityEngine;
using UnityEngine.InputSystem;

namespace Chapter3Walkers
{
    /// WASD or arrows, as a direction on the ground. All four walkers read it.
    public static class MoveInput
    {
        public static Vector3 Read()
        {
            Keyboard keyboard = Keyboard.current;
            float x = 0f;
            float z = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) z -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) z += 1f;
            return Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        }
    }
}
