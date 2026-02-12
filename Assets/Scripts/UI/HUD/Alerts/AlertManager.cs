using System;
using System.Collections.Generic;
using UnityEngine;

using BockBock.Core.Databases.Events;


namespace BockBock.UI.HUD.Alerts
{
    public class AlertManager : MonoBehaviour
    {
        public static AlertManager Instance { get; private set; }
        [SerializeField] private WorldEventDatabase worldEventDatabase;
        [SerializeField] private AlertDatabase alertDatabase;
        public event Action AlertsChanged;
        public event Action EventsChanged;
        private readonly List<WorldEvent> alerts = new();
        public IReadOnlyList<WorldEvent> Alerts => alerts;
        private readonly List<WorldEvent> events = new();
        public IReadOnlyList<WorldEvent> Events => events;


        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            if (transform.parent != null) transform.SetParent(null, worldPositionStays: false);
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            bool alertsChanged = false;
            for (int i = alerts.Count - 1; i >= 0; i--)
            {
                WorldEvent alert = alerts[i];
                if (alert.isSticky) continue;

                if (alert.autoExpireSeconds.HasValue)
                {
                    var age = (float)(DateTime.UtcNow - alert.createdAt).TotalSeconds;
                    if (age >= alert.autoExpireSeconds.Value)
                    {
                        alerts.RemoveAt(i);
                        alertsChanged = true;
                    }
                }
            }
            if (alertsChanged) AlertsChanged?.Invoke();

            // Also handle event expiration if needed
            bool eventsChanged = false;
            for (int i = events.Count - 1; i >= 0; i--)
            {
                WorldEvent evt = events[i];
                if (evt.isSticky) continue;

                if (evt.autoExpireSeconds.HasValue)
                {
                    var age = (float)(DateTime.UtcNow - evt.createdAt).TotalSeconds;
                    if (age >= evt.autoExpireSeconds.Value)
                    {
                        events.RemoveAt(i);
                        eventsChanged = true;
                    }
                }
            }
            if (eventsChanged) EventsChanged?.Invoke();
        }

        private void Start()
        {
            //AddAlert(worldEventDatabase.GetEventByID(101)); //Mafia Shakedown Event
        }



        public void AddEvent(WorldEvent eventToAdd)
        {
            if (eventToAdd == null)
            {
                Debug.LogWarning("[AlertManager] Attempted to add a null event.");
                return;
            }
            
            events.Add(eventToAdd);
            EventsChanged?.Invoke();
        }
        
        public void AddAlert(WorldEvent alert)
        {
            if (alert == null)
            {
                Debug.LogWarning("[AlertManager] Attempted to add a null alert.");
                return;
            }
            
            //Debug.Log($"[AlertManager] Adding alert: {alert.eventName} (ID: {alert.eventID})");
            alerts.Add(alert);
            //Debug.Log($"[AlertManager] Total alerts now: {alerts.Count}");
            AlertsChanged?.Invoke();
        }
        public void Dismiss(WorldEvent alert)
        {
            if (alert == null)
            {
                Debug.LogWarning("[AlertManager] Attempted to dismiss a null alert.");
                return;
            }
            
            if (alerts.Remove(alert)) AlertsChanged?.Invoke();
        }
        public void DismissEvent(WorldEvent eventToRemove)
        {
            if (eventToRemove == null)
            {
                Debug.LogWarning("[AlertManager] Attempted to dismiss a null event.");
                return;
            }
            
            if (events.Remove(eventToRemove)) EventsChanged?.Invoke();
        }
        //Dismiss by ID eventually if needed?

        public void ClearAll()
        {
            if (alerts.Count == 0) return;
            alerts.Clear();
            AlertsChanged?.Invoke();
        }

        public void ProcessAlertClick(WorldEvent alert)
        {
            AlertPanelUIController alertPanelUIController = FindFirstObjectByType<AlertPanelUIController>();
            if (alert == null)
            {
                Debug.LogWarning("[AlertManager] Attempted to process a null alert.");
                return;
            }
            
            switch (alert.alertSeverity)
            {
                case AlertSeverity.Info:
                    Dismiss(alert);
                    break;
                case AlertSeverity.Warning:
                    if (string.IsNullOrWhiteSpace(alert.eventDescription))
                    {
                        if (alert.hasCameraFocus)
                        {
                            //Focus camera on warning location if applicable
                        }
                        Dismiss(alert);
                        return;
                    }
                    alertPanelUIController.Open(alert);

                    //Pause game
                    Time.timeScale = 0f;

                    Debug.Log($"[AlertManager] Warning alert clicked: {alert.eventName}");
                    break;
                case AlertSeverity.Danger:
                    if (string.IsNullOrWhiteSpace(alert.eventDescription))
                    {
                        if (alert.hasCameraFocus)
                        {
                            //Focus camera on danger location if applicable
                        }
                        Dismiss(alert);
                        return;
                    }
                    //Open danger details UI here
                    alertPanelUIController.Open(alert);
                    //Focus camera on danger location if applicable
                    if (alert.hasCameraFocus)
                    {
                        //Focus camera on danger location if applicable
                    }

                    //Pause game
                    Time.timeScale = 0f;

                    Debug.Log($"[AlertManager] Danger alert clicked: {alert.eventName}");
                    break;

                default:
                    Debug.LogWarning("[AlertManager] Unknown alert severity.");
                    break;
            }
        }

    }
}
