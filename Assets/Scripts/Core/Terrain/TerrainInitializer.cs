using UnityEngine;
using BockBock.UI.WorldElements;

namespace BockBock.Core.Terrain
{
        // Initializes terrain texture layout for playable area and out-of-bounds areas
        public class TerrainInitializer : MonoBehaviour
        {
            [SerializeField] private WorldBoundaryUIController boundaryController;

            [Header("References")]
            [SerializeField] private UnityEngine.Terrain terrain;

            [Header("World Layout (meters, centered)")]
            [SerializeField] private float playableVisualSize = 94f;   // visual cracked mud square
            [SerializeField] private float edgeDirtBand = 6f;           // around playable visual
            // out-of-bounds is everything else

            [Header("Layer Indices (match TerrainLayer order)")]
            [SerializeField] private int crackedMudLayer = 0;
            [SerializeField] private int dirtLayer = 1;
            [SerializeField] private int grassLayer = 2;


            private void Start()
            {
                InitializeLayout();
                // Set boundary controller limits to match playable area
            }
        [ContextMenu("Initialize Terrain Visual Layout")]
            public void InitializeLayout()
            {
                if (terrain == null)
                {
                    Debug.LogError("Terrain not assigned.");
                    return;
                }

                TerrainData data = terrain.terrainData;
                int aw = data.alphamapWidth;
                int ah = data.alphamapHeight;
                int layers = data.alphamapLayers;

                if (crackedMudLayer >= layers || dirtLayer >= layers || grassLayer >= layers)
                {
                    Debug.LogError("Layer index out of range. Check TerrainLayer order vs indices.");
                    return;
                }

                float[,,] maps = new float[ah, aw, layers];

                float terrainW = data.size.x;
                float terrainL = data.size.z;

                float centerX = terrainW * 0.5f;
                float centerZ = terrainL * 0.5f;

                float playableHalf = playableVisualSize * 0.5f;

                float pMinX = centerX - playableHalf;
                float pMaxX = centerX + playableHalf;
                float pMinZ = centerZ - playableHalf;
                float pMaxZ = centerZ + playableHalf;

                for (int z = 0; z < ah; z++)
                {
                    float wz = (z / (float)(ah - 1)) * terrainL;

                    for (int x = 0; x < aw; x++)
                    {
                        float wx = (x / (float)(aw - 1)) * terrainW;

                        // Default: out of bounds grass everywhere
                        int chosen = grassLayer;

                        // Check if inside playable visual square
                        bool insidePlayable =
                            wx >= pMinX && wx <= pMaxX &&
                            wz >= pMinZ && wz <= pMaxZ;

                        if (insidePlayable)
                        {
                            chosen = crackedMudLayer;
                        }
                        else
                        {
                            // If outside, but within edge dirt band distance to playable square => edge dirt
                            float dx = Mathf.Max(pMinX - wx, 0f, wx - pMaxX);
                            float dz = Mathf.Max(pMinZ - wz, 0f, wz - pMaxZ);
                            float distToPlayable = Mathf.Sqrt(dx * dx + dz * dz);

                            if (distToPlayable <= edgeDirtBand)
                                chosen = dirtLayer;
                        }

                        // Write 1-hot weights
                        for (int l = 0; l < layers; l++) maps[z, x, l] = 0f;
                        maps[z, x, chosen] = 1f;
                    }
                }

                data.SetAlphamaps(0, 0, maps);
                Debug.Log("Terrain visual layout initialized.");
            }
        }
}
