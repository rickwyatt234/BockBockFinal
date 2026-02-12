using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Eggs
{
    [CreateAssetMenu(menuName = "BockBock/Egg Archetype Database")]
    public class EggArchetypeDatabase : ScriptableObject
    {
        public List<EggArchetypeData> archetypes = new();

        private Dictionary<string, EggArchetypeData> map;

        private void OnEnable() => BuildMap();

        private void BuildMap()
        {
            map = new Dictionary<string, EggArchetypeData>();
            foreach (var a in archetypes)
            {
                if (a == null || string.IsNullOrWhiteSpace(a.id)) continue;
                map[a.id] = a;
            }
        }

        public EggArchetypeData GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            if (map == null || map.Count == 0) BuildMap();
            return map.TryGetValue(id, out var a) ? a : null;
        }
    }
}
