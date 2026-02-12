using System.Collections.Generic;
using UnityEngine;

using BockBock.Core.Framework;
using BockBock.Chicken.Data;

namespace BockBock.Chicken.Behavior
{
    public class PenChickenSpawner : MonoBehaviour
    {
        [Header("Prefab")]
        [SerializeField] private BockBock.Chicken.Data.Chicken chickenPrefab;

        [Header("Spawn Points (optional)")]
        [SerializeField] private List<Transform> spawnPoints = new();

        [Header("Spawn Settings")]
        [SerializeField] private bool spawnDeadChickens = false;

        private void Start()
        {
            SyncChickensToRunState();
        }

        public void SyncChickensToRunState()
        {
            var root = GameRoot.Instance;
            var state = root != null ? root.State : null;
            if (state == null || state.chickens == null || chickenPrefab == null) return;

            // Map existing scene chickens by id
            var existing = FindExistingById();

            for (int i = 0; i < state.chickens.Count; i++)
            {
                var save = state.chickens[i];
                if (save == null || string.IsNullOrWhiteSpace(save.chickenId)) continue;

                if (!spawnDeadChickens && save.isDead) continue;

                if (existing.ContainsKey(save.chickenId))
                {
                    // Already present; ensure it matches save (optional)
                    save.ApplyToChicken(existing[save.chickenId]);
                    continue;
                }

                // Spawn new chicken
                var pos = GetSpawnPosition(save.chickenId);
                var rot = Quaternion.identity;

                var chicken = Instantiate(chickenPrefab, pos, rot);

                // Apply saved state immediately (sets chickenId + displayName etc)
                save.ApplyToChicken(chicken);

                // If dead, disable
                if (save.isDead)
                    chicken.gameObject.SetActive(false);
            }
        }

        private Dictionary<string, BockBock.Chicken.Data.Chicken> FindExistingById()
        {
            var map = new Dictionary<string, BockBock.Chicken.Data.Chicken>();
            var chickens = Object.FindObjectsByType<BockBock.Chicken.Data.Chicken>(FindObjectsSortMode.None); // include inactive

            foreach (var c in chickens)
            {
                if (c == null) continue;
                if (string.IsNullOrWhiteSpace(c.ChickenId)) continue;
                if (!map.ContainsKey(c.ChickenId))
                    map.Add(c.ChickenId, c);
            }

            return map;
        }

        private Vector3 GetSpawnPosition(string chickenId)
        {
            if (spawnPoints != null && spawnPoints.Count > 0)
            {
                int idx = Mathf.Abs(chickenId.GetHashCode()) % spawnPoints.Count;
                return spawnPoints[idx].position;
            }

            return transform.position;
        }
    }
}
