using MovingShpheres.Physics;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MovingShpheres.Input
{
    public sealed class GyroInputProvider : MonoBehaviour, IBowlInputProvider
    {
        [SerializeField] private BowlPhysicsProfile profile;

        public Vector2 TargetPressure { get; private set; }
        public float YawVelocity { get { return 0f; } }
        public bool IsYawActive { get { return false; } }

        private void OnEnable()
        {
#if ENABLE_INPUT_SYSTEM
            if (Accelerometer.current != null)
            {
                InputSystem.EnableDevice(Accelerometer.current);
            }
#else
            global::UnityEngine.Input.gyro.enabled = true;
#endif
        }

        public void SetProfile(BowlPhysicsProfile nextProfile)
        {
            profile = nextProfile;
        }

        public void Tick()
        {
            if (profile == null)
            {
                TargetPressure = Vector2.zero;
                return;
            }

#if ENABLE_INPUT_SYSTEM
            if (Accelerometer.current == null)
            {
                TargetPressure = Vector2.zero;
                return;
            }

            var acceleration = Accelerometer.current.acceleration.ReadValue();
#else
            var acceleration = global::UnityEngine.Input.acceleration;
#endif
            TargetPressure = Vector2.ClampMagnitude(new Vector2(acceleration.x, acceleration.y) * profile.gyroSensitivity, 1f);
        }
    }
}
