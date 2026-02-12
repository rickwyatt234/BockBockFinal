using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

using BockBock.UI.WorldElements;

namespace BockBock.Core.Camera
{
    // Controls camera navigation: panning, orbit rotation, zooming
    // RTS-style controls

    public class CameraNavController : MonoBehaviour
    {

        [Header("References")]
        [SerializeField] private Transform cameraTarget;
        [SerializeField] private CinemachineOrbitalFollow orbitalFollow;
        [SerializeField] private WorldBoundaryUIController boundaryUIController;

        [Header("Movement")]
        [SerializeField] private float panSpeed = 20f;
        [SerializeField] private float acceleration = 35f; //amount to accelerate camera movement (10/second)
        [SerializeField] private float deceleration = 400f; //amount to decelerate camera movement (15/second)
        private float decelerationMultiplier = 1f;
        [SerializeField] private float fastMoveMultiplier = 2f; // multiplier when fast move is active (shift key)

        [SerializeField] AnimationCurve moveSpeedZoomCurve = 
            AnimationCurve.Linear(0f, 0.5f, 1f, 1f); 
            // speed multiplier based on zoom level (0=zoomed in, 1=zoomed out)
            // if zoomed in, move slower; if zoomed out, move faster

        [SerializeField] private bool enableEdgeScrolling = true;
        [SerializeField] private float edgeScrollingMargin = 15f; // in pixels
        private Vector2 edgeScrollInput;

        
        Vector3 velocity = Vector3.zero;
        
        [Header("Zoom")]
        [SerializeField] private float zoomSpeedMouse = 0.1f;
        [SerializeField] private float zoomSpeedGamepad = 0.1f;
        [SerializeField] private float zoomSmoothing = 2f;
        [SerializeField] private float scrollWheelMultiplier = 10f; // higher multiplier for scroll

        public float ZoomLevel //value between 0 (zoomed in) and 1 (zoomed out)
        {
            get
            {
                InputAxis axis = orbitalFollow.RadialAxis;
                return Mathf.InverseLerp(axis.Range.x, axis.Range.y, axis.Value);
            }
        }

        [Header("Orbit")]
        [SerializeField] private float orbitSensitivity = 0.5f;
        [SerializeField] private float orbitSmoothing = 5f;
        [SerializeField] private float minimumCameraHeight = 2f;


#region Input System Callbacks

        // References
        private Vector2 moveInput;
        private Vector2 lookInput;
        private float zoomGamepadInput;
        private float zoomMouseInput;
        private bool middleClickInput = false;
        private bool sprintInput;

        void OnSprint(InputValue value)
        {
            sprintInput = value.isPressed;
        }

        void OnMove(InputValue value)
        {
            moveInput = value.Get<Vector2>();
        }
        void OnLook(InputValue value)
        {
            lookInput = value.Get<Vector2>();
        }

        void OnMiddleClick(InputValue value)
        {
            middleClickInput = value.isPressed;
        }

        void OnZoomGamepad(InputValue value)
        {
            zoomGamepadInput = value.Get<float>();
        }
        void OnZoomMouse(InputValue value)
        {
            zoomMouseInput = value.Get<float>();
        }
    
#endregion

#region Unity Methods
    private void LateUpdate()
        {
            float deltaTime = Time.unscaledDeltaTime; // in case came pause or slow time

            UpdateEdgeScrolling();
            UpdateMovement(deltaTime);
            UpdateOrbit(deltaTime);
            UpdateZoom(deltaTime);
        }

#endregion

#region Control Methods

    private void UpdateEdgeScrolling()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        edgeScrollInput = Vector2.zero; // reset

        if (mousePosition.x <= edgeScrollingMargin && enableEdgeScrolling) // left edge
        {
            edgeScrollInput.x = -1f;
        }
        else if (mousePosition.x >= Screen.width - edgeScrollingMargin && enableEdgeScrolling)// right edge
        {
            edgeScrollInput.x = 1f;
        }

        if (mousePosition.y <= edgeScrollingMargin && enableEdgeScrolling) // bottom edge
        {
            edgeScrollInput.y = -1f;
        }
        else if (mousePosition.y >= Screen.height - edgeScrollingMargin && enableEdgeScrolling) // top edge
        {
            edgeScrollInput.y = 1f;
        }
    }

