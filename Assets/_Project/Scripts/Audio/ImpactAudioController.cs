using UnityEngine;

namespace MovingShpheres.Audio
{
    public sealed class ImpactAudioController : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private BallAudioProfile profile;
        [SerializeField] private float minImpactSpeed = 0.35f;

        private void OnCollisionEnter(Collision collision)
        {
            if (audioManager == null || profile == null || profile.impactClips == null || profile.impactClips.Length == 0)
            {
                return;
            }

            if (collision.relativeVelocity.magnitude < minImpactSpeed)
            {
                return;
            }

            int index = Random.Range(0, profile.impactClips.Length);
            audioManager.PlayOneShot(profile.impactClips[index], Mathf.Clamp01(collision.relativeVelocity.magnitude / 6f));
        }
    }
}

