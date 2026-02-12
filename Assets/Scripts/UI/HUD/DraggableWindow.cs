using UnityEngine;
using UnityEngine.EventSystems;

namespace BockBock.UI.HUD
{
    public class DraggableWindow : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private RectTransform panelRectTransform;
        private Vector2 offset;

        private void Start()
        {
            panelRectTransform = GetComponentInParent<RectTransform>();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Calculate the offset between the panel's position and the mouse position
            // in the parent's coordinate space
            RectTransform parentRectTransform = panelRectTransform.parent as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                parentRectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 parentLocalPointerPosition);

            offset = panelRectTransform.anchoredPosition - parentLocalPointerPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            // Move the panel to follow the mouse
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                panelRectTransform.parent as RectTransform,
                eventData.position,
                eventData.pressEventCamera,
                out Vector2 parentLocalPointerPosition);

            panelRectTransform.anchoredPosition = parentLocalPointerPosition + offset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // Dragging is complete
        }
    }
}
