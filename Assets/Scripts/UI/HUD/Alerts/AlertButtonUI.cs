using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

using BockBock.Core.Databases.Events;
using BockBock.UI.WorldElements.Tooltips;

namespace BockBock.UI.HUD.Alerts
{
    public class AlertButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Button button;
        [SerializeField] private Image severityIcon;
        [SerializeField] private AlertSeveritySprites severitySprites;
        [SerializeField] private AlertTooltipUI alertTooltipUI; // assign in inspector if possible

        private WorldEvent worldEvent;

        private void Awake()
        {
            if (alertTooltipUI == null)
            {
                alertTooltipUI = AlertTooltipUI.Instance ?? FindFirstObjectByType<AlertTooltipUI>();
                if (alertTooltipUI == null)
                {
                    Debug.LogWarning("[AlertButtonUI] TooltipUI not found in scene.");
                }
            }

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnClick);
            }
        }

        public void Initialize(WorldEvent worldEvent)
        {
            this.worldEvent = worldEvent;
            if (worldEvent == null) return;

            if (severityIcon != null && severitySprites != null)
            {
                severityIcon.sprite = severitySprites.Get(worldEvent.alertSeverity);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (alertTooltipUI != null && worldEvent != null)
            {
                alertTooltipUI.ShowEventTooltip(worldEvent.tooltipText);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (alertTooltipUI != null)
            {
                alertTooltipUI.HideEventTooltip();
            }
        }

        private void OnClick()
        {
            if (worldEvent != null)
            {
                AlertManager.Instance.ProcessAlertClick(worldEvent);
                alertTooltipUI.HideEventTooltip();
            }
        }
    }
    
}
