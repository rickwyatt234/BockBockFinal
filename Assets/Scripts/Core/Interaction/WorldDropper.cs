using UnityEngine;

using BockBock.Core.Databases.Items;
using BockBock.UI.HUD.ItemInventory;
using BockBock.Core.Framework;

namespace BockBock.Core.Interaction
{
    public class WorldDropper : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private UnityEngine.Camera worldCamera;
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private InventoryPanelUI inventoryPanelUI;

        [Header("Prefabs")]
        [SerializeField] private GameObject defaultFoodDropPrefab;

        [Header("Placement")]
        [SerializeField] private LayerMask groundMask;
        [SerializeField] private float spawnUpOffset = 0f;

        public bool TryGetDropPoint(Vector2 screenPos, out Vector3 point)
        {
            point = default;

            if (worldCamera == null) worldCamera = UnityEngine.Camera.main;
            if (worldCamera == null) return false;

            Ray ray = worldCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out var hit, 500f, groundMask))
                return false;

            point = hit.point;
            return true;
        }

        /// <summary>
        /// Spawns 'count' drops, scattered around a base point.
        /// </summary>
        public void SpawnMany(string itemId, Vector3 basePoint, int count, float scatterRadius = 0.6f)
        {
            if (count <= 0) return;

            for (int i = 0; i < count; i++)
            {
                Vector2 r = Random.insideUnitCircle * scatterRadius;
                Vector3 p = basePoint + new Vector3(r.x, 0f, r.y) + Vector3.up * spawnUpOffset;
                SpawnOne(itemId, p);
            }
        }

        private void SpawnOne(string itemId, Vector3 spawnPos)
        {
            if (defaultFoodDropPrefab == null) return;

            GameObject go = Object.Instantiate(defaultFoodDropPrefab, spawnPos, Quaternion.identity);
            var drop = go.GetComponent<FoodDrop>();
            if (drop == null)
            {
                Object.Destroy(go);
                return;
            }
            drop.Initialize(itemId);
        }

        /// <summary>
        /// Convenience: raycast a screen position and spawn exactly one drop at that point.
        /// </summary>
        public bool TryDropToWorld(string itemId, Vector2 screenPos, out FoodDrop spawned)
        {
            spawned = null;

            if (worldCamera == null) worldCamera = UnityEngine.Camera.main;
            if (worldCamera == null) return false;

            // Validate id exists (optional but recommended)
            var item = itemDatabase != null ? itemDatabase.GetById(itemId) : null;
            if (itemDatabase != null && item == null) return false;

            Ray ray = worldCamera.ScreenPointToRay(screenPos);
            if (!Physics.Raycast(ray, out RaycastHit hit, 500f, groundMask))
                return false;

            if (defaultFoodDropPrefab == null) return false;

            Vector3 spawnPos = hit.point + Vector3.up * spawnUpOffset;
            GameObject go = Object.Instantiate(defaultFoodDropPrefab, spawnPos, Quaternion.identity);

            var drop = go.GetComponent<FoodDrop>();
            if (drop == null)
            {
                Object.Destroy(go);
                return false;
            }

            drop.Initialize(itemId);
            spawned = drop;
            return true;
        }

        public void DropWhileDragging(FoodDrop drop)
        {
            if (drop == null) return;

            // Simply let it be where it is
        }
        public void AddToInventoryFromGround(FoodDrop drop)
        {
            if (drop == null) return;

            var state = GameRoot.Instance.State;
            InventoryHelper.Add(state.inventory, drop.ItemId, 1);
            inventoryPanelUI.Refresh();
            Destroy(drop.gameObject);
        }
    }
}
