using UnityEngine;

namespace KanadeviaProject.Flute
{
    public class SEManager : MonoBehaviour
    {
        [SerializeField] private AudioSource _seSource;
        [SerializeField] private float volume = 1f;

        public void PlaySE(AudioClip clip)
        {
            _seSource.PlayOneShot(clip, volume);
        }
    }
}
