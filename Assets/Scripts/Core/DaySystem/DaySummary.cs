using System;
using System.Collections.Generic;

namespace BockBock.Core.DaySystem
{
    [Serializable]
    public class DaySummary
    {
        public int dayIndex;

        // Economy (you can expand later)
        public int moneyStart;
        public int moneyEnd;
        public int moneyEarnedToday;
        public int moneySpentToday;
        public int totalMoneyEarnedToday;
        public int eggsProducedOvernight;
        public int eggsSoldToday;

        // Chickens
        public List<ChickenSummary> chickens = new();
        public List<string> deathsToday = new();
        public List<string> boughtToday = new(); // keep for future.

        [Serializable]
        public class ChickenSummary
        {
            public string chickenId;
            public string displayName;

            public bool isDead;

            public float fullness;
            public float health;
            public float stress;
            public float entropy;

            public int eggsProducedOvernight;
        }
    }
}
