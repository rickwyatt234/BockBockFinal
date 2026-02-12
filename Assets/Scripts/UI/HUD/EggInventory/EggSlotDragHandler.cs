using UnityEngine;
using UnityEngine.EventSystems;

using BockBock.Core.Databases.Eggs;
using BockBock.EggSystem;

namespace BockBock.UI.HUD.EggInventory
{
    public class EggSlotDragHandler : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        private EggSlotView view;

        private string archetypeId;
        private EggArchetypeData hoverEgg;
        private int hoverCount;
        private float hoverWorth;

        private bool dragging;

        public void Init(EggSlotView v)
        {
            view = v;
        }

        public void Bind(string id, EggArchetypeData egg, int count, float totalWorth)
        {
            archetypeId = id;
            hoverEgg = egg;
            hoverCount = count;
            hoverWorth = totalWorth;

            view.Bind(egg, count);
        }

        public void BindEmpty()
        {
            archetypeId = null;
            hoverEgg = null;
            hoverCount = 0;
            hoverWorth = 0f;

            view.Bind(null, 0);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (dragging) return;
            if (hoverEgg == null || hoverCount <= 0) return;

            TooltipUI.Instance?.ShowEgg(hoverEgg, hoverCount, hoverWorth);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            TooltipUI.Instance?.Hide();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (hoverEgg == null || hoverCount <= 0) return;

            dragging = true;
            TooltipUI.Instance?.Hide();

            // NEW: publish payload for drop targets
            EggDragContext.Begin(archetypeId, 1);
        }

        public void OnDrag(PointerEventData eventData)
        {
            // DragGhostUI follows mouse in its own Update
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;
            dragging = false;

            // NEW: clear payload
            EggDragContext.End();
        }
    }
}
