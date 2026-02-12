using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "ItemGainConsequence", menuName = "Consequences/ItemGainConsequence")]
    public class ItemGainConsequence : ConsequenceBase
    {
        public string itemId;
        public int quantity;

        public override string Execute()
        {
            InventoryHelper.Add(GameRoot.Instance.State.inventory, itemId, quantity);
            return null;
        }
    }
}
