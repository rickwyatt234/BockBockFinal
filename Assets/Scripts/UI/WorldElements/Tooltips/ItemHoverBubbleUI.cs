using TMPro;
using UnityEngine;

using BockBock.Core.Databases.Items;
using BockBock.Core.Interaction;

namespace BockBock.UI.WorldElements.Tooltips
{
    public class ItemHoverBubbleUI : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private TextMeshProUGUI itemNameText;

        [Header("Data")]
        [Tooltip("Used to look up ItemData from FoodDrop.ItemId")]
        [SerializeField] private ItemDatabase itemDatabase;

        [Header("Bubble Position Offsets")]
        [SerializeField] private Vector3 bubbleOffsetX = Vector3.zero;
        [SerializeField] private Vector3 bubbleOffsetY = Vector3.up * 2f;

        private RectTransform rt;

        private bool loggedMissingRefs;

        private void Awake()
        {
            rt = transform as RectTransform;
            Hide();
        }

        public void Show(FoodDrop drop)
        {
            if (drop == null)
            {
                Hide();
                return;
            }

            // Position bubble to follow item (screen space)
            if (Camera.main != null && rt != null)
            {
                Vector3 offset = bubbleOffsetX + bubbleOffsetY;
                Vector3 screenPos = Camera.main.WorldToScreenPoint(drop.transform.position + offset);
                rt.position = screenPos;
            }

            // Lookup ScriptableObject data by ID
            ItemData data = null;
            if (itemDatabase != null && !string.IsNullOrWhiteSpace(drop.ItemId))
                data = itemDatabase.GetById(drop.ItemId);

            if (data != null)
            {
                if (itemNameText != null) itemNameText.text = data.displayName;
            }
            else
            {
                // Fallback if DB missing / ID not found
                if (itemNameText != null) itemNameText.text = drop.ItemId;
            }

            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
        }
    }
}