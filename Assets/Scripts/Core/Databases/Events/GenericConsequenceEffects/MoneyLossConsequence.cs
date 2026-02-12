using UnityEngine;
using BockBock.Core.Framework;


namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "MoneyLossConsequence", menuName = "Consequences/MoneyLossConsequence")]
    public class MoneyLossConsequence : ConsequenceBase
    {
        public int moneyLossAmount;

        public override string Execute()
        {
            //Apply money change to player
            GameRoot root = GameRoot.Instance;
            root.State.money -= moneyLossAmount;
            return null;
        }
    }
}
