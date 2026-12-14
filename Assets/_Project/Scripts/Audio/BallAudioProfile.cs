using UnityEngine;

namespace MovingShpheres.Audio
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Ball Audio Profile")]
    public sealed class BallAudioProfile : ScriptableObject
    {
        public AudioClip rollingLoop;
        public AudioClip[] impactClips;
        [Range(0f, 1f)] public float baseVolume = 0.6f;
        [Range(0.25f, 3f)] public float basePitch = 1f;
    }
}

