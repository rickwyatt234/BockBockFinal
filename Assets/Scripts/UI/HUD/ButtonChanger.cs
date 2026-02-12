using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace BockBock.UI.HUD
{
    //Changes sprite of button when pressed. Returns to original sprite when released.
    public class ButtonChanger : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private Sprite normalSprite;
        [SerializeField] private Sprite pressedSprite;
        private Button buttonImage;

        private void Awake()
        {
            buttonImage = GetComponent<Button>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (buttonImage != null && pressedSprite != null)
            {
                buttonImage.image.sprite = pressedSprite;
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (buttonImage != null && normalSprite != null)
            {
                buttonImage.image.sprite = normalSprite;
            }
        }
    }

}

