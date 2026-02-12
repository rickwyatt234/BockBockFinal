using UnityEngine;

namespace BockBock.Audio
{
    [CreateAssetMenu(fileName = "Sound", menuName = "Sound")]
    public class Sound : ScriptableObject
    {
        public AudioClip audioClip;
        [Range(0f, 1f)] public float volume = 1f;
        public bool loop = false;
    }
}

