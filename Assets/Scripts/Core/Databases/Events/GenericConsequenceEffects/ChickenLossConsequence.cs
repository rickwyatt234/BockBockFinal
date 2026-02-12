using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "ChickenLossConsequence", menuName = "Consequences/ChickenLossConsequence")]
    public class ChickenLossConsequence : ConsequenceBase
    {
        public int chickenLossAmount;

        public override string Execute()
        {
            for (int i = 0; i < chickenLossAmount; i++)
            {
                ChickenPurchaseHelper.RemoveRandomChicken(GameRoot.Instance.State);
            }
            return null;
        }
    }
}
