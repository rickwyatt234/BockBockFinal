using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Framework;
using BockBock.Core.Databases.Items;
using BockBock.Core.Databases.Locations;

namespace BockBock.Town.UI
{
    public class ShopPanelUI : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private ItemDatabase itemDatabase;

        [Header("UI")]
        [SerializeField] private TextMeshProUGUI locationTitleText;
        [SerializeField] private TextMeshProUGUI totalText;
        [SerializeField] private TextMeshProUGUI playerMoneyText;
        [SerializeField] private TextMeshProUGUI playerFeedbackText;
        [SerializeField] private ShopItemDetailsUI detailsUI;

        [SerializeField] private Button confirmButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button returnToPenButton;

        [Header("Scroll List")]
        [SerializeField] private Transform contentRoot;
        [SerializeField] private ShopItemRowUI rowPrefab;

        private LocationData currentLocation;
        private List<ItemData> catalog = new();

        // itemId -> quantity in cart
        private readonly Dictionary<string, int> cart = new();
        // itemId -> row instance
        private readonly Dictionary<string, ShopItemRowUI> rows = new();

        private void Awake()
        {
            confirmButton.onClick.AddListener(OnConfirm);
            backButton.onClick.AddListener(OnBack);
            if (returnToPenButton != null) returnToPenButton.onClick.AddListener(() =>
            {
                var root = GameRoot.Instance;
                if (root != null)
                {
                    root.GoToPen();
                }
            });
        }

        /// <summary>
        /// Call this when opening the panel.
        /// </summary>
        public void Open(LocationData location)
        {
            currentLocation = location;
            playerFeedbackText.text = "";

            locationTitleText.text = currentLocation != null ? currentLocation.displayName : "Shop";

            catalog = ShopCatalogHelper.GetItemsForLocation(itemDatabase, currentLocation);

            RebuildRows();
            ClearCart();
            RefreshMoneyAndTotal();
            gameObject.SetActive(true);

            Debug.Log($"[ShopPanelUI] Open location={(location != null ? location.displayName : "NULL")}");
            Debug.Log($"[ShopPanelUI] dbItems={(itemDatabase != null && itemDatabase.items != null ? itemDatabase.items.Count : -1)} acceptedTags={(location != null && location.acceptedTags != null ? location.acceptedTags.Count : -1)} catalog={catalog.Count}");
        }

        private void RebuildRows()
        {
            foreach (Transform child in contentRoot)
                Destroy(child.gameObject);

            rows.Clear();

            for (int i = 0; i < catalog.Count; i++)
            {
                var item = catalog[i];
                if (item == null || string.IsNullOrWhiteSpace(item.id)) continue;

                var row = Instantiate(rowPrefab, contentRoot);
                rows[item.id] = row;

                int qty = GetCartQty(item.id);
                row.Bind(item, qty, OnPlusClicked, OnMinusClicked, OnItemSelected);
            }
        }

        private void OnPlusClicked(ItemData item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.id)) return;
            SetCartQty(item.id, GetCartQty(item.id) + 1);
            RefreshRow(item.id);
            RefreshMoneyAndTotal();
        }

        private void OnMinusClicked(ItemData item)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.id)) return;
            SetCartQty(item.id, Mathf.Max(0, GetCartQty(item.id) - 1));
            RefreshRow(item.id);
            RefreshMoneyAndTotal();
        }

        private void OnItemSelected(ItemData item)
        {
            detailsUI?.Show(item);
        }

        private int GetCartQty(string itemId)
        {
            return cart.TryGetValue(itemId, out var q) ? q : 0;
        }

        private void SetCartQty(string itemId, int qty)
        {
            if (qty <= 0) cart.Remove(itemId);
            else cart[itemId] = qty;
        }

        private void RefreshRow(string itemId)
        {
            if (!rows.TryGetValue(itemId, out var row)) return;
            row.SetQuantity(GetCartQty(itemId));
        }

        private void RefreshMoneyAndTotal()
        {
            var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
            int money = state != null ? state.money : 0;

            int total = ComputeCartTotal();
            playerMoneyText.text = money.ToString();
            totalText.text = total.ToString();

            bool canAfford = total <= money;
            bool hasAnything = total > 0;

            confirmButton.interactable = hasAnything && canAfford;

            if (hasAnything && !canAfford)
                playerFeedbackText.text = "Not enough money.";
            else
                playerFeedbackText.text = "";
        }

        private int ComputeCartTotal()
        {
            int total = 0;

            for (int i = 0; i < catalog.Count; i++)
            {
                var item = catalog[i];
                if (item == null || string.IsNullOrWhiteSpace(item.id)) continue;

                int qty = GetCartQty(item.id);
                if (qty <= 0) continue;

                total += item.cost * qty;
            }

            return total;
        }

        private void OnConfirm()
        {
            var root = GameRoot.Instance;
            var state = root != null ? root.State : null;
            if (state == null)
            {
                playerFeedbackText.text = "No run state.";
                return;
            }

            int total = ComputeCartTotal();
            if (total <= 0) return;

            if (state.money < total)
            {
                playerFeedbackText.text = "Not enough money.";
                RefreshMoneyAndTotal();
                return;
            }

            // Spend money
            state.money -= total;
            // Update money spent/earned stats
            state.todaySummary.moneySpentToday += total;
            state.totalMoneySpent += total;

            // Add items to inventory
            for (int i = 0; i < catalog.Count; i++)
            {
                var item = catalog[i];
                if (item == null || string.IsNullOrWhiteSpace(item.id)) continue;

                int qty = GetCartQty(item.id);
                if (qty <= 0) continue;

                InventoryHelper.Add(state.inventory, item.id, qty);
            }

            ClearCart();
            playerFeedbackText.text = "Purchased!";
            RefreshMoneyAndTotal();
        }

        private void OnBack()
        {
            ClearCart();
            playerFeedbackText.text = "";
            gameObject.SetActive(false);
            detailsUI?.Clear();
        }

        private void ClearCart()
        {
            cart.Clear();

            foreach (var kvp in rows)
                kvp.Value.SetQuantity(0);

            totalText.text = "0";
            confirmButton.interactable = false;
        }
    }
}
