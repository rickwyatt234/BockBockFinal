using UnityEngine;

namespace BockBock.Core.Databases.Events
{
    //Consequence effects that occur as a result of choosing an event response
    public abstract class ConsequenceBase : ScriptableObject
    {
        [TextArea(2,4)]
        public string description; //Description of the consequence effect

        public abstract string Execute();

        ////Example consequence effects
        
        //chicken population change
        //chicken stats change (one chicken or multiple chickens at once)
        //money change
        //item gain/loss
        //chicken buffs (more eggs hatch chance)
    }
}

