using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Databases.Items;

namespace BockBock.Town.UI
{
    public class ShopItemDetailsUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject root; // panel root (can be this.gameObject)
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI descriptionText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private TextMeshProUGUI deltasText;

        [Header("Behavior")]
        [SerializeField] private bool hideWhenEmpty = false;
        [SerializeField] private string emptyTitle = "Select an item";
        [SerializeField] private string emptyBody = "";

        private void Awake()
        {
            if (root == null) root = gameObject;
        }

        public void Clear()
        {
            if (hideWhenEmpty)
            {
                root.SetActive(false);
                return;
            }

            root.SetActive(true);

            if (icon != null)
            {
                icon.enabled = false;
                icon.sprite = null;
            }

            if (titleText != null) titleText.text = emptyTitle;
            if (descriptionText != null) descriptionText.text = emptyBody;
            if (costText != null) costText.text = "";
            if (deltasText != null) deltasText.text = "";
        }

        public void Show(ItemData item)
        {
            if (item == null)
            {
                Clear();
                return;
            }

            root.SetActive(true);

            if (icon != null)
            {
                icon.sprite = item.icon;
                icon.enabled = item.icon != null;
            }

            if (titleText != null) titleText.text = item.displayName;
            if (descriptionText != null) descriptionText.text = item.description ?? "";
            if (costText != null) costText.text = $"Cost: {item.cost}";

            if (deltasText != null)
                deltasText.text = BuildDeltaText(item);
        }

        private string BuildDeltaText(ItemData item)
        {
            var sb = new StringBuilder();

            AppendDelta(sb, "Fullness", item.fullnessDelta);
            AppendDelta(sb, "Health", item.healthDelta);
            AppendDelta(sb, "Stress", item.stressDelta);
            AppendDelta(sb, "Entropy", item.entropyDelta);

            return sb.Length > 0 ? sb.ToString() : "No effects.";
        }

        private void AppendDelta(StringBuilder sb, string label, float delta)
        {
            if (Mathf.Approximately(delta, 0f)) return;

            // Use + for positive numbers.
            string sign = delta > 0f ? "+" : "";
            sb.Append(label).Append(": ").Append(sign).Append(delta.ToString("0.##")).AppendLine();
        }
    }
}
