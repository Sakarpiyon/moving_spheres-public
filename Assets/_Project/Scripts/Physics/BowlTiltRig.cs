using MovingShpheres.Input;
using UnityEngine;

namespace MovingShpheres.Physics
{
    public sealed class BowlTiltRig : MonoBehaviour
    {
        private enum TiltSource
        {
            Touch,
            Gyro,
            Hybrid
        }

        [SerializeField] private Transform bowlRoot;
        [SerializeField] private Rigidbody bowlBody;
        [SerializeField] private BowlPhysicsProfile profile;
        [SerializeField] private MonoBehaviour touchProviderBehaviour;
        [SerializeField] private MonoBehaviour gyroProviderBehaviour;
        [SerializeField] private TiltSource activeTiltSource = TiltSource.Touch;

        private IBowlInputProvider touchProvider;
        private IBowlInputProvider gyroProvider;

        private Vector2 currentTilt;
        private Vector2 tiltVelocity;
        private Vector2 targetPressure;
        private Vector2 currentPressure;
        private float currentYaw;
        private float yawVelocity;
        private bool yawActive;

        public Vector2 CurrentPressure { get { return currentPressure; } }
        public float YawVelocity { get { return yawVelocity; } }

        public string ActiveInputProviderName
        {
            get { return activeTiltSource.ToString(); }
        }

        private void Awake()
        {
            ResolveProviders();
        }

        public void TickInput()
        {
            if (profile == null)
            {
                return;
            }

            // Yaw/spin always comes from touch, regardless of which source drives tilt.
            if (touchProvider != null)
            {
                touchProvider.Tick();
                yawActive = touchProvider.IsYawActive;
                if (yawActive)
                {
                    yawVelocity = touchProvider.YawVelocity;
                }
            }

            switch (activeTiltSource)
            {
                case TiltSource.Gyro:
                    if (gyroProvider != null)
                    {
                        gyroProvider.Tick();
                        targetPressure = gyroProvider.TargetPressure;
                    }

                    break;

                case TiltSource.Hybrid:
                    var gyroPressure = Vector2.zero;
                    if (gyroProvider != null)
                    {
                        gyroProvider.Tick();
                        gyroPressure = gyroProvider.TargetPressure * profile.hybridGyroWeight;
                    }

                    var touchPressure = touchProvider != null ? touchProvider.TargetPressure : Vector2.zero;
                    targetPressure = Vector2.ClampMagnitude(gyroPressure + touchPressure, 1f);
                    break;

                default:
                    if (touchProvider != null)
                    {
                        targetPressure = touchProvider.TargetPressure;
                    }

                    break;
            }
        }

        public void TickPhysics()
        {
            if (profile == null)
            {
                return;
            }

            UpdateTiltSpring();
            currentPressure = Vector2.Lerp(currentPressure, targetPressure, Time.fixedDeltaTime * profile.pressureSmoothing);
            currentYaw += yawVelocity * Time.fixedDeltaTime;
            if (!yawActive)
            {
                yawVelocity *= Mathf.Exp(-profile.yawAngularDamping * Time.fixedDeltaTime);
            }

            var tiltRotation = Quaternion.Euler(currentTilt.y, 0f, -currentTilt.x);
            var yawRotation = Quaternion.Euler(0f, currentYaw, 0f);
            var bowlRotation = tiltRotation * yawRotation;

            if (bowlBody != null)
            {
                bowlBody.MoveRotation(bowlRotation);
            }
            else if (bowlRoot != null)
            {
                bowlRoot.localRotation = bowlRotation;
            }
        }

        public void ResetTilt()
        {
            currentTilt = Vector2.zero;
            tiltVelocity = Vector2.zero;
            targetPressure = Vector2.zero;
            currentPressure = Vector2.zero;
            currentYaw = 0f;
            yawVelocity = 0f;

            if (bowlRoot != null)
            {
                bowlRoot.localRotation = Quaternion.identity;
            }

            if (bowlBody != null)
            {
                bowlBody.MoveRotation(Quaternion.identity);
            }
        }

        public void CycleInputProvider()
        {
            var nextIndex = ((int)activeTiltSource + 1) % 3;
            activeTiltSource = (TiltSource)nextIndex;
        }

        public void SetBowlRoot(Transform nextBowlRoot)
        {
            bowlRoot = nextBowlRoot;
        }

        public void SetBowlBody(Rigidbody nextBowlBody)
        {
            bowlBody = nextBowlBody;
        }

        public void SetProfile(BowlPhysicsProfile nextProfile)
        {
            profile = nextProfile;
        }

        public void SetProviders(MonoBehaviour touchProviderBehaviour, MonoBehaviour gyroProviderBehaviour)
        {
            this.touchProviderBehaviour = touchProviderBehaviour;
            this.gyroProviderBehaviour = gyroProviderBehaviour;
            ResolveProviders();
        }

        private void ResolveProviders()
        {
            touchProvider = touchProviderBehaviour as IBowlInputProvider;
            gyroProvider = gyroProviderBehaviour as IBowlInputProvider;
        }

        private void UpdateTiltSpring()
        {
            var targetTilt = targetPressure * profile.maxTiltAngle;
            var displacement = targetTilt - currentTilt;
            var acceleration = displacement * profile.tiltStiffness - tiltVelocity * profile.tiltDamping;
            tiltVelocity += acceleration * Time.fixedDeltaTime;
            currentTilt += tiltVelocity * Time.fixedDeltaTime;

            currentTilt.x = Mathf.Clamp(currentTilt.x, -profile.maxTiltAngle, profile.maxTiltAngle);
            currentTilt.y = Mathf.Clamp(currentTilt.y, -profile.maxTiltAngle, profile.maxTiltAngle);
        }
    }
}
