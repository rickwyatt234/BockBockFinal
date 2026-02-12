using UnityEngine;
using BockBock.Core;

namespace BockBock.UI.WorldElements
{
    //Shows a dotted line boundary in the world to indicate playable area limits
    public class WorldBoundaryUIController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LineRenderer lineRenderer;

        [Header("Boundary Settings")]
        public bool useBounds = true;
        public float minX = -33f;
        public float maxX = 33f;
        public float minZ = -33f;
        public float maxZ = 33f;
        public float boundaryHeight = 0.1f; // height above ground to draw the line
        public float dashScrollSpeed = 2f; // speed at which dashes scroll along the line
        private float dashOffset = 0f;

        private void Start()
        {
            DrawBoundary();
        }

        void Update()
        {
            AnimateBoundaryLine();

                var mat = lineRenderer.sharedMaterial;
                if (mat != null && mat.mainTexture != null)
                {
                    dashOffset = (dashOffset + dashScrollSpeed * Time.deltaTime) % 1f;
                    mat.mainTextureOffset = new Vector2(dashOffset, 0f);
                }
        }

        private void AnimateBoundaryLine()
        {
            // slightly slide boundary up and down for visibility
            float offset = Mathf.Sin(Time.time * 2f) * 0.05f;
            Vector3[] positions = new Vector3[lineRenderer.positionCount];
            lineRenderer.GetPositions(positions);
            for (int i = 0; i < positions.Length; i++)
            {
                positions[i].y = boundaryHeight + offset;
            }
            lineRenderer.SetPositions(positions);
        }

        private void DrawBoundary()
        {
            Vector3[] corners = new Vector3[5];
            corners[0] = new Vector3(minX, boundaryHeight, minZ);
            corners[1] = new Vector3(maxX, boundaryHeight, minZ);
            corners[2] = new Vector3(maxX, boundaryHeight, maxZ);
            corners[3] = new Vector3(minX, boundaryHeight, maxZ);
            corners[4] = corners[0]; // Close the loop

            lineRenderer.positionCount = corners.Length;
            lineRenderer.SetPositions(corners);
        }
    }
}
