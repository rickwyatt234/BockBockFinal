using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "ItemGainConsequence", menuName = "Consequences/Event_101_MafiaShakedown/Event_101_MafiaShakedown_Consequence_1")]
    public class Event_101_MafiaShakedown_Consequence_1 : ConsequenceBase

    {
        public int moneyLossAmount;

        public override string Execute()
        {
            Debug.Log($"[Consequence] Execute called - moneyLossAmount: {moneyLossAmount}, player money: {GameRoot.Instance.State.money}");
            
            if (moneyLossAmount < GameRoot.Instance.State.money)
            {
                Debug.Log("[Consequence] Player has enough money, taking payment");
                GameRoot root = GameRoot.Instance;
                root.State.money -= moneyLossAmount;
                string result = $"You paid off the mafia. They waddle off counting your hard-earned cash, leaving you to tend to your chickens once again.";
                Debug.Log($"[Consequence] Returning: {result}");
                return result;
            }
            else
            {
                Debug.Log("[Consequence] Player doesn't have enough, taking chicken");
                ChickenPurchaseHelper.RemoveRandomChicken(GameRoot.Instance.State);
                string result = "You plead them to leave you alone, because you don't have enough to pay them the amount they demanded. They take turns laughing at you and eventually start beating you up. You wake up a few minutes later, and realize that they took one of your chickens as payment instead.";
                Debug.Log($"[Consequence] Returning: {result}");
                return result;
            }
        }
    } 
}
