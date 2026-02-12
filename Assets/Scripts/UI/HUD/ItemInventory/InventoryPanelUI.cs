using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Framework;
using BockBock.Core.Databases.Items;
using BockBock.Core.Interaction;

namespace BockBock.UI.HUD.ItemInventory
{
    public class InventoryPanelUI : MonoBehaviour
    {
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private Transform gridRoot;
        [SerializeField] private InventorySlotView slotPrefab;
        [SerializeField] private WorldDropper worldDropper;
        [SerializeField] private Button exitButton;

        private PenHUDController penHUDController;
        private InventorySlotDragHandler[] handlers;

        private void Awake()
        {
            penHUDController = FindFirstObjectByType<PenHUDController>();
            exitButton.onClick.AddListener(penHUDController.OnFeedButtonClicked);
            
            // Add draggable window functionality to this panel
            if (GetComponent<DraggableWindow>() == null)
            {
                gameObject.AddComponent<DraggableWindow>();
            }
        }
        private void OnEnable()
        {
            Rebuild();
            Refresh();
        }

        public void Refresh()
        {
            var state = GameRoot.Instance.State;
            for (int i = 0; i < handlers.Length; i++)
            {
                if (i >= state.inventory.Count)
                {
                    handlers[i].BindEmpty();
                    continue;
                }

                var stack = state.inventory[i];
                var item = itemDatabase != null ? itemDatabase.GetById(stack.itemId) : null;
                handlers[i].Bind(stack.itemId, item, stack.count);
            }
        }

        private void Rebuild()
        {
            foreach (Transform child in gridRoot)
                Destroy(child.gameObject);

            int slotCount = Mathf.Max(32, GameRoot.Instance.State.inventory.Count);
            handlers = new InventorySlotDragHandler[slotCount];

            for (int i = 0; i < slotCount; i++)
            {
                var v = Instantiate(slotPrefab, gridRoot);
                var h = v.gameObject.AddComponent<InventorySlotDragHandler>();
                h.Init(v, worldDropper);
                handlers[i] = h;
            }
        }
    }
}