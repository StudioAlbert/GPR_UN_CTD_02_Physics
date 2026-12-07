using UnityEngine;

namespace Chapter2FixedUpdate
{
    /// Caps the frame rate. The physics keeps its own rate (Project Settings >
    /// Time > Fixed Timestep, 50 steps per second): change this one during Play
    /// and watch which objects care.
    public class FrameRate : MonoBehaviour
    {
        [SerializeField, Range(10, 300)] private int framesPerSecond = 30;

        private void Update()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = framesPerSecond;
        }
    }
}
