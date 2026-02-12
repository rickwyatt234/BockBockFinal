using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "ChickenGainConsequence", menuName = "Consequences/ChickenGainConsequence")]
    public class ChickenGainConsequence : ConsequenceBase
    {
        public int chickenGainAmount;

        public override string Execute()
        {
            ChickenPurchaseHelper.AddPurchasedChickensToRunState(GameRoot.Instance.State, chickenGainAmount);
            return null;
        }
    }
}