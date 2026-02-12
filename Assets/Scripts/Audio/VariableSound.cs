using UnityEngine;

namespace BockBock.Audio
{
    [CreateAssetMenu(fileName = "VariableSound", menuName = "VariableSound")]
    //Sounds with more than 1 variation (different audio clips to choose from)
    // e.g., different footstep sounds
    // Selection sounds for clicks
    //One random clip is chosen each time the sound is played
    public class VariableSound : ScriptableObject
    {
        public AudioClip[] audioClips;
        [Range(0f, 1f)] public float volume = 1f;
        public bool loop = false;

        public AudioClip GetRandomClip()
        {
            if (audioClips == null || audioClips.Length == 0)
            {
                Debug.LogWarning("VariableSound has no audio clips assigned.");
                return null;
            }
            int index = Random.Range(0, audioClips.Length);
            return audioClips[index];
        }
    }
}

