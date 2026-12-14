using UnityEngine;

namespace MovingShpheres.Physics
{
    [RequireComponent(typeof(BowlTiltRig))]
    [RequireComponent(typeof(BowlBallCoupling))]
    public sealed class BowlTiltController : MonoBehaviour
    {
        [SerializeField] private Transform bowlRoot;
        [SerializeField] private Rigidbody bowlBody;
        [SerializeField] private BallPhysicsController ball;
        [SerializeField] private BowlPhysicsProfile profile;

        private BowlTiltRig tiltRig;
        private BowlBallCoupling ballCoupling;

        private void Awake()
        {
            tiltRig = GetComponent<BowlTiltRig>();
            ballCoupling = GetComponent<BowlBallCoupling>();

            tiltRig.SetBowlRoot(bowlRoot);
            tiltRig.SetBowlBody(bowlBody);
            tiltRig.SetProfile(profile);
            ballCoupling.SetBowlRoot(bowlRoot);
            ballCoupling.SetBall(ball);
            ballCoupling.SetProfile(profile);
        }

        private void Update()
        {
            tiltRig.TickInput();
        }

        private void FixedUpdate()
        {
            tiltRig.TickPhysics();
            ballCoupling.TickPhysics(tiltRig.CurrentPressure, tiltRig.YawVelocity);
        }

        public void ResetTilt()
        {
            tiltRig.ResetTilt();
        }

        public void CycleInputProvider()
        {
            tiltRig.CycleInputProvider();
        }

        public string ActiveInputProviderName
        {
            get { return tiltRig.ActiveInputProviderName; }
        }

        public void SetBall(BallPhysicsController nextBall)
        {
            ball = nextBall;
            if (ballCoupling != null)
            {
                ballCoupling.SetBall(ball);
            }
        }

        public void SetBowlBody(Rigidbody nextBowlBody)
        {
            bowlBody = nextBowlBody;
            if (tiltRig != null)
            {
                tiltRig.SetBowlBody(bowlBody);
            }
        }

        public void SetProfile(BowlPhysicsProfile nextProfile)
        {
            profile = nextProfile;
            if (tiltRig != null)
            {
                tiltRig.SetProfile(profile);
            }

            if (ballCoupling != null)
            {
                ballCoupling.SetProfile(profile);
            }
        }
    }
}
