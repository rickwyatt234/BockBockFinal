using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Items
{
    [CreateAssetMenu(menuName = "Item Database")]
    public class ItemDatabase : ScriptableObject
    {
        public List<ItemData> items = new();

        private Dictionary<string, ItemData> map;

        private void OnEnable()
        {
            BuildMap();
        }

        private void BuildMap()
        {
            map = new Dictionary<string, ItemData>();
            foreach (var it in items)
            {
                if (it == null || string.IsNullOrWhiteSpace(it.id)) continue;
                map[it.id] = it;
            }
        }

        public ItemData GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return null;
            if (map == null || map.Count == 0) BuildMap();
            return map.TryGetValue(id, out var it) ? it : null;
        }
    }
}
