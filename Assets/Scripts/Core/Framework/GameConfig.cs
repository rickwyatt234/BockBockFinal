using UnityEngine;

using BockBock.Core.Databases.Events;
using BockBock.Core.Databases.Eggs;
using BockBock.EggSystem;

namespace BockBock.Core.Framework
{
    [CreateAssetMenu(menuName = "BockBock/Game Config")]
    public class GameConfig : ScriptableObject
    {
        [Header("Eggs")]
        public EggArchetypeMatrix eggMatrix;
        public EggArchetypeDatabase eggDatabase;
        [Header("World Events")]
        public WorldEventDatabase worldEventDatabase;
    }
}
