using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Databases.Items;

namespace BockBock.Town.UI
{
    public class ShopItemRowUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI priceText;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private Button minusButton;
        [SerializeField] private Button plusButton;

        private ItemData item;
        private System.Action<ItemData> onPlus;
        private System.Action<ItemData> onMinus;
        private System.Action<ItemData> onSelected;

        public void Bind(ItemData item, int qty, System.Action<ItemData> onPlus, System.Action<ItemData> onMinus, System.Action<ItemData> onSelected)
        {
            this.item = item;
            this.onPlus = onPlus;
            this.onMinus = onMinus;
            this.onSelected = onSelected;
            nameText.text = item != null ? item.displayName : "(null)";
            priceText.text = item != null ? item.cost.ToString() : "0";

            SetQuantity(qty);

            minusButton.onClick.RemoveAllListeners();
            plusButton.onClick.RemoveAllListeners();

            minusButton.onClick.AddListener(() => this.onMinus?.Invoke(this.item));
            plusButton.onClick.AddListener(() => this.onPlus?.Invoke(this.item));

            var btn = GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => this.onSelected?.Invoke(this.item));
            }
        }

        public void SetQuantity(int qty)
        {
            quantityText.text = qty.ToString();
            minusButton.interactable = qty > 0;
        }
    }
}
