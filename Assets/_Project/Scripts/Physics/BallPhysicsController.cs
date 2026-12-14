using UnityEngine;

namespace MovingShpheres.Physics
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class BallPhysicsController : MonoBehaviour
    {
        [SerializeField] private PhysicsProfile profile;
        [SerializeField] private Vector3 initialVelocity;
        [SerializeField] private Vector3 initialAngularVelocity;
        [SerializeField] private float contactGraceTime = 0.08f;

        private Rigidbody body;
        private Vector3 startPosition;
        private Quaternion startRotation;
        private float lastSurfaceContactTime = -100f;

        public Rigidbody Body { get { return body; } }
        public float Speed { get { return body != null ? body.linearVelocity.magnitude : 0f; } }
        public float AngularSpeed { get { return body != null ? body.angularVelocity.magnitude : 0f; } }
        public float Mass { get { return body != null ? body.mass : 0f; } }
        public bool IsTouchingSurface { get { return Time.time - lastSurfaceContactTime <= contactGraceTime; } }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            startPosition = transform.position;
            startRotation = transform.rotation;
            ApplyProfile(profile);
            ApplyInitialMotion();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (IsBowlSurface(collision.collider))
            {
                lastSurfaceContactTime = Time.time;
            }
        }

        private void OnCollisionStay(Collision collision)
        {
            if (IsBowlSurface(collision.collider))
            {
                lastSurfaceContactTime = Time.time;
            }
        }

        public void ApplyProfile(PhysicsProfile nextProfile)
        {
            profile = nextProfile;

            if (body == null || profile == null)
            {
                return;
            }

            body.mass = profile.mass;
            body.linearDamping = profile.drag;
            body.angularDamping = profile.angularDrag;
        }

        public void AddTorque(Vector3 torque)
        {
            if (body != null)
            {
                body.AddTorque(torque, ForceMode.Acceleration);
            }
        }

        public void AddForce(Vector3 force)
        {
            if (body != null)
            {
                body.AddForce(force, ForceMode.Acceleration);
            }
        }

        public void ResetBall()
        {
            if (body == null)
            {
                return;
            }

            body.Sleep();
            lastSurfaceContactTime = -100f;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.position = startPosition;
            body.rotation = startRotation;
            transform.SetPositionAndRotation(startPosition, startRotation);
            UnityEngine.Physics.SyncTransforms();
            ApplyInitialMotion();
            body.WakeUp();
            Debug.Log("Moving Shpheres ball reset to start position.");
        }

        public void SetInitialMotion(Vector3 velocity, Vector3 angularVelocity)
        {
            initialVelocity = velocity;
            initialAngularVelocity = angularVelocity;
        }

        private void ApplyInitialMotion()
        {
            if (body == null)
            {
                return;
            }

            body.linearVelocity = initialVelocity;
            body.angularVelocity = initialAngularVelocity;
        }

        private static bool IsBowlSurface(Collider collider)
        {
            if (collider == null)
            {
                return false;
            }

            return collider.GetComponent<BowlSurfaceMarker>() != null;
        }
    }
}
