using UnityEngine;
using UnityEngine.AI;
using System.Collections;

using BockBock.Core.Databases.Items;
using BockBock.Chicken.Data;
using BockBock.Core.Interaction;

namespace BockBock.Chicken.Behavior
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(BockBock.Chicken.Data.Chicken))]
    public class ChickenEatController : MonoBehaviour
    {
        [Header("Perception")]
        [SerializeField] private float sightRadius = 4f;

        [Header("Eat Settings")]
        [SerializeField] private float eatDistance = 1f;
        [SerializeField] private float retargetInterval = 0.05f;

        [Header("Data")]
        [SerializeField] private ItemDatabase itemDatabase;

        // [Header("Animation")]
        // [SerializeField] private string isEatingParam = "isEating";

        private NavMeshAgent agent;
        // private Animator animator;
        private BockBock.Chicken.Data.Chicken chicken;

        private FoodDrop target;
        private float nextRetargetTime;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            chicken = GetComponent<BockBock.Chicken.Data.Chicken>();
        }

        private void Update()
        {
            if (chicken != null && chicken.IsDead) return;

            // Acquire/retarget periodically when we have no target.
            if (target == null)
            {
                if (Time.time >= nextRetargetTime)
                {
                    nextRetargetTime = Time.time + retargetInterval;
                    target = FindClosestFoodInRange();
                    if (target != null)
                        agent.SetDestination(target.transform.position);
                }
                return;
            }

            // Target may have been destroyed by another chicken.
            if (target == null || target.gameObject == null)
            {
                target = null;
                return;
            }

            // Keep destination loosely updated in case food moves.
            if (!agent.pathPending)
                agent.SetDestination(target.transform.position);

            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist <= eatDistance)
            {
                if (target.TryConsume())
                {
                    ItemData item = itemDatabase != null ? itemDatabase.GetById(target.ItemId) : null;
                    if (item != null)
                        chicken.ApplyItem(item);
                }

                target = null;
            }
        }


        private FoodDrop FindClosestFoodInRange()
        {
            // Simple approach: Physics overlap, filter FoodDrop
            // Recommended: put FoodDrops on a dedicated layer for performance later.
            Collider[] hits = Physics.OverlapSphere(transform.position, sightRadius);

            FoodDrop best = null;
            float bestDist = float.MaxValue;

            for (int i = 0; i < hits.Length; i++)
            {
                var fd = hits[i].GetComponentInParent<FoodDrop>();
                if (fd == null) continue;

                float d = (fd.transform.position - transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = fd;
                }
            }

            return best;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, sightRadius);
        }
    }
}
