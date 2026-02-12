using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        private readonly Dictionary<Sound, AudioSource> audioSources = new Dictionary<Sound, AudioSource>();


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (transform.parent != null) transform.SetParent(null, worldPositionStays: false);
            DontDestroyOnLoad(gameObject);
        }

        public void PlaySound(Sound sound)
        {

            if (!audioSources.TryGetValue(sound, out AudioSource audioSource))
                audioSource = AddAudioSource(sound);
            

            PlayAudioSource(audioSource);
        }

        private void PlayAudioSource(AudioSource audioSource)
        {
            if (audioSource.isPlaying)
                audioSource.Stop();

            audioSource.Play();
        }


        private AudioSource AddAudioSource(Sound sound)
        {
            //Create AudioSource component, set its properties based on the Sound ScriptableObject
            //Add it to the dictionary
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            
            audioSources[sound] = audioSource;
        
            audioSource.clip = sound.audioClip;
            audioSource.volume = sound.volume;
            audioSource.loop = sound.loop;

            return audioSource;
        }
    }
}
