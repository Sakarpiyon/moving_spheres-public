using UnityEngine;

namespace MovingShpheres.Audio
{
    [CreateAssetMenu(menuName = "Moving Shpheres/Surface Audio Profile")]
    public sealed class SurfaceAudioProfile : ScriptableObject
    {
        public AudioClip contactLoop;
        public AudioClip[] impactClips;
        [Range(0f, 1f)] public float volumeMultiplier = 1f;
        [Range(0.25f, 3f)] public float pitchMultiplier = 1f;
    }
}

