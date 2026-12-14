using UnityEngine;

namespace MovingShpheres.Physics
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Physics Profile")]
    public sealed class PhysicsProfile : ScriptableObject
    {
        [Min(0.01f)] public float mass = 0.25f;
        [Min(0f)] public float drag = 0.03f;
        [Min(0f)] public float angularDrag = 0.02f;
        [Range(0f, 1f)] public float bounciness = 0.15f;
        [Range(0f, 1f)] public float dynamicFriction = 0.2f;
        [Range(0f, 1f)] public float staticFriction = 0.2f;
    }
}

