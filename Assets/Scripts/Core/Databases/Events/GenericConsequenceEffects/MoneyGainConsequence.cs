using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "MoneyGainConsequence", menuName = "Consequences/MoneyGainConsequence")]
    public class MoneyGainConsequence : ConsequenceBase
    {
        public int moneyGainAmount;

        public override string Execute()
        {
            //Apply money change to player
            GameRoot root = GameRoot.Instance;
            root.State.money += moneyGainAmount;
            return null;
        }
    }
}