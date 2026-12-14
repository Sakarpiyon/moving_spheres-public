using UnityEngine;

namespace MovingShpheres.Audio
{
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource effectsSource;
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;

        public float MasterVolume
        {
            get { return masterVolume; }
            set { masterVolume = Mathf.Clamp01(value); }
        }

        public void PlayOneShot(AudioClip clip, float volume = 1f)
        {
            if (effectsSource != null && clip != null)
            {
                effectsSource.PlayOneShot(clip, volume * masterVolume);
            }
        }
    }
}

