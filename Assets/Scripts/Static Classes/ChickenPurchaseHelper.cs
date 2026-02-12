using System;
using System.Collections.Generic;
using BockBock.Core.Framework;
using BockBock.Chicken.Data;

    public static class ChickenPurchaseHelper
    {
        // Creates a new ChickenSave with reasonable defaults (no scene spawn).
        public static ChickenSave CreateNewChickenSave(string displayName)
        {
            return new ChickenSave
            {
                chickenId = Guid.NewGuid().ToString(),
                displayName = string.IsNullOrWhiteSpace(displayName) ? GetRandomChickenName(): displayName,
                fullness = UnityEngine.Random.Range(0.3f, 0.8f),
                health = UnityEngine.Random.Range(0.25f, 1f),
                stress = UnityEngine.Random.Range(0f, 0.5f),
                entropy = 0f,
                luck = UnityEngine.Random.Range(-1f, 2f),
                itemsEatenIds = new List<string>(),
                visualTags = new List<string>(),
                eatenCursor = 0,
                isDead = false
            };
        }

        public static void AddPurchasedChickensToRunState(RunState state, int count)
        {
            if (state == null || count <= 0) return;

            state.chickens ??= new List<ChickenSave>();
            state.pendingChickenNameIds ??= new List<string>();

            for (int i = 0; i < count; i++)
            {
                var save = CreateNewChickenSave(GetRandomChickenName());
                ChickenSaveUtils.Upsert(state.chickens, save);

                // Enqueue for naming unless skip is already enabled
                if (!state.skipChickenNaming)
                    state.pendingChickenNameIds.Add(save.chickenId);
            }
        }

        public static ChickenSave GetNextPendingNameTarget(RunState state)
        {
            if (state == null || state.pendingChickenNameIds == null) return null;
            if (state.pendingChickenNameIds.Count == 0) return null;

            var id = state.pendingChickenNameIds[0];
            return ChickenSaveUtils.FindById(state.chickens, id);
        }

        public static void PopPending(RunState state)
        {
            if (state?.pendingChickenNameIds == null || state.pendingChickenNameIds.Count == 0) return;
            state.pendingChickenNameIds.RemoveAt(0);
        }



        public static void RemoveRandomChicken(RunState state)
        {
            if (state == null || state.chickens == null || state.chickens.Count == 0) return;

            int index = UnityEngine.Random.Range(0, state.chickens.Count);
            state.chickens.RemoveAt(index);
        }
        

        public static string GetRandomChickenName()
        {
            var names = new List<string>
            {
                "Clucky",
                "Feathers",
                "Nugget",
                "Pecky",
                "Wings",
                "Bawkster",
                "Chirpy",
                "Scramble",
                "Sunny",
                "Doodle",
                "Fluffy",
                "Henrietta",
                "Eggbert",
                "Coco",
                "Peeper"
            };

            int index = UnityEngine.Random.Range(0, names.Count);
            return names[index];
        }
    }
