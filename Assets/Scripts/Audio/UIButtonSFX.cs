using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BockBock.Audio
{
    public class UIButtonSFX : MonoBehaviour, ISubmitHandler, IPointerClickHandler
    {
        [SerializeField] private Sound buttonSound;
        [SerializeField] private VariableSound variableButtonSound;

        //If a variable sound is assigned, use that instead of the regular sound
        //Regular sound will be null in that case
        private Sound soundToPlay
        {
            get
            {
                if (variableButtonSound != null)
                {
                    //Create a temporary Sound object to hold the randomly selected clip
                    Sound tempSound = ScriptableObject.CreateInstance<Sound>();
                    tempSound.audioClip = variableButtonSound.GetRandomClip();
                    tempSound.volume = variableButtonSound.volume;
                    tempSound.loop = variableButtonSound.loop;
                    return tempSound;
                }
                return buttonSound;
            }
        }
        //When the button is selected, play the sound (left click or gamepad)
        public void OnSubmit(BaseEventData eventData)
        {
            
            AudioManager.Instance.PlaySound(soundToPlay);
            //Debug.Log("Button Submit Sound Played");
        } 
        public void OnPointerClick(PointerEventData eventData)
        {
            AudioManager.Instance.PlaySound(soundToPlay);
            //Debug.Log("Button Click Sound Played");
        }
    }
}