    private void UpdateMovement(float deltaTime)
        {
            Vector3 right = UnityEngine.Camera.main.transform.right; // get camera right vector
            right.y = 0f; // flatten to horizontal plane
            right.Normalize(); // normalize

            Vector3 forward = UnityEngine.Camera.main.transform.forward; // get camera forward vector
            forward.y = 0f;
            forward.Normalize();

            Vector3 inputVector = new Vector3(moveInput.x + edgeScrollInput.x, 0f, 
                moveInput.y + edgeScrollInput.y); // combine input and edge scrolling
            inputVector.Normalize();

            float zoomMultiplier = moveSpeedZoomCurve.Evaluate(ZoomLevel); // get speed multiplier based on zoom level

            Vector3 targetVelocity = inputVector * panSpeed * zoomMultiplier; // target velocity based on input
            float sprintFactor = 1f;

            if (sprintInput)
            {
                targetVelocity *= fastMoveMultiplier; // increase speed when sprint is active

                sprintFactor = fastMoveMultiplier;
            }

            if (inputVector.sqrMagnitude > 0.01f) // if there is input
            {
                // Accelerate towards target velocity
                velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * sprintFactor *deltaTime);

                if (sprintInput)
                {
                    decelerationMultiplier = fastMoveMultiplier;
                }
            }
            else
            {
                // Deccelerate to zero
                velocity = Vector3.MoveTowards(velocity, Vector3.zero, deceleration * decelerationMultiplier * deltaTime);
            }


            Vector3 motion = velocity * deltaTime; // calculate motion this frame
            cameraTarget.position += forward * motion.z + right * motion.x; // apply motion

            // Clamp to bounds
            if (boundaryUIController.useBounds)
            {
                Vector3 pos = cameraTarget.position;
                pos.x = Mathf.Clamp(pos.x, boundaryUIController.minX, boundaryUIController.maxX);
                pos.z = Mathf.Clamp(pos.z, boundaryUIController.minZ, boundaryUIController.maxZ);
                cameraTarget.position = pos;
            }

            if (velocity.sqrMagnitude <= 0.01f)
            {
                decelerationMultiplier = 1f; // reset decel multiplier
            }
        }
        

    private void UpdateOrbit(float deltaTime)
    {
        // Check for gamepad right stick OR middle mouse button
        bool canOrbit = middleClickInput;
        
        // Check if gamepad is connected and right stick has input
        if (Gamepad.current != null)
        {
            Vector2 rightStick = Gamepad.current.rightStick.ReadValue();
            if (rightStick.sqrMagnitude > 0.01f) // deadzone check
            {
                canOrbit = true;
            }
        }
        
        Vector2 orbitInput = lookInput * (canOrbit ? 1f : 0f);
        orbitInput *= orbitSensitivity;

        InputAxis horizontalAxis = orbitalFollow.HorizontalAxis;
        InputAxis verticalAxis = orbitalFollow.VerticalAxis;

        horizontalAxis.Value = Mathf.Lerp(horizontalAxis.Value, horizontalAxis.Value + orbitInput.x, orbitSmoothing * deltaTime);
        verticalAxis.Value = Mathf.Lerp(verticalAxis.Value, verticalAxis.Value - orbitInput.y, orbitSmoothing * deltaTime);

        verticalAxis.Value = Mathf.Clamp(verticalAxis.Value, minimumCameraHeight, verticalAxis.Range.y);

        orbitalFollow.HorizontalAxis = horizontalAxis;
        orbitalFollow.VerticalAxis = verticalAxis;
    }

    private void UpdateZoom(float deltaTime)
    {
        InputAxis axis = orbitalFollow.RadialAxis;
        float current = axis.Value;

        // Mouse scroll — impulse
        if (Mathf.Abs(zoomMouseInput) > 0.01f)
        {
            current -= zoomMouseInput * zoomSpeedMouse * scrollWheelMultiplier;
            zoomMouseInput = 0f; // consume impulse
        }

        // Gamepad — continuous
        if (Mathf.Abs(zoomGamepadInput) > 0.01f)
        {
            float target = current - zoomGamepadInput * zoomSpeedGamepad * deltaTime;
            current = Mathf.Lerp(current, target, zoomSmoothing * deltaTime);
        }

        axis.Value = Mathf.Clamp(current, axis.Range.x, axis.Range.y);
        orbitalFollow.RadialAxis = axis;
    }



#endregion

    private void OnDrawGizmos() 
    {
        //draw boundary box in editor, but set it 50 units higher because terrain is also 50 units higher
        if (boundaryUIController == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(new Vector3((boundaryUIController.minX + boundaryUIController.maxX) * 0.5f, 50f, (boundaryUIController.minZ + boundaryUIController.maxZ) * 0.5f),
            new Vector3(boundaryUIController.maxX - boundaryUIController.minX, 0f, boundaryUIController.maxZ - boundaryUIController.minZ)); // draw bounds
    }
    }
}
