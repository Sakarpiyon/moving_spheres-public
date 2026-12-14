using UnityEngine;

namespace MovingShpheres.Physics
{
    public sealed class BowlBallCoupling : MonoBehaviour
    {
        [SerializeField] private Transform bowlRoot;
        [SerializeField] private BallPhysicsController ball;
        [SerializeField] private BowlPhysicsProfile profile;

        public void SetBowlRoot(Transform nextBowlRoot)
        {
            bowlRoot = nextBowlRoot;
        }

        public void SetBall(BallPhysicsController nextBall)
        {
            ball = nextBall;
        }

        public void SetProfile(BowlPhysicsProfile nextProfile)
        {
            profile = nextProfile;
        }

        public void TickPhysics(Vector2 currentPressure, float yawVelocity)
        {
            if (profile == null || ball == null || ball.Body == null)
            {
                return;
            }

            ball.Body.WakeUp();

            if (!ball.IsTouchingSurface)
            {
                return;
            }

            var acceleration = new Vector3(currentPressure.x, 0f, currentPressure.y) * UnityEngine.Physics.gravity.magnitude * profile.tiltAcceleration;
            ball.Body.AddForce(acceleration, ForceMode.Acceleration);
            ApplyCenterRestoringForce();
            ApplySurfaceMotionDamping();
            ApplyBowlSpinCoupling(yawVelocity);
        }

        private void ApplyCenterRestoringForce()
        {
            if (bowlRoot == null)
            {
                return;
            }

            var offset = ball.Body.position - bowlRoot.position;
            var radial = new Vector3(offset.x, 0f, offset.z);
            float distance = radial.magnitude;
            if (distance <= 0.001f)
            {
                return;
            }

            float rimFactor = Mathf.InverseLerp(1.2f, 3.35f, distance);
            float acceleration = profile.centerRestoringAcceleration * distance * Mathf.Lerp(1f, profile.rimRestoringBoost, rimFactor);
            ball.Body.AddForce(-radial.normalized * acceleration, ForceMode.Acceleration);
        }

        private void ApplySurfaceMotionDamping()
        {
            if (bowlRoot == null)
            {
                return;
            }

            var body = ball.Body;
            var offset = body.position - bowlRoot.position;
            var radial = new Vector3(offset.x, 0f, offset.z);
            if (radial.sqrMagnitude <= 0.0001f)
            {
                return;
            }

            var radialDirection = radial.normalized;
            var horizontalVelocity = new Vector3(body.linearVelocity.x, 0f, body.linearVelocity.z);
            var tangentialVelocity = horizontalVelocity - Vector3.Project(horizontalVelocity, radialDirection);
            body.AddForce(-tangentialVelocity * profile.tangentialVelocityDamping, ForceMode.Acceleration);
            body.angularVelocity *= Mathf.Exp(-profile.ballAngularDampingOnSurface * Time.fixedDeltaTime);
        }

        private void ApplyBowlSpinCoupling(float yawVelocity)
        {
            if (bowlRoot == null || Mathf.Abs(yawVelocity) <= 0.01f)
            {
                return;
            }

            var body = ball.Body;
            var offset = body.position - bowlRoot.position;
            var radial = new Vector3(offset.x, 0f, offset.z);
            float distance = radial.magnitude;
            if (distance <= 0.001f)
            {
                return;
            }

            var radialDirection = radial / distance;
            var tangentialDirection = Vector3.Cross(Vector3.up, radialDirection) * Mathf.Sign(yawVelocity);
            float spinSpeed = Mathf.Abs(yawVelocity) * Mathf.Deg2Rad;
            float tangentialAcceleration = spinSpeed * distance * profile.bowlSpinCoupling;
            float outwardAcceleration = spinSpeed * spinSpeed * distance * profile.bowlSpinOutwardAcceleration;

            body.AddForce(tangentialDirection * tangentialAcceleration, ForceMode.Acceleration);
            body.AddForce(radialDirection * outwardAcceleration, ForceMode.Acceleration);
            body.AddTorque(tangentialDirection * tangentialAcceleration * 0.08f, ForceMode.Acceleration);
        }
    }
}
