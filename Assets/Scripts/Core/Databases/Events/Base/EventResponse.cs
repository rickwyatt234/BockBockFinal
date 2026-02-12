using UnityEngine;

namespace BockBock.Core.Databases.Events
{
    //Response options for world events, containing text to display and consequences for choosing that response
    [System.Serializable]
    public class EventResponse
    {
        public string responseText;
        public ConsequenceBase[] consequences; //one or more consequences that occur from choosing this response
    }
}
