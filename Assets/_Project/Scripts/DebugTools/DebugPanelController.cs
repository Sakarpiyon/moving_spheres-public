using MovingShpheres.Core;
using MovingShpheres.Localization;
using MovingShpheres.Physics;
using UnityEngine;
using UnityEngine.UI;

namespace MovingShpheres.DebugTools
{
    public sealed class DebugPanelController : MonoBehaviour
    {
        [SerializeField] private BallPhysicsController ball;
        [SerializeField] private BowlTiltController bowlTiltController;
        [SerializeField] private Text speedText;
        [SerializeField] private Text angularVelocityText;
        [SerializeField] private Text massText;
        [SerializeField] private Text modeText;
        [SerializeField] private string speedLabelKey = "debug.speed";
        [SerializeField] private string angularVelocityLabelKey = "debug.angular_velocity";
        [SerializeField] private string massLabelKey = "debug.mass";
        [SerializeField] private string modeLabelKey = "experience.mode";

        private void Update()
        {
            if (ball != null)
            {
                if (speedText != null)
                {
                    speedText.text = Label(speedLabelKey) + ": " + ball.Speed.ToString("0.00");
                }

                if (angularVelocityText != null)
                {
                    angularVelocityText.text = Label(angularVelocityLabelKey) + ": " + ball.AngularSpeed.ToString("0.00");
                }

                if (massText != null)
                {
                    massText.text = Label(massLabelKey) + ": " + ball.Mass.ToString("0.00");
                }
            }

            if (modeText != null && bowlTiltController != null)
            {
                modeText.text = Label(modeLabelKey) + ": " + bowlTiltController.ActiveInputProviderName;
            }
        }

        public void ResetBall()
        {
            if (ball != null)
            {
                ball.ResetBall();
            }
        }

        public void CycleInputMode()
        {
            if (bowlTiltController != null)
            {
                bowlTiltController.CycleInputProvider();
            }
        }

        private static string Label(string key)
        {
            var localization = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<LocalizationManager>() : null;
            return localization != null ? localization.Get(key) : key;
        }
    }
}
