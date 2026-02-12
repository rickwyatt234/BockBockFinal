using UnityEngine;
using UnityEngine.AI;
using System.Collections;

namespace BockBock.Chicken.Behavior
{
    public class ChickenWander : MonoBehaviour
    {
        [Header("Wander Settings")]
        [SerializeField] private Vector3 penCenter;
        public Vector2 penSize = new Vector2(20f, 20f);

        [Header("Timing")]
        [SerializeField] private float idleMinSeconds = 3f;
        [SerializeField] private float idleMaxSeconds = 7f;

        [Header("Movement")]
        [SerializeField] private float arriveDistance = 0.2f; // Extra buffer for considering "arrived".
        [SerializeField] private int navMeshAreaMask = UnityEngine.AI.NavMesh.AllAreas;

        [Header("Animation")]
        [SerializeField] private string isWalkingParam = "isWalking";

        private UnityEngine.AI.NavMeshAgent agent;
        private Animator animator;
        private bool isIdling;
        private Coroutine routine;

        private void Awake()
        {
            agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
            animator = GetComponent<Animator>();

            agent.updateRotation = true;
            agent.updatePosition = true;
        }

        private void OnEnable()
        {
            // Start the main wander loop when this component becomes enabled.
            routine = StartCoroutine(WanderLoop());
        }

        private void OnDisable()
        {
            // If the component is disabled, stop the loop so it doesn't keep running.
            if (routine != null) StopCoroutine(routine);
            routine = null;

            // Also force animation to "not walking" so we don't get stuck in walk state.
            if (animator) animator.SetBool(isWalkingParam, false);
        }

        private void Update()
        {
            if (!animator || !agent) return;

            if (agent.pathPending)
            {
                animator.SetBool(isWalkingParam, false);
                return;
            }

            bool walking = !isIdling && agent.velocity.sqrMagnitude > 0.01f;
            animator.SetBool(isWalkingParam, walking);
        }

        private IEnumerator WanderLoop()
        {
            yield return null; //yield once to avoid tight loop on start
            while (true)
            {
                //Idle
                isIdling = true;
                agent.isStopped = true;
                animator.SetBool(isWalkingParam, false);
                yield return new WaitForSeconds(Random.Range(idleMinSeconds, idleMaxSeconds));

                //Walk
                isIdling = false;
                agent.isStopped = false;
                // Ask the helper for a random valid point on the NavMesh within the pen radius.
                // penCenter = center of allowed area
                // penSize = size of allowed area
                // navMeshAreaMask = which NavMesh areas are valid
                if (NavMeshHelper.TryGetRandomPointInRect(penCenter, penSize, navMeshAreaMask, out Vector3 targetPos))
                {
                    agent.SetDestination(targetPos);

                    //Wait until arrived
                    while (enabled)
                    {
                        if (agent.pathPending)
                        {
                            yield return null;
                            continue;
                        }
                        if (agent.pathStatus == UnityEngine.AI.NavMeshPathStatus.PathInvalid)
                        {
                            // Invalid path, break out to avoid infinite loop.
                            break;
                        }

                        if (!agent.hasPath || agent.remainingDistance <= arriveDistance)
                        {
                            // Arrived
                            break;
                        }
                        //wait a frame and check again
                        yield return null;
                    }

                }
                else
                {
                    // valid navpoint not reached, wait before next attempt
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Vector3 center = penCenter;
        Vector2 size = penSize;

        float halfX = size.x * 0.5f;
        float halfZ = size.y * 0.5f;

        Vector3 p1 = center + new Vector3(-halfX, 0f, -halfZ);
        Vector3 p2 = center + new Vector3(-halfX, 0f,  halfZ);
        Vector3 p3 = center + new Vector3( halfX, 0f,  halfZ);
        Vector3 p4 = center + new Vector3( halfX, 0f, -halfZ);

        Gizmos.DrawLine(p1, p2);
        Gizmos.DrawLine(p2, p3);
        Gizmos.DrawLine(p3, p4);
        Gizmos.DrawLine(p4, p1);
    }
    }
}
