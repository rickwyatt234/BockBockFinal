using System;
using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Chicken.Data
{
    /// <summary>
    /// Serializable snapshot of a Chicken MonoBehaviour for persistence in RunState.
    /// </summary>
    [Serializable]
    public class ChickenSave
    {
        public string chickenId;
        public string displayName;

        public float fullness;
        public float health;
        public float stress;
        public float entropy;
        public float luck;
        public List<string> itemsEatenIds = new();
        public List<string> visualTags = new();

        // Cursor into itemsEatenIds for "what was eaten today"
        public int eatenCursor;

        public bool isDead;

        public static ChickenSave CreateSnapshotFromChicken(Chicken chicken)
        {
            return new ChickenSave
            {
                chickenId = chicken.ChickenId,
                displayName = chicken.DisplayName,
                fullness = chicken.Fullness,
                health = chicken.Health,
                stress = chicken.Stress,
                entropy = chicken.Entropy,
                luck = chicken.Luck,
                itemsEatenIds = new List<string>(chicken.ItemsEatenIds),
                visualTags = new List<string>(chicken.VisualTags),
                eatenCursor = 0, // first snapshot: start cursor at 0; DayResolver will advance after first night
                isDead = chicken.IsDead
            };
        }

        public void ApplyToChicken(Chicken chicken)
        {
            chicken.SetRuntime(
                chickenId,
                displayName,
                fullness,
                health,
                stress,
                entropy,
                luck,
                itemsEatenIds,
                visualTags,
                isDead
            );
        }
    }

    public static class ChickenSaveUtils
    {
        public static ChickenSave FindById(List<ChickenSave> saves, string id)
        {
            if (saves == null || string.IsNullOrWhiteSpace(id)) return null;
            return saves.Find(s => s != null && s.chickenId == id);
        }

        /// <summary>
        /// Upserts a ChickenSave into RunState list based on chickenId.
        /// </summary>
        public static void Upsert(List<ChickenSave> saves, ChickenSave snapshot)
        {
            if (saves == null || snapshot == null || string.IsNullOrWhiteSpace(snapshot.chickenId)) return;

            int idx = saves.FindIndex(s => s != null && s.chickenId == snapshot.chickenId);
            if (idx >= 0) saves[idx] = snapshot;
            else saves.Add(snapshot);
        }
    }
}
