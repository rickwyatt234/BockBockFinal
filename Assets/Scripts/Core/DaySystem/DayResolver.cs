using System.Collections.Generic;
using BockBock.Core.Framework;
using BockBock.Chicken.Data;
using UnityEngine;

namespace BockBock.Core.DaySystem
{
    public static partial class DayResolver
    {
        private const float OvernightHungerGain = 0.12f;
        private const float OvernightStressRecovery = 0.10f;
        private const float StarvationThreshold = 0.85f;
        private const float StarvationHealthLoss = 0.18f;
        private const float RestHealthRegen = 0.08f;
        private const float EntropyDampen = 0.03f;

        public static void StartNewDay(RunState s)
        {
            if (s == null) return;

            // Reset today's summary
            s.todaySummary = new DaySummary
            {
                dayIndex = (s.todaySummary != null) ? s.todaySummary.dayIndex + 1 : 1,
                moneyStart = s.money,
                moneyEnd = s.money,
                moneyEarnedToday = 0,
                moneySpentToday = 0,
                eggsProducedOvernight = 0,
                eggsSoldToday = 0,
                chickens = new List<DaySummary.ChickenSummary>(),
                deathsToday = new List<string>(),
                boughtToday = new List<string>()
            };

            // Reset daily interaction caps
            s.petAppliedToday.Clear();
            s.strangleAppliedToday.Clear();

            // Sync chicken states from scene objects into run state at start of day
            SyncChickensFromSceneIntoRunState(s);

            //Add a world event for the day
            WorldEventHelper.GenerateDailyWorldEvents(s);
        }


        public static void ResolveEndOfDay(RunState s)
        {
            if (s == null) return;

            // Get config references
            var config = GameRoot.Instance != null ? GameRoot.Instance.Config : null;
            var matrix = config != null ? config.eggMatrix : null;
            var eggDb = config != null ? config.eggDatabase : null;

            // Process each chicken independently
            for (int i = 0; i < s.chickens.Count; i++)
            {
                var c = s.chickens[i];
                if (c == null || string.IsNullOrWhiteSpace(c.chickenId))
                    continue;

                bool wasDeadAtStartOfResolve = c.isDead;
                int chickenEggsCountToday = 0;

                // If dead, still record entry and skip logic
                if (c.isDead)
                {
                    // record entry for later summary
                    s.deadChickens.Add(c);
                    continue;
                }


                // 2) Roll eggs for this chicken (0..N)
                float expectedEggs = ComputeExpectedEggs(c);

                for (int e = 0; e < expectedEggs; e++)
                {
                    string eggId = matrix != null
                        ? matrix.Resolve(c.health, c.stress, c.entropy)
                        : "Normal";

                    var eggData = eggDb != null ? eggDb.GetById(eggId) : null;
                    float baseWorth = eggData != null ? eggData.baseWorth : 10f;

                    var tags = new List<string>();
                    if (eggData != null && eggData.tags != null && eggData.tags.Count > 0)
                        tags.AddRange(eggData.tags);

                    s.eggsToCollect.Add(new EggRecord
                    {
                        dayIndex = s.todaySummary.dayIndex,
                        chickenId = c.chickenId,
                        eggArchetypeId = eggId,
                        worth = baseWorth,
                        tags = tags
                    });

                    chickenEggsCountToday++;
                }

                // 3) Overnight stat settlement
                ApplyOvernight(c);

                // 4) Death check (end-of-day)
                if (c.health <= 0f)
                {
                    c.health = 0f;
                    c.isDead = true;
                }

                // If newly died during resolve, record death
                if (!wasDeadAtStartOfResolve && c.isDead)
                    s.deadChickens.Add(c);


                // Record per-chicken summary
                s.todaySummary.chickens.Add(new DaySummary.ChickenSummary
                {
                    chickenId = c.chickenId,
                    displayName = c.displayName,
                    isDead = c.isDead,
                    fullness = c.fullness,
                    health = c.health,
                    stress = c.stress,
                    entropy = c.entropy,
                    eggsProducedOvernight = chickenEggsCountToday,
                });
            }

            // 5) Decrement time
            s.daysRemaining = Mathf.Max(0, s.daysRemaining - 1);

            // --- Finalize summary ---
            int eggsToCollectEnd = s.eggsToCollect.Count;
            int eggsToCollectStart = eggsToCollectEnd - s.todaySummary.chickens.Count;

            s.todaySummary.eggsProducedOvernight = eggsToCollectEnd - eggsToCollectStart;

            //Create DayRecord for history tracking
            var dayRecord = new DayRecord
            {
                dayIndex = s.todaySummary.dayIndex,
                moneyStartThatDay = s.todaySummary.moneyStart,
                moneyEndThatDay = s.todaySummary.moneyEnd,
                moneyEarnedThatDay = s.todaySummary.moneyEarnedToday,
                moneySpentThatDay = s.todaySummary.moneySpentToday,
                totalMoneyEarnedThatDay = s.todaySummary.totalMoneyEarnedToday,
                eggsProducedThatNight = s.todaySummary.eggsProducedOvernight,
                eggsSoldThatDay = s.todaySummary.eggsSoldToday,
                chickens = new List<DaySummary.ChickenSummary>(s.todaySummary.chickens),
                deaths = new List<string>(s.todaySummary.deathsToday),
                bought = new List<string>(s.todaySummary.boughtToday)
            };
            // Add to run state history
            s.dayHistory.Add(dayRecord);

        }

        private static float ComputeExpectedEggs(ChickenSave c)
        {
            // Base expected eggs from fullness
            float expected = c.fullness * 1.5f; // max 1.5 egg from fullness
            //c.Luck increases expected eggs
            expected += c.luck;
            
            //Round to nearest whole number
            expected = Mathf.Round(expected);
            return Mathf.Max(0f, expected);
        }

        private static void ApplyOvernight(ChickenSave c)
        {
            c.fullness = Mathf.Clamp01(c.fullness - OvernightHungerGain);
            c.stress = Mathf.Clamp01(c.stress - OvernightStressRecovery);
            c.entropy = Mathf.Clamp01(c.entropy - EntropyDampen);

            if (c.fullness >= StarvationThreshold)
                c.health = Mathf.Clamp01(c.health - StarvationHealthLoss); // starvation damage
            else if (c.stress <= 0.5f)
                c.health = Mathf.Clamp01(c.health + RestHealthRegen); // rest regen from low stress
        }

        private static void SyncChickensFromSceneIntoRunState(RunState s)
        {
            if (s == null) return;

            s.chickens ??= new List<ChickenSave>();

            var syncs = UnityEngine.Object.FindObjectsByType<ChickenSynchronizer>(FindObjectsSortMode.None);
            for (int i = 0; i < syncs.Length; i++)
            {
                if (syncs[i] == null) continue;
                syncs[i].SaveToRunState();
            }
        }
    }
}
