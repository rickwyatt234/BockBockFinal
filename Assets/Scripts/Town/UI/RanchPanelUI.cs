using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Framework;
using BockBock.UI.HUD.EggInventory;

namespace BockBock.Town.UI
{
    public class RanchPanelUI : MonoBehaviour
    {
        [Header("UI - Common")]
        [SerializeField] private TextMeshProUGUI locationTitleText;
        [SerializeField] private TextMeshProUGUI playerMoneyText;
        [SerializeField] private TextMeshProUGUI feedbackText;

        [SerializeField] private Button confirmButton;
        [SerializeField] private Button backButton;

        [Header("Chicken Purchase Row (single SKU)")]
        [SerializeField] private TextMeshProUGUI chickenNameText;   // optional: "Chicken"
        [SerializeField] private TextMeshProUGUI chickenNextPriceText; // price of next chicken
        [SerializeField] private TextMeshProUGUI chickenQtyText;
        [SerializeField] private Button chickenMinusButton;
        [SerializeField] private Button chickenPlusButton;
        [SerializeField] private Button sellAllEggsButton;
        [SerializeField] private Button ReturnToPenButton;

        [Header("Totals")]
        [SerializeField] private TextMeshProUGUI totalText;

        [Header("Naming Popup")]
        [SerializeField] private ChickenNamingPopupUI namingPopup; // the panel you added

        [Header("Egg Inventory")]
        [SerializeField] private EggInventoryPanelUI eggInventoryPanel; // for selling eggs

        [Header("Pricing")]
        [SerializeField] private int baseChickenPrice = 50;
        [SerializeField] private int priceStepPerChickenOwned = 10;

        private int cartQty;

        private void Awake()
        {
            if (confirmButton != null) confirmButton.onClick.AddListener(OnConfirm);
            if (backButton != null) backButton.onClick.AddListener(OnBack);

            if (chickenPlusButton != null) chickenPlusButton.onClick.AddListener(() => { cartQty++; RefreshAll(); });
            if (chickenMinusButton != null) chickenMinusButton.onClick.AddListener(() => { cartQty = Mathf.Max(0, cartQty - 1); RefreshAll(); });
            if (sellAllEggsButton != null) sellAllEggsButton.onClick.AddListener(() =>
            {
                if (GameRoot.Instance != null)
                {
                    int earned = GameRoot.Instance.SellAllEggs();
                    if (feedbackText != null) feedbackText.text = $"Sold all eggs for {earned}!";
                    RefreshAll();
                }
            });
            if (ReturnToPenButton != null) ReturnToPenButton.onClick.AddListener(() =>
            {
                var root = GameRoot.Instance;
                if (root != null)
                {
                    root.GoToPen();
                }
            });
        }

        public void Open(string title = "Ranch")
        {
            if (locationTitleText != null) locationTitleText.text = title;

            cartQty = 0;
            if (feedbackText != null) feedbackText.text = "";

            if (eggInventoryPanel != null) eggInventoryPanel.gameObject.SetActive(true);

            RefreshAll();
            gameObject.SetActive(true);
        }

        private void RefreshAll()
        {
            var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
            int money = state != null ? state.money : 0;
            int owned = state != null && state.chickens != null ? state.chickens.Count : 0;

            if (playerMoneyText != null) playerMoneyText.text = "Your Money: " + money.ToString();

            int nextPrice = GetNextChickenPrice(owned, cartQty);
            int total = GetTotalChickenCost(owned, cartQty);

            if (chickenNameText != null) chickenNameText.text = "Chicken";
            if (chickenNextPriceText != null) chickenNextPriceText.text = nextPrice.ToString();
            if (chickenQtyText != null) chickenQtyText.text = cartQty.ToString();

            if (chickenMinusButton != null) chickenMinusButton.interactable = cartQty > 0;
            if (totalText != null) totalText.text = "Total: " + total.ToString();

            bool hasAny = cartQty > 0;
            bool canAfford = total <= money;
            if (confirmButton != null) confirmButton.interactable = hasAny && canAfford;

            if (feedbackText != null)
            {
                if (hasAny && !canAfford) feedbackText.text = "Not enough money.";
                else if (feedbackText.text == "Not enough money.") feedbackText.text = "";
            }
        }

        // Price of the *next* chicken (so UI feels responsive while adding)
        private int GetNextChickenPrice(int owned, int inCart)
        {
            int index = owned + inCart;
            return baseChickenPrice + priceStepPerChickenOwned * index;
        }

        // Total cost for buying 'qty' chickens, where each additional chicken costs more.
        private int GetTotalChickenCost(int owned, int qty)
        {
            int total = 0;
            for (int i = 0; i < qty; i++)
            {
                int index = owned + i;
                total += baseChickenPrice + priceStepPerChickenOwned * index;
            }
            return total;
        }

        private void OnConfirm()
        {
            var root = GameRoot.Instance;
            var state = root != null ? root.State : null;
            if (state == null)
            {
                if (feedbackText != null) feedbackText.text = "No run state.";
                return;
            }

            int owned = state.chickens != null ? state.chickens.Count : 0;
            int total = GetTotalChickenCost(owned, cartQty);
            if (cartQty <= 0 || total <= 0) return;

            if (state.money < total)
            {
                if (feedbackText != null) feedbackText.text = "Not enough money.";
                RefreshAll();
                return;
            }

            state.money -= total;

            // Add chickens to RunState + enqueue naming (if not skipped)
            ChickenPurchaseHelper.AddPurchasedChickensToRunState(state, cartQty);

            root.Save();

            cartQty = 0;
            if (feedbackText != null) feedbackText.text = "Purchased!";
            RefreshAll();

            // Show naming popup if needed
            if (namingPopup != null && !state.skipChickenNaming &&
                state.pendingChickenNameIds != null && state.pendingChickenNameIds.Count > 0)
            {
                namingPopup.gameObject.SetActive(true);
                namingPopup.Refresh();
            }
        }

        private void OnBack()
        {
            cartQty = 0;
            if (feedbackText != null) feedbackText.text = "";
            if (eggInventoryPanel != null) eggInventoryPanel.gameObject.SetActive(false);
            RefreshAll();
            gameObject.SetActive(false);
        }
    }
}
