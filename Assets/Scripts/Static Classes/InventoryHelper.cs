using System.Collections.Generic;

using BockBock.Core.Framework;
    public static class InventoryHelper
    {
        public static int GetCount(List<InventoryStack> inv, string itemId)
        {
            if (inv == null || string.IsNullOrWhiteSpace(itemId)) return 0;

            for (int i = 0; i < inv.Count; i++)
            {
                var s = inv[i];
                if (s != null && s.itemId == itemId)
                    return s.count;
            }
            return 0;
        }

        public static bool Add(List<InventoryStack> inv, string itemId, int amount)
        {
            if (inv == null || string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;

            for (int i = 0; i < inv.Count; i++)
            {
                var s = inv[i];
                if (s != null && s.itemId == itemId)
                {
                    s.count += amount;
                    return true;
                }
            }

            inv.Add(new InventoryStack { itemId = itemId, count = amount });
            return true;
        }
        

        public static bool Remove(List<InventoryStack> inv, string itemId, int amount)
        {
            if (inv == null || string.IsNullOrWhiteSpace(itemId) || amount <= 0) return false;

            for (int i = 0; i < inv.Count; i++)
            {
                var s = inv[i];
                if (s == null || s.itemId != itemId) continue;

                if (s.count < amount) return false;

                s.count -= amount;
                if (s.count <= 0)
                    inv.RemoveAt(i);

                return true;
            }

            return false;
        }




            public static void AddEgg(
            List<EggRecord> eggs,
            string archetypeId,
            float worth = -1f,
            string chickenId = null,
            int dayIndex = -1
        )
        {
            if (eggs == null || string.IsNullOrWhiteSpace(archetypeId))
                return;

            var egg = new EggRecord
            {
                eggArchetypeId = archetypeId,
                worth = worth > 0f ? worth : 0f,
                chickenId = chickenId,
                dayIndex = dayIndex
            };

            eggs.Add(egg);
        }

        public static int GetEggCount(List<EggRecord> eggs, string archetypeId)
        {
            if (eggs == null || string.IsNullOrWhiteSpace(archetypeId))
                return 0;

            int count = 0;
            for (int i = 0; i < eggs.Count; i++)
            {
                if (eggs[i] != null && eggs[i].eggArchetypeId == archetypeId)
                    count++;
            }

            return count;
        }

        public static bool RemoveOneEgg(List<EggRecord> eggs, string archetypeId)
        {
            if (eggs == null || string.IsNullOrWhiteSpace(archetypeId))
                return false;

            for (int i = 0; i < eggs.Count; i++)
            {
                if (eggs[i] != null && eggs[i].eggArchetypeId == archetypeId)
                {
                    eggs.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }
    }
