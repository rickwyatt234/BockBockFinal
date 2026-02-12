using System.Collections.Generic;
using UnityEngine;

using BockBock.Core.Databases.Events;

namespace BockBock.UI.HUD.Alerts
{
    [CreateAssetMenu(fileName = "AlertDatabase", menuName = "AlertDatabase")]
    public class AlertDatabase : ScriptableObject
    {
        [SerializeField] private List<WorldEvent> alerts = new();

        public WorldEvent GetEventByID(int eventID)
        {
            return alerts.Find(e => e.eventID == eventID);
        }
    }
}
