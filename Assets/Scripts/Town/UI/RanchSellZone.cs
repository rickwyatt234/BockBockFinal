using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

using BockBock.Core.Framework;
using BockBock.UI.HUD.EggInventory;
using BockBock.EggSystem;

namespace BockBock.Town.UI
{
    public class RanchSellZone : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Optional UI Feedback")]
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField] private TMP_Text playerMoneyText;
        [SerializeField] private EggInventoryPanelUI eggInventoryPanel; // the panel inside the ranch

        [Header("Behavior")]
        [SerializeField] private bool clearFeedbackAfterSell = true;
        [SerializeField] private float feedbackClearDelay = 1.0f;

        private float feedbackTimer;

        private void Update()
        {
            if (!clearFeedbackAfterSell || feedbackText == null) return;
            if (feedbackTimer <= 0f) return;

            feedbackTimer -= Time.deltaTime;
            if (feedbackTimer <= 0f)
                feedbackText.text = "";
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (!EggDragContext.IsDragging) return;
            var archetypeId = EggDragContext.ArchetypeId;
            if (string.IsNullOrWhiteSpace(archetypeId)) return;

            var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
            if (state == null)
            {
                SetFeedback("No run state.");
                return;
            }

            if (TrySellOneEgg(state, archetypeId, out int payout))
            {
                SetFeedback(payout > 0 ? $"+${payout}" : "Sold.");
                RefreshMoneyAndEggUI();
            }
            else
            {
                SetFeedback("No egg to sell.");
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            // Optional: highlight zone (add visuals later)
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            // Optional: remove highlight
        }

        private void RefreshMoneyAndEggUI()
        {
            if (playerMoneyText != null)
            {
                var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
                playerMoneyText.text = state != null ? state.money.ToString() : "0";
            }

            eggInventoryPanel?.Refresh();
        }

        private void SetFeedback(string msg)
        {
            if (feedbackText == null) return;
            feedbackText.text = msg;
            if (clearFeedbackAfterSell)
                feedbackTimer = feedbackClearDelay;
        }


        private bool TrySellOneEgg(RunState state, string archetypeId, out int payout)
        {
            payout = 0;
            if (state == null || state.eggs == null) return false;
            if (string.IsNullOrWhiteSpace(archetypeId)) return false;

            for (int i = 0; i < state.eggs.Count; i++)
            {
                var rec = state.eggs[i];
                if (rec == null) continue;
                if (rec.eggArchetypeId != archetypeId) continue;

                // Worth is stored as float; convert to int currency for now.
                // If you want rounding instead: use Mathf.RoundToInt.
                float worth = rec.worth;
                payout = worth > 0f ? (int)worth : 0;

                state.eggs.RemoveAt(i);
                state.money += payout;
                state.todaySummary.moneyEarnedToday += payout;
                state.totalMoneyEarned += payout;
                return true;
            }

            return false;
        }
    }
}
