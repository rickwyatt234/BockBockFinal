using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Databases.Eggs;
using BockBock.Core.Framework;

namespace BockBock.UI.HUD.EggInventory
{
    public class EggInventoryPanelUI : MonoBehaviour
    {
        [SerializeField] private EggArchetypeDatabase eggDatabase;
        [SerializeField] private Transform gridRoot;
        [SerializeField] private EggSlotView slotPrefab;
        [SerializeField] private Button collectEggsButton;
        [SerializeField] private Button exitButton;

        private PenHUDController penHUDController;
        private EggSlotDragHandler[] handlers;

        private void Awake()
        {
            penHUDController = FindFirstObjectByType<PenHUDController>();
            collectEggsButton.onClick.AddListener(() =>
            {
                if (GameRoot.Instance != null)
                {
                    GameRoot.Instance.CollectAllEggs();
                    Refresh();
                }
            });

            exitButton.onClick.AddListener(() =>
            {
                if (penHUDController != null)
                    penHUDController.OnCollectEggsButtonClicked();
            });
            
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
            if (GameRoot.Instance == null || GameRoot.Instance.State == null)
                return;

            var stacks = EggStackHelper.BuildStacks(GameRoot.Instance.State.eggs);

            for (int i = 0; i < handlers.Length; i++)
            {
                if (i >= stacks.Count)
                {
                    handlers[i].BindEmpty();
                    continue;
                }

                var s = stacks[i];
                var egg = eggDatabase != null ? eggDatabase.GetById(s.archetypeId) : null;
                handlers[i].Bind(s.archetypeId, egg, s.count, s.totalWorth);
            }

            //Debug.Log($"eggs={GameRoot.Instance.State.eggs.Count}, eggsToCollect={GameRoot.Instance.State.eggsToCollect.Count}", this);
            //Disable collect button if no eggs to collect
            if (collectEggsButton != null)
                collectEggsButton.interactable = GameRoot.Instance.State.eggsToCollect != null
                && GameRoot.Instance.State.eggsToCollect.Count > 0;
        }

        private void Rebuild()
        {
            foreach (Transform child in gridRoot) Destroy(child.gameObject);

            int slotCount = 32;
            handlers = new EggSlotDragHandler[slotCount];

            for (int i = 0; i < slotCount; i++)
            {
                var v = Instantiate(slotPrefab, gridRoot);
                var h = v.gameObject.AddComponent<EggSlotDragHandler>();
                h.Init(v);
                handlers[i] = h;
            }
        }

    }
}
