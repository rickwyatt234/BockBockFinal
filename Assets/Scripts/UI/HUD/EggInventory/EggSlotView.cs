using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Databases.Eggs;

namespace BockBock.UI.HUD.EggInventory
{
    public class EggSlotView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text countText;

        public void Bind(EggArchetypeData egg, int count)
        {
            bool empty = egg == null || count <= 0;

            if (icon != null)
            {
                icon.enabled = !empty;
                icon.sprite = empty ? null : egg.icon;
            }

            if (countText != null)
                countText.text = empty ? "" : $"x{count}";
        }
    }
}
