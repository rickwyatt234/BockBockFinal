using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

using BockBock.Core.Databases.Events;

namespace BockBock.UI.HUD.Alerts
{
    public class AlertPanelUIController : MonoBehaviour
    {
        [SerializeField] private Transform contentRoot;
        
        [Header("Event Window UI Elements")]
        [SerializeField] private RectTransform eventContainer;
        [SerializeField] private GameObject eventDetailsPanel;
        [SerializeField] private TMP_Text eventTitleText;
        [SerializeField] private TMP_Text eventDescriptionText; 
        [SerializeField] private GameObject buttonLayout; //Empty GameObject with Horizontal Layout Group for response buttons
        [SerializeField] private Button closeEventDetailsButton;

        [Header("Prefabs")]
        [SerializeField] private GameObject alertPrefab;
        [SerializeField] private GameObject responseButtonPrefab;

        private readonly List<AlertButtonUI> alertRows = new();
        private readonly List<GameObject> activeResponseButtons = new();

        private WorldEvent currentAlert;

        private void OnEnable()
        {
            if (AlertManager.Instance != null)
            {
                AlertManager.Instance.AlertsChanged += RefreshAlerts;
                AlertManager.Instance.EventsChanged += RefreshAlerts; 
            }
            RefreshAlerts();
            if (closeEventDetailsButton != null)
            {
                closeEventDetailsButton.onClick.RemoveAllListeners();
                closeEventDetailsButton.onClick.AddListener(() =>
                {
                    if (eventDetailsPanel != null)
                    {
                        eventDetailsPanel.SetActive(false);
                        if (currentAlert != null)
                        {
                            AlertManager.Instance.Dismiss(currentAlert);
                            Time.timeScale = 1f; // Resume the game if it was paused
                            currentAlert = null;
                        }
                    }
                });
            }
        }
        private void OnDisable()
        {
            if (AlertManager.Instance != null)
            {
                AlertManager.Instance.AlertsChanged -= RefreshAlerts;
                AlertManager.Instance.EventsChanged -= RefreshAlerts; 
            }
        }

        #region Alerts Cleanup
        private void RefreshAlerts()
        {
            var alertManager = AlertManager.Instance;
            if (alertManager == null || contentRoot == null || alertPrefab == null) return;

            // Combine alerts and events into one list
            var combinedList = new List<WorldEvent>();
            combinedList.AddRange(alertManager.Alerts);
            combinedList.AddRange(alertManager.Events);
            
            while (alertRows.Count < combinedList.Count)
            {
                GameObject go = Instantiate(alertPrefab, contentRoot);
                var alertRow = go.GetComponent<AlertButtonUI>();
                if (alertRow != null)
                {
                    alertRows.Add(alertRow);
                }
            }
            dropAlertIcons(combinedList);
        }

        private void dropAlertIcons(List<WorldEvent> items)
        {
            for (int i = 0; i < alertRows.Count; i++)
            {
                if (i < items.Count)
                {
                    alertRows[i].gameObject.SetActive(true);
                    alertRows[i].Initialize(items[i]);
                }
                else
                {
                    alertRows[i].gameObject.SetActive(false);
                }
            }
        }
        #endregion

        public void Open(WorldEvent alert)
        {
            if (alert == null || eventDetailsPanel == null) return;

            currentAlert = alert;
            eventDetailsPanel.SetActive(true);
            eventTitleText.text = alert.eventName;
            eventDescriptionText.text = alert.eventDescription;
            closeEventDetailsButton.gameObject.SetActive(false);

            // Clear old response buttons
            foreach (var btn in activeResponseButtons)
            {
                Destroy(btn);
            }
            activeResponseButtons.Clear();

            // Dynamically create response buttons
            if (alert.responses != null)
            {
                //Debug.Log($"[AlertPanelUI] Creating {alert.responses.Length} response buttons");
                
                foreach (var response in alert.responses)
                {
                    GameObject btnObj = Instantiate(responseButtonPrefab, buttonLayout.transform);
                    Button btn = btnObj.GetComponentInChildren<Button>();
                    TMP_Text btnText = btnObj.GetComponentInChildren<TMP_Text>();

                    if (btn != null && btnText != null)
                    {
                        btnText.text = response.responseText;
                        btn.onClick.AddListener(() => OnResponseSelected(alert, response));
                        activeResponseButtons.Add(btnObj);
                    }
                    else
                    {
                        Debug.LogWarning("[AlertPanelUI] Failed to create response button - missing Button or TMP_Text component");
                    }
                }
            }
            else
            {
                Debug.LogWarning("[AlertPanelUI] Alert has no responses!");
            }
        }

        private void OnResponseSelected(WorldEvent alert, EventResponse response)
        {
            if (alert == null || response == null)
            {
                //Debug.LogWarning("[AlertPanelUI] OnResponseSelected called with null alert or response");
                return;
            }
            
            //Debug.Log($"[AlertPanelUI] Response selected: {response.responseText}");
            
            closeEventDetailsButton.gameObject.SetActive(true);

            // Disable response buttons after selection
            foreach (var btn in activeResponseButtons)
            {
                var button = btn.GetComponentInChildren<Button>(); // Changed to GetComponentInChildren
                if (button != null) button.interactable = false;
            }

            // Process consequences
            if (response.consequences == null || response.consequences.Length == 0)
            {
                //Debug.LogWarning("[AlertPanelUI] No consequences found for this response");
                eventDescriptionText.text = "No consequences for this choice.";
                return;
            }

            eventDescriptionText.text = ""; // Clear existing description
            
            foreach (var consequence in response.consequences)
            {
                if (consequence == null)
                {
                    Debug.LogWarning("[AlertPanelUI] Null consequence found");
                    continue;
                }

                string resultDescription = consequence.Execute();

                if (!string.IsNullOrEmpty(resultDescription))
                {
                    Debug.Log($"[AlertPanelUI] After Execute - description: '{consequence.description}'");
                    eventDescriptionText.text += resultDescription + "\n\n";
                }
                else
                {
                    Debug.LogWarning("[AlertPanelUI] Consequence execution returned null or empty description");
                    eventDescriptionText.text += consequence.description + "\n\n";
                }
            }
        }
    }
}