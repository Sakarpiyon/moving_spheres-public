using MovingShpheres.Physics;
using UnityEngine;

namespace MovingShpheres.Audio
{
    public sealed class RollingAudioController : MonoBehaviour
    {
        [SerializeField] private BallPhysicsController ball;
        [SerializeField] private AudioSource source;
        [SerializeField] private BallAudioProfile profile;
        [SerializeField] private float maxSpeedForVolume = 8f;

        private void Update()
        {
            if (ball == null || source == null || profile == null)
            {
                return;
            }

            if (source.clip != profile.rollingLoop)
            {
                source.clip = profile.rollingLoop;
                source.loop = true;
                source.Play();
            }

            var speed01 = Mathf.Clamp01(ball.Speed / maxSpeedForVolume);
            source.volume = speed01 * profile.baseVolume;
            source.pitch = profile.basePitch + speed01 * 0.35f;
        }
    }
}

