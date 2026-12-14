using UnityEngine;

namespace MovingShpheres.Physics
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Bowl Physics Profile")]
    public sealed class BowlPhysicsProfile : ScriptableObject
    {
        [Min(1f)] public float maxTiltAngle = 30f;
        [Min(0.01f)] public float screenPressureRadius = 0.38f;
        [Min(0f)] public float tiltStiffness = 14f;
        [Min(0f)] public float tiltDamping = 2.8f;
        [Min(0f)] public float pressureSmoothing = 5f;
        [Min(0f)] public float tiltAcceleration = 3.8f;
        [Min(0f)] public float yawGestureSensitivity = 1f;
        [Min(0f)] public float keyboardYawSpeed = 95f;
        [Min(0f)] public float yawAngularDamping = 0.55f;
        [Min(0f)] public float centerRestoringAcceleration = 4f;
        [Min(0f)] public float rimRestoringBoost = 2.7f;
        [Range(0f, 1f)] public float tangentialVelocityDamping = 0.18f;
        [Range(0f, 1f)] public float ballAngularDampingOnSurface = 0.22f;
        [Min(0f)] public float bowlSpinCoupling = 0.62f;
        [Min(0f)] public float bowlSpinOutwardAcceleration = 0.007f;
        [Min(0f)] public float gyroSensitivity = 1f;
        [Range(0f, 1f)] public float hybridGyroWeight = 0.4f;
    }
}
