using TMPro;
using UnityEngine;

using BockBock.Core.Databases.Items;
using BockBock.Core.Databases.Eggs;

namespace BockBock.UI
{
    public class TooltipUI : MonoBehaviour
    {
        public static TooltipUI Instance { get; private set; }

        [Header("References")]
        [SerializeField] private RectTransform panel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text bodyText;

        [Header("Follow")]
        [SerializeField] private Vector2 offset = new Vector2(16f, -16f);
        [SerializeField] private Vector2 padding = new Vector2(12f, 12f);

        private Canvas rootCanvas;
        private bool visible;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            rootCanvas = GetComponentInParent<Canvas>();
            HideImmediate();
        }

        private void Update()
        {
            if (!visible || panel == null || rootCanvas == null) return;

            // Convert screen to canvas space and clamp inside canvas rect.
            RectTransform canvasRect = rootCanvas.transform as RectTransform;

            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                Input.mousePosition,
                rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera,
                out Vector2 localPoint
            );

            Vector2 desired = localPoint + offset;

            Vector2 canvasSize = canvasRect.rect.size;
            Vector2 panelSize = panel.rect.size;

            float minX = -canvasSize.x * 0.5f + padding.x;
            float maxX =  canvasSize.x * 0.5f - padding.x - panelSize.x;
            float minY = -canvasSize.y * 0.5f + padding.y + panelSize.y;
            float maxY =  canvasSize.y * 0.5f - padding.y;

            desired.x = Mathf.Clamp(desired.x, minX, maxX);
            desired.y = Mathf.Clamp(desired.y, minY, maxY);

            panel.anchoredPosition = desired;
        }

        public void Show(ItemData item, int count)
        {
            if (item == null || panel == null) return;

            visible = true;
            panel.gameObject.SetActive(true);

            string desc = string.IsNullOrWhiteSpace(item.description) ? "" : item.description;

            titleText.text = $"{item.displayName}  x{count}";
            bodyText.text =
                $"{desc}\n\n" +
                $"Fullness: {FmtDelta(item.fullnessDelta)}\n" +
                $"Health: {FmtDelta(item.healthDelta)}\n" +
                $"Stress: {FmtDelta(item.stressDelta)}\n" +
                $"Entropy: {FmtDelta(item.entropyDelta)}";

            Canvas.ForceUpdateCanvases();
        }


        public void ShowEgg(EggArchetypeData egg, int count, float totalWorth)
        {
            if (egg == null || panel == null) return;

            visible = true;
            panel.gameObject.SetActive(true);

            float perEgg = count > 0 ? (totalWorth / count) : 0f;

            titleText.text = $"{egg.displayName}  x{count}";
            bodyText.text =
                $"{egg.description}\n\n" +
                $"Worth (each): {perEgg:0.##}\n" +
                $"Worth (total): {totalWorth:0.##}";

            Canvas.ForceUpdateCanvases();
        }

        public void Hide()
        {
            visible = false;
            if (panel != null) panel.gameObject.SetActive(false);
        }

        private void HideImmediate()
        {
            visible = false;
            if (panel != null) panel.gameObject.SetActive(false);
        }

        private static string FmtDelta(float v)
        {
            if (Mathf.Approximately(v, 0f)) return "0";
            return v > 0 ? $"+{v}" : v.ToString();
        }
    }
}
