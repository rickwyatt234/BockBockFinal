using System;
using System.Collections.Generic;
using BockBock.Chicken.Data;
using BockBock.Core.DaySystem;

namespace BockBock.Core.Framework
{
    [Serializable]
    public class RunState
    {
        public int daysRemaining;
        public int money;
    
        public int totalMoneySpent;
        public int totalMoneyEarned;

        public List<InventoryStack> inventory = new();
        public List<EggRecord> eggs = new();
        public List<EggRecord> eggsToCollect = new();
        public List<ChickenSave> chickens = new();
        public List<ChickenSave> deadChickens = new();
        public List<DayRecord> dayHistory = new();

        public DaySummary todaySummary;

        public List<string> pendingChickenNameIds = new();
        public bool skipChickenNaming;

        public bool introPlayed;

        // Daily interaction caps (not serialized, reset at end of day)
        [System.NonSerialized]
        public Dictionary<string, float> petAppliedToday = new();
        [System.NonSerialized]
        public Dictionary<string, float> strangleAppliedToday = new();
    }


    [Serializable]
    public class EggRecord
    {
        public int dayIndex;
        public string chickenId;

        public string eggArchetypeId;
        public List<string> tags = new();

        public float worth;
    }

}
    [Serializable]
    public class InventoryStack
    {
        public string itemId;
        public int count;
    }
