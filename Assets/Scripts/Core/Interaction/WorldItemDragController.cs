using UnityEngine;

using BockBock.UI.HUD.ItemInventory;

namespace BockBock.Core.Interaction
{
    public class WorldItemDragController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private InventoryPanelUI inventoryPanelUI;
        [SerializeField] private WorldDropper worldDropper;

        [Header("Follow Feel")]
        [SerializeField, Range(0f, 0.5f)] private float followSmoothTime = 0.06f;
        [SerializeField] private float followMaxSpeed = 200f;

        [Header("Lift Control")]
        [Tooltip("Base lift above ground while dragging.")]
        [SerializeField] private float dragLift = 0.05f;

        [Tooltip("Maximum additional lift allowed above the initial base lift. Prevents runaway lifting.")]
        [SerializeField] private float maxExtraLift = 0.15f;

        // Rigidbody handling
        private Rigidbody draggingRb;
        private bool rbWasKinematic;
        private bool rbHadGravity;

        private FoodDrop draggingDrop;
        private Vector3 smoothVelocity;

        // Lift baseline + cap
        private float baseDragY;
        private float maxAllowedY;

        // Collider ignore while dragging (prevents self-hits and weird ground y)
        private Collider[] ignoredColliders;

        private void Update()
        {
            if (draggingDrop == null && Input.GetMouseButtonDown(0))
                TryBeginDrag();

            if (draggingDrop != null)
            {
                DragMove();

                if (Input.GetMouseButtonUp(0))
                {
                    bool overInventory = false;

                    if (inventoryPanelUI != null)
                    {
                        var rt = inventoryPanelUI.GetComponent<RectTransform>();
                        if (rt != null)
                            overInventory = RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition, null);
                    }

                    if (overInventory && worldDropper != null)
                    {
                        worldDropper.AddToInventoryFromGround(draggingDrop);
                    }
                    else
                    {
                        worldDropper?.DropWhileDragging(draggingDrop);
                        RestoreRigidbody();
                    }

                    StopIgnoringColliders();

                    draggingDrop = null;
                    draggingRb = null;
                    smoothVelocity = Vector3.zero;
                }
            }
        }

        private void TryBeginDrag()
        {
            if (UnityEngine.Camera.main == null) return;
            if (worldDropper == null) return;

            Ray ray = UnityEngine.Camera.main.ScreenPointToRay(Input.mousePosition);

            if (!Physics.Raycast(ray, out var hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore))
                return;

            var drop = hit.collider.GetComponentInParent<FoodDrop>();
            if (drop == null) return;

            draggingDrop = drop;
            smoothVelocity = Vector3.zero;

            // Rigidbody handling
            draggingRb = draggingDrop.GetComponent<Rigidbody>();
            if (draggingRb != null)
            {
                rbWasKinematic = draggingRb.isKinematic;
                rbHadGravity = draggingRb.useGravity;

                draggingRb.isKinematic = true;
                draggingRb.useGravity = false;
            }

            // Ignore the dragged object's colliders while we raycast to ground
            StartIgnoringColliders();

            // Establish baseline Y from ground point once
            if (worldDropper.TryGetDropPoint(Input.mousePosition, out var gp))
            {
                baseDragY = gp.y + dragLift;
            }
            else
            {
                // Fallback: current y + dragLift
                baseDragY = draggingDrop.transform.position.y + dragLift;
            }

            maxAllowedY = baseDragY + Mathf.Max(0f, maxExtraLift);

        }

        private void DragMove()
        {
            if (draggingDrop == null) return;
            if (worldDropper == null) return;

            if (!worldDropper.TryGetDropPoint(Input.mousePosition, out Vector3 groundPoint))
                return;

            // Fixed target position: ground + lift
            Vector3 target = groundPoint + Vector3.up * dragLift;

            Vector3 newPos;

            if (followSmoothTime <= 0f)
            {
                newPos = target;
            }
            else
            {
                newPos = Vector3.SmoothDamp(
                    draggingDrop.transform.position,
                    target,
                    ref smoothVelocity,
                    followSmoothTime,
                    followMaxSpeed,
                    Time.deltaTime
                );
            }

            // Absolute safety clamp (prevents runaway lift forever)
            if (newPos.y > maxAllowedY)
                newPos.y = maxAllowedY;

            SetDraggedPosition(newPos);
        }


        private void SetDraggedPosition(Vector3 pos)
        {
            if (draggingDrop == null) return;

            // Final hard clamp
            if (pos.y > maxAllowedY)
                pos.y = maxAllowedY;

            if (draggingRb != null)
                draggingRb.MovePosition(pos);
            else
                draggingDrop.transform.position = pos;
        }

        private void RestoreRigidbody()
        {
            if (draggingRb == null) return;

            draggingRb.isKinematic = rbWasKinematic;
            draggingRb.useGravity = rbHadGravity;
        }

        private void StartIgnoringColliders()
        {
            StopIgnoringColliders();

            ignoredColliders = draggingDrop != null
                ? draggingDrop.GetComponentsInChildren<Collider>()
                : null;

            if (ignoredColliders == null) return;

            foreach (var c in ignoredColliders)
            {
                if (c != null) c.enabled = false;
            }
        }

        private void StopIgnoringColliders()
        {
            if (ignoredColliders == null) return;

            foreach (var c in ignoredColliders)
            {
                if (c != null) c.enabled = true;
            }

            ignoredColliders = null;
        }
    }
}
