using UnityEngine;

namespace BockBock.EggSystem
{
    [CreateAssetMenu(menuName = "Egg Archetype Matrix")]
    public class EggArchetypeMatrix : ScriptableObject
    {
        private const int BandsPerAxis = 4;
        private const int CellsPerLayer = BandsPerAxis * BandsPerAxis; // 16
        private const int TotalCells = CellsPerLayer * BandsPerAxis;   // 64

        [Header("Band Cuts (quartiles by default)")]
        [SerializeField] private float[] healthCuts = new float[3] { 0.25f, 0.50f, 0.75f };
        [SerializeField] private float[] stressCuts = new float[3] { 0.25f, 0.50f, 0.75f };
        [SerializeField] private float[] entropyCuts = new float[3] { 0.25f, 0.50f, 0.75f };

        [Header("Cell → Archetype Id (length must be 64)")]
        [Tooltip("Index = (entropyBand * 16) + (stressBand * 4) + healthBand")]
        [SerializeField] private string[] cellArchetypeIds = new string[TotalCells];

        [Header("Fallback")]
        [SerializeField] private string fallbackArchetypeId = "Normal";

        private void OnValidate()
        {
            ValidateCuts();
            ValidateCellsArray();
        }

        public string Resolve(float health01, float stress01, float entropy01)
        {
            int idx = GetCellIndex(health01, stress01, entropy01);

            if (cellArchetypeIds == null || idx < 0 || idx >= cellArchetypeIds.Length)
                return fallbackArchetypeId;

            string id = cellArchetypeIds[idx];
            return string.IsNullOrWhiteSpace(id) ? fallbackArchetypeId : id;
        }

        /// <summary>
        /// Debug helper that explains how (health, stress, entropy) resolve
        /// into bands, a cell index, and a final archetype id.
        /// </summary>
        public string Explain(float health01, float stress01, float entropy01)
        {
            GetBands(health01, stress01, entropy01, out int h, out int s, out int e);
            int idx = GetCellIndexFromBands(h, s, e);

            string id =
                (cellArchetypeIds != null &&
                 idx >= 0 &&
                 idx < cellArchetypeIds.Length &&
                 !string.IsNullOrWhiteSpace(cellArchetypeIds[idx]))
                ? cellArchetypeIds[idx]
                : fallbackArchetypeId;

            return
                $"Health {health01:0.00} → H{h}, " +
                $"Stress {stress01:0.00} → S{s}, " +
                $"Entropy {entropy01:0.00} → E{e} | " +
                $"Index {idx} → '{id}'";
        }

        public int GetCellIndex(float health01, float stress01, float entropy01)
        {
            GetBands(health01, stress01, entropy01, out int h, out int s, out int e);
            return GetCellIndexFromBands(h, s, e);
        }

        public void GetBands(float health01, float stress01, float entropy01, out int h, out int s, out int e)
        {
            ValidateCuts();

            h = BandIndex(health01, healthCuts[0], healthCuts[1], healthCuts[2]);
            s = BandIndex(stress01, stressCuts[0], stressCuts[1], stressCuts[2]);
            e = BandIndex(entropy01, entropyCuts[0], entropyCuts[1], entropyCuts[2]);
        }

        public int GetCellIndexFromBands(int h, int s, int e)
        {
            h = Mathf.Clamp(h, 0, 3);
            s = Mathf.Clamp(s, 0, 3);
            e = Mathf.Clamp(e, 0, 3);

            return (e * CellsPerLayer) + (s * BandsPerAxis) + h;
        }

        private static int BandIndex(float value01, float c0, float c1, float c2)
        {
            value01 = Mathf.Clamp01(value01);
            if (value01 < c0) return 0;
            if (value01 < c1) return 1;
            if (value01 < c2) return 2;
            return 3;
        }

        private void ValidateCuts()
        {
            if (healthCuts == null || healthCuts.Length != 3) healthCuts = new float[3] { 0.25f, 0.50f, 0.75f };
            if (stressCuts == null || stressCuts.Length != 3) stressCuts = new float[3] { 0.25f, 0.50f, 0.75f };
            if (entropyCuts == null || entropyCuts.Length != 3) entropyCuts = new float[3] { 0.25f, 0.50f, 0.75f };
        }

        private void ValidateCellsArray()
        {
            if (cellArchetypeIds == null || cellArchetypeIds.Length != TotalCells)
                cellArchetypeIds = new string[TotalCells];
        }
    }
}
