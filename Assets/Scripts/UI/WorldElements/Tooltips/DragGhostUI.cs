using TMPro;
using UnityEngine;
using UnityEngine.UI;
////////////////////BROKEN//////////////////////
namespace BockBock.UI
{
    //Create a drag ghost UI element that copies the item being dragged and follows the mouse cursor when dragging an item. 
    public class DragGhostUI : MonoBehaviour
    {
        private RectTransform rectTransform;
        private CanvasGroup canvasGroup;
        private Image itemImage;
        private Canvas parentCanvas;
        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            canvasGroup = GetComponent<CanvasGroup>();
            itemImage = GetComponent<Image>();
            parentCanvas = GetComponentInParent<Canvas>();
            Hide();
        }
        private void Update()
        {
            if (canvasGroup.alpha > 0)
            {
                Vector2 position;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentCanvas.transform as RectTransform,
                    Input.mousePosition,
                    parentCanvas.worldCamera,
                    out position);
                rectTransform.anchoredPosition = position;
            }
        }
        public void Show(Sprite itemSprite)
        {
            itemImage.sprite = itemSprite;
            canvasGroup.alpha = 1;
            canvasGroup.blocksRaycasts = false;
        }
        public void Hide()
        {
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = false;
            itemImage.sprite = null;
        }
        
    }
}
