using MovingShpheres.Physics;
using UnityEngine;
using UnityEngine.UI;

namespace MovingShpheres.UI
{
    public sealed class ExperienceUIController : MonoBehaviour
    {
        [SerializeField] private BallPhysicsController ball;
        [SerializeField] private BowlTiltController bowlTiltController;
        [SerializeField] private Button restartButton;
        [SerializeField] private float escapedDistance = 5.2f;
        [SerializeField] private float escapedHeight = -3f;
        [SerializeField] private bool showRestartOnlyWhenEscaped;

        private void Start()
        {
            ResolveRuntimeReferences();

            UpdateRestartButton(!showRestartOnlyWhenEscaped);
        }

        private void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.R) || RestartButtonClickedDirectly())
            {
                ResetExperience();
                return;
            }

            if (!showRestartOnlyWhenEscaped || ball == null)
            {
                return;
            }

            UpdateRestartButton(IsBallEscaped());
        }

        public void ResetExperience()
        {
            ResolveRuntimeReferences();

            if (ball != null)
            {
                ball.ResetBall();
            }

            if (bowlTiltController != null)
            {
                bowlTiltController.ResetTilt();
            }

            UpdateRestartButton(!showRestartOnlyWhenEscaped);
            Debug.Log("Moving Shpheres restart requested.");
        }

        public void CycleInputMode()
        {
            if (bowlTiltController != null)
            {
                bowlTiltController.CycleInputProvider();
            }
        }

        public void SetBowlTiltController(BowlTiltController controller)
        {
            bowlTiltController = controller;
        }

        public void SetRestartButton(Button button)
        {
            restartButton = button;
        }

        private bool IsBallEscaped()
        {
            var position = ball.transform.position;
            var horizontal = new Vector2(position.x, position.z).magnitude;
            return horizontal > escapedDistance || position.y < escapedHeight;
        }

        private void UpdateRestartButton(bool visible)
        {
            if (restartButton != null && restartButton.gameObject.activeSelf != visible)
            {
                restartButton.gameObject.SetActive(visible);
            }
        }

        private void ResolveRuntimeReferences()
        {
            if (ball == null)
            {
                var ballObject = GameObject.Find("Prototype Steel Ball");
                if (ballObject != null)
                {
                    ball = ballObject.GetComponent<BallPhysicsController>();
                }
            }

            if (bowlTiltController == null)
            {
                bowlTiltController = FindAnyObjectByType<BowlTiltController>();
            }

            if (restartButton == null)
            {
                var restartObject = GameObject.Find("Restart Button");
                if (restartObject != null)
                {
                    restartButton = restartObject.GetComponent<Button>();
                }
            }

            if (restartButton != null)
            {
                restartButton.onClick.RemoveListener(ResetExperience);
                restartButton.onClick.AddListener(ResetExperience);
            }
        }

        private bool RestartButtonClickedDirectly()
        {
            if (restartButton == null || !restartButton.gameObject.activeInHierarchy)
            {
                return false;
            }

            if (!UnityEngine.Input.GetMouseButtonUp(0))
            {
                return false;
            }

            var rect = restartButton.GetComponent<RectTransform>();
            return rect != null && RectTransformUtility.RectangleContainsScreenPoint(rect, UnityEngine.Input.mousePosition);
        }
    }
}
