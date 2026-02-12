using UnityEngine;
using BockBock.Core.Framework;

namespace BockBock.Core.Databases.Events
{
    [CreateAssetMenu(fileName = "ChickenStatChangeConsequence", menuName = "Consequences/ChickenStatChangeConsequence")]
    public class ChickenStatChangeConsequence : ConsequenceBase
    {
        public float healthChange;
        public float fullnessChange;
        public float stressChange;

        public override string Execute()
        {
            var state = GameRoot.Instance.State;
            if (state == null || state.chickens == null) return null;

            foreach (var chicken in state.chickens)
            {
                chicken.health = Mathf.Clamp01(chicken.health + healthChange);
                chicken.fullness = Mathf.Clamp01(chicken.fullness + fullnessChange);
                chicken.stress = Mathf.Clamp01(chicken.stress + stressChange);
            }
            return null;
        }
    }
}