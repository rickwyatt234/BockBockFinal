using System.Collections.Generic;
using BockBock.Core.Framework;
using UnityEngine;

namespace BockBock.Chicken.Data
{
    [RequireComponent(typeof(Chicken))]
    public class ChickenSynchronizer : MonoBehaviour
    {
        private Chicken chicken;

        private void Awake()
        {
            chicken = GetComponent<Chicken>();
        }

        private void Start()
        {
            LoadFromRunState();
        }

        private void OnDisable()
        {
            SaveToRunState();
        }

        private void OnApplicationQuit()
        {
            SaveToRunState();
        }

        private void LoadFromRunState()
        {
            var root = GameRoot.Instance;
            if (root == null) return;

            var S = root.State;
            if (S == null) return;

            S.chickens ??= new List<ChickenSave>();

            var snapshot = ChickenSaveUtils.FindById(S.chickens, chicken.ChickenId);
            if (snapshot == null)
            {
                // First time seeing this chicken: create snapshot from current inspector defaults
                snapshot = ChickenSave.CreateSnapshotFromChicken(chicken);
                ChickenSaveUtils.Upsert(S.chickens, snapshot);
                root.Save();
                return;
            }

            snapshot.ApplyToChicken(chicken);
        }

        public void SaveToRunState()
        {
            var root = GameRoot.Instance;
            if (root == null) return;

            var S = root.State;
            if (S == null) return;

            S.chickens ??= new List<ChickenSave>();

            var snapshot = ChickenSave.CreateSnapshotFromChicken(chicken);

            // Preserve eatenCursor across snapshots (otherwise it resets to 0 every time)
            var existing = ChickenSaveUtils.FindById(S.chickens, chicken.ChickenId);
            if (existing != null) snapshot.eatenCursor = existing.eatenCursor;

            ChickenSaveUtils.Upsert(S.chickens, snapshot);
            root.Save();
        }
    }
}
