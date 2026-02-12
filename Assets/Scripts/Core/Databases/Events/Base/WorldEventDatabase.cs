using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Events
{
    //Database of all world events in the game
    [CreateAssetMenu(fileName = "WorldEventDatabase", menuName = "WorldEventDatabase")]
    public class WorldEventDatabase : ScriptableObject
    {
        public List<WorldEvent> worldEvents = new();

        public WorldEvent GetEventByID(int eventID)
        {
            return worldEvents.Find(e => e.eventID == eventID);
        }
        public WorldEvent RemoveEventByID(int eventID)
        {
            WorldEvent worldEvent = GetEventByID(eventID);
            if (worldEvent != null)
            {
                worldEvents.Remove(worldEvent);
            }
            return worldEvent;
        }
    } 
}
