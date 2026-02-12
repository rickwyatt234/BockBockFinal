using System.Collections.Generic;

using BockBock.Core.Framework;

    public struct EggStackView
    {
        public string archetypeId;
        public int count;
        public float totalWorth;
    }

    public static class EggStackHelper
    {
        public static List<EggStackView> BuildStacks(List<EggRecord> eggs)
        {
            var map = new Dictionary<string, EggStackView>();

            if (eggs == null) return new List<EggStackView>();

            for (int i = 0; i < eggs.Count; i++)
            {
                var e = eggs[i];
                if (e == null || string.IsNullOrWhiteSpace(e.eggArchetypeId)) continue;

                if (!map.TryGetValue(e.eggArchetypeId, out var stack))
                {
                    stack = new EggStackView
                    {
                        archetypeId = e.eggArchetypeId,
                        count = 0,
                        totalWorth = 0f
                    };
                }

                stack.count += 1;
                stack.totalWorth += e.worth; // you already store worth on EggRecord
                map[e.eggArchetypeId] = stack;
            }

            return new List<EggStackView>(map.Values);
        }
    }
