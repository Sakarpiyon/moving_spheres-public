using UnityEngine;

namespace MovingShpheres.Haptics
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Haptic Profile")]
    public sealed class HapticProfile : ScriptableObject
    {
        [Range(0f, 1f)] public float rollingIntensity = 0.2f;
        [Range(0f, 1f)] public float impactIntensity = 0.6f;
    }
}

