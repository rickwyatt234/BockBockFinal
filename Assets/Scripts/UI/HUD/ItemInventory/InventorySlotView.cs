using TMPro;
using UnityEngine;
using UnityEngine.UI;
using BockBock.Core.Databases.Items;

namespace BockBock.UI.HUD.ItemInventory
{
    public class InventorySlotView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text countText;

        public void Bind(ItemData item, int count)
        {
            bool empty = item == null || count <= 0;

            if (icon != null)
            {
                icon.enabled = !empty;
                icon.sprite = empty ? null : item.icon;
            }

            if (countText != null)
                countText.text = empty ? "" : count.ToString();
        }
    }
}
