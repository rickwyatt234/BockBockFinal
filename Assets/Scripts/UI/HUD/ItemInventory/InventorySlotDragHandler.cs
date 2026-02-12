using UnityEngine;
using UnityEngine.EventSystems;

using BockBock.Core.Databases.Items;
using BockBock.Core.Framework;
using BockBock.Core.Interaction;

namespace BockBock.UI.HUD.ItemInventory
{
    public class InventorySlotDragHandler : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        private InventorySlotView view;
        private WorldDropper worldDropper;
        private DragGhostUI dragGhost;

        private string itemId;
        private bool dragging;

        private ItemData hoverItem;
        private int hoverCount;

        public void Init(InventorySlotView v, WorldDropper dropper, DragGhostUI ghost = null)
        {
            view = v;
            worldDropper = dropper;
            dragGhost = ghost;
        }

        public void Bind(string bindItemId, ItemData itemData, int count)
        {
            itemId = bindItemId;

            view.Bind(itemData, count);

            hoverItem = itemData;
            hoverCount = count;
        }

        public void BindEmpty()
        {
            itemId = null;

            view.Bind(null, 0);

            hoverItem = null;
            hoverCount = 0;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (dragging) return;
            if (hoverItem == null || hoverCount <= 0) return;

            TooltipUI.Instance?.Show(hoverItem, hoverCount);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            TooltipUI.Instance?.Hide();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (string.IsNullOrWhiteSpace(itemId)) return;

            int c = InventoryHelper.GetCount(GameRoot.Instance.State.inventory, itemId);
            if (c <= 0) return;

            dragging = true;
            TooltipUI.Instance?.Hide();

            if (dragGhost != null && hoverItem != null)
            {
                dragGhost.Show(hoverItem.icon);
            }
        }

        public void OnDrag(PointerEventData eventData) { }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;
            dragging = false;

            dragGhost?.Hide();

            if (worldDropper != null && worldDropper.TryDropToWorld(itemId, eventData.position, out _))
            {
                InventoryHelper.Remove(GameRoot.Instance.State.inventory, itemId, 1);
                GameRoot.Instance.Save();
                GetComponentInParent<InventoryPanelUI>()?.Refresh();
            }
        }
    }
}
