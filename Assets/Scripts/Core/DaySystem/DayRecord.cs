using UnityEngine;
using System;
using System.Collections.Generic;

//At resolve end of the day, store a DayRecord for history tracking. All the same stuff as DaySummary.
namespace BockBock.Core.DaySystem
{
    [Serializable]
    public class DayRecord : MonoBehaviour
    {
            public int dayIndex;

            public int moneyStartThatDay;
            public int moneyEndThatDay;
            public int moneyEarnedThatDay;
            public int moneySpentThatDay;
            public int totalMoneyEarnedThatDay;
            public int eggsProducedThatNight;
            public int eggsSoldThatDay;

            public List<DaySummary.ChickenSummary> chickens = new();
            public List<string> deaths = new();
            public List<string> bought = new(); 
    }

}

