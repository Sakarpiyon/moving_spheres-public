using MovingShpheres.Physics;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MovingShpheres.Input
{
    public sealed class BowlTouchInputProvider : MonoBehaviour, IBowlInputProvider
    {
        [SerializeField] private Camera inputCamera;
        [SerializeField] private BowlPhysicsProfile profile;

        private Vector2 targetPressure;
        private float yawVelocity;
        private Vector2 lastPrimaryGestureVector;
        private Vector2 lastYawGestureVector;
        private bool tiltDragging;
        private bool yawDragging;
        private bool keyboardYawActive;

        public Vector2 TargetPressure { get { return targetPressure; } }
        public float YawVelocity { get { return yawVelocity; } }
        public bool IsYawActive { get { return yawDragging || keyboardYawActive; } }

        private void Awake()
        {
            if (inputCamera == null)
            {
                inputCamera = Camera.main;
            }
        }

        public void SetCamera(Camera nextCamera)
        {
            inputCamera = nextCamera;
        }

        public void SetProfile(BowlPhysicsProfile nextProfile)
        {
            profile = nextProfile;
        }

        public void Tick()
        {
            if (profile == null)
            {
                targetPressure = Vector2.zero;
                yawVelocity = 0f;
                return;
            }

            UpdatePointerInput();

            keyboardYawActive = false;
            UpdateYawInput();

            if (!tiltDragging)
            {
                targetPressure = Vector2.zero;
            }
        }

        private void UpdatePointerInput()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                if (IsPointerOverUi())
                {
                    tiltDragging = false;
                    return;
                }

                tiltDragging = true;
                lastPrimaryGestureVector = GetScreenCenterVector(UnityEngine.Input.mousePosition);
                UpdatePressureFromPointer(UnityEngine.Input.mousePosition);
                return;
            }

            if (UnityEngine.Input.GetMouseButtonUp(0))
            {
                tiltDragging = false;
                return;
            }

            if (!tiltDragging)
            {
                return;
            }

            UpdatePressureFromPointer(UnityEngine.Input.mousePosition);
            UpdatePrimarySpinFromPointer(UnityEngine.Input.mousePosition);
        }

        private void UpdatePrimarySpinFromPointer(Vector2 pointerPosition)
        {
            var gestureVector = GetScreenCenterVector(pointerPosition);
            if (gestureVector.sqrMagnitude < 64f || lastPrimaryGestureVector.sqrMagnitude < 64f)
            {
                lastPrimaryGestureVector = gestureVector;
                return;
            }

            float signedAngle = Vector2.SignedAngle(lastPrimaryGestureVector, gestureVector);
            lastPrimaryGestureVector = gestureVector;
            yawVelocity = -signedAngle * profile.yawGestureSensitivity / Mathf.Max(Time.deltaTime, 0.0001f);
        }

        private void UpdateYawInput()
        {
            float keyboardYaw = 0f;
            if (UnityEngine.Input.GetKey(KeyCode.Q))
            {
                keyboardYaw -= 1f;
            }

            if (UnityEngine.Input.GetKey(KeyCode.E))
            {
                keyboardYaw += 1f;
            }

            if (Mathf.Abs(keyboardYaw) > 0f)
            {
                keyboardYawActive = true;
                yawVelocity = keyboardYaw * profile.keyboardYawSpeed;
            }

            if (UnityEngine.Input.GetMouseButtonDown(1))
            {
                if (IsPointerOverUi())
                {
                    yawDragging = false;
                    return;
                }

                yawDragging = true;
                lastYawGestureVector = GetScreenCenterVector(UnityEngine.Input.mousePosition);
                return;
            }

            if (UnityEngine.Input.GetMouseButtonUp(1))
            {
                yawDragging = false;
                return;
            }

            if (!yawDragging)
            {
                return;
            }

            var gestureVector = GetScreenCenterVector(UnityEngine.Input.mousePosition);
            if (gestureVector.sqrMagnitude < 64f || lastYawGestureVector.sqrMagnitude < 64f)
            {
                lastYawGestureVector = gestureVector;
                return;
            }

            float signedAngle = Vector2.SignedAngle(lastYawGestureVector, gestureVector);
            lastYawGestureVector = gestureVector;
            yawVelocity = -signedAngle * profile.yawGestureSensitivity / Mathf.Max(Time.deltaTime, 0.0001f);
        }

        private static bool IsPointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private static Vector2 GetScreenCenterVector(Vector2 pointerPosition)
        {
            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            return pointerPosition - screenCenter;
        }

        private void UpdatePressureFromPointer(Vector2 pointerPosition)
        {
            if (inputCamera == null || profile == null)
            {
                return;
            }

            var screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            var screenRadius = Mathf.Max(1f, Mathf.Min(Screen.width, Screen.height) * profile.screenPressureRadius);
            var screenPressure = Vector2.ClampMagnitude((pointerPosition - screenCenter) / screenRadius, 1f);

            var cameraRight = Vector3.ProjectOnPlane(inputCamera.transform.right, Vector3.up).normalized;
            var cameraForward = Vector3.ProjectOnPlane(inputCamera.transform.forward, Vector3.up).normalized;
            var worldPressure = cameraRight * screenPressure.x + cameraForward * screenPressure.y;
            targetPressure = Vector2.ClampMagnitude(new Vector2(worldPressure.x, worldPressure.z), 1f);
        }
    }
}
