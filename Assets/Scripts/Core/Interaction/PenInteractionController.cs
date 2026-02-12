using UnityEngine;
using UnityEngine.EventSystems;

using BockBock.Core.Framework;
using BockBock.UI.WorldElements.Tooltips;

namespace BockBock.Core.Interaction
{
    public enum PenToolMode
    {
        None,
        Pet,
        Strangle,
    }


    public class PenInteractionController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private ChickenHoverBubbleUI hoverBubble;
        [SerializeField] private ItemHoverBubbleUI hoverBubbleItem;

        [Header("Raycast")]
        [SerializeField] private LayerMask chickenMask;
        [SerializeField] private LayerMask foodMask;
        [SerializeField] private float maxDistance = 200f;

        [Header("Tool")]
        public PenToolMode CurrentMode { get; private set; } = PenToolMode.None;

        [SerializeField] private float petStressReducePerSecond = 0.20f;
        [SerializeField] private float strangleStressAddPerSecond = 0.35f;

        [Header("Optional daily caps")]
        [SerializeField] private float maxPetReductionPerDay = 0.25f;
        [SerializeField] private float maxStrangleIncreasePerDay = 0.25f;

        private BockBock.Chicken.Data.Chicken hoveredChicken;
        private FoodDrop hoveredFood;

        public void SetMode(PenToolMode mode) => CurrentMode = mode;
        public void ClearMode() => CurrentMode = PenToolMode.None;

        private static bool IsMouseOverGameView()
        {
            Vector3 mp = Input.mousePosition;
            return mp.x >= 0 && mp.y >= 0 && mp.x <= Screen.width && mp.y <= Screen.height;
        }

        private void Start()
        {
        }

        private void Update()
        {
            UpdateHover();

            // Chicken hover UI + interactions
            if (hoveredChicken != null)
            {
                if (hoverBubble != null)
                {
                    if (!hoverBubble.gameObject.activeSelf)
                        hoverBubble.gameObject.SetActive(true);

                    hoverBubble.UpdateChickenInfo(hoveredChicken);
                }

                // Tool hold (pet/strangle)
                if (Input.GetMouseButton(0))
                    ApplyToolTick(hoveredChicken, Time.deltaTime);
            }
            else
            {
                if (hoverBubble != null && hoverBubble.gameObject.activeSelf)
                    hoverBubble.gameObject.SetActive(false);
            }

            // Food hover UI
            if (hoveredFood != null) hoverBubbleItem?.Show(hoveredFood);
            else hoverBubbleItem?.Hide();
        }

        private void UpdateHover()
        {
            if (!IsMouseOverGameView() || UnityEngine.Camera.main == null)
            {
                hoveredChicken = null;
                hoveredFood = null;
                return;
            }

            // Don't raycast if pointer is over UI
            if (EventSystem.current.IsPointerOverGameObject())
            {
                hoveredChicken = null;
                hoveredFood = null;
                return;
            }

            Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);

            // Prefer chicken hover
            if (Physics.Raycast(ray, out RaycastHit hitChicken, maxDistance, chickenMask, QueryTriggerInteraction.Ignore))
            {
                var c = hitChicken.collider.GetComponentInParent<BockBock.Chicken.Data.Chicken>();
                if (c != null && !c.IsDead)
                {
                    hoveredChicken = c;
                    hoveredFood = null;
                    return;
                }
            }

            // Otherwise food hover
            if (Physics.Raycast(ray, out RaycastHit hitFood, maxDistance, foodMask, QueryTriggerInteraction.Ignore))
            {
                var f = hitFood.collider.GetComponentInParent<FoodDrop>();
                if (f != null)
                {
                    hoveredFood = f;
                    hoveredChicken = null;
                    return;
                }
            }

            hoveredChicken = null;
            hoveredFood = null;
        }

        private void ApplyToolTick(BockBock.Chicken.Data.Chicken c, float dt)
        {
            if (CurrentMode == PenToolMode.None) return;

            var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
            if (state == null) return;

            if (CurrentMode == PenToolMode.Pet)
            {
                float delta = petStressReducePerSecond * dt;

                if (maxPetReductionPerDay > 0f)
                {
                    state.petAppliedToday.TryGetValue(c.ChickenId, out float used);
                    float remaining = maxPetReductionPerDay - used;
                    if (remaining <= 0f) return;

                    delta = Mathf.Min(delta, remaining);
                    state.petAppliedToday[c.ChickenId] = used + delta;
                }

                c.ReduceStress(delta);
            }
            else if (CurrentMode == PenToolMode.Strangle)
            {
                float delta = strangleStressAddPerSecond * dt;

                if (maxStrangleIncreasePerDay > 0f)
                {
                    state.strangleAppliedToday.TryGetValue(c.ChickenId, out float used);
                    float remaining = maxStrangleIncreasePerDay - used;
                    if (remaining <= 0f) return;

                    delta = Mathf.Min(delta, remaining);
                    state.strangleAppliedToday[c.ChickenId] = used + delta;
                }

                c.AddStress(delta);
            }
        }
    }
}
