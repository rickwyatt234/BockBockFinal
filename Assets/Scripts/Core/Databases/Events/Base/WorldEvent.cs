using System;
using UnityEngine;

using BockBock.UI.HUD.Alerts;

namespace BockBock.Core.Databases.Events
{
    //Text events that show when an alert is opened labeled event. Contains UI element panel to show context, with responses to choose and corresponding consequences
    [CreateAssetMenu(fileName = "WorldEvent", menuName = "WorldEvent")]
    public class WorldEvent : ScriptableObject
    {
        public string eventName; // Name of the event
        public int eventID; // Unique identifier for the event (3-digit number)

        public AlertSeverity alertSeverity; // Severity level of the alert (e.g., Info, Warning, Danger)

        public string tooltipText; // Short text that shows on the alert button hover

        [TextArea(3, 10)]
        public string eventDescription; // Main text that shows when the event is opened (if applicable)

        public Sprite eventImage; // Image that shows when the event is opened (if applicable)

        public EventResponse[] responses; // Possible responses to the event (if applicable)
        public bool hasCameraFocus = false; // If true, the camera will focus on a specific location when the alert is opened

        [Header("Auto-Expiration Settings")]
        public bool isSticky = false; // If true, the alert will not auto-expire
        public float? autoExpireSeconds = null; // If set, the alert will auto-expire (? operator means it can be null)
        public DateTime createdAt = DateTime.UtcNow; // Timestamp when the alert was created
    }
}
