using UnityEngine;
using TMPro;

namespace BockBock.UI.WorldElements.Tooltips
{
    public class AlertTooltipUI : MonoBehaviour
    {
       public static AlertTooltipUI Instance { get; private set; }

        [Header("References")]
        [SerializeField] private RectTransform panel;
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

        public void ShowEventTooltip(string tooltipText)
        {
            if (string.IsNullOrWhiteSpace(tooltipText) || panel == null) return;

            visible = true;
            panel.gameObject.SetActive(true);
            bodyText.text = tooltipText;

            Canvas.ForceUpdateCanvases();
        }
        public void HideEventTooltip()
        {
            visible = false;
            if (panel != null) panel.gameObject.SetActive(false);
        }
    }
}
