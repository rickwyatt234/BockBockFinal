using System.Text;
using TMPro;
using UnityEngine;

using BockBock.Core.Framework;

namespace BockBock.Core.DaySystem
{
    public class ResultsUIController : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text headerText;
        [SerializeField] private TMP_Text summaryText;
        [SerializeField] private TMP_Text chickenListText;

        private void Start()
        {
            var root = GameRoot.Instance;
            if (root == null || root.State == null)
            {
                SetAll("No GameRoot/State found.");
                return;
            }

            var s = root.State;
            var r = s.todaySummary;

            if (r == null)
            {
                SetAll("No day summary found.\nDid you call DayResolver.ResolveEndOfDay before loading Results?");
                return;
            }

            if (headerText != null)
                headerText.text = $"Day {r.dayIndex} Results";

            if (summaryText != null)
            {
                int net = (r.moneyEnd - r.moneyStart);
                summaryText.text =
                    $"Money made today: {r.moneyEarnedToday}\n" +
                    $"Money: {r.moneyStart} → {r.moneyEnd}\n" +
                    $" (Net {net})\n" +
                    $"Eggs Sold: {r.eggsSoldToday}\n" +
                    $"Deaths today: {r.deathsToday?.Count ?? 0}";
            }

            if (chickenListText != null)
            {
                var sb = new StringBuilder();
                if (r.chickens != null)
                {
                    for (int i = 0; i < r.chickens.Count; i++)
                    {
                        var c = r.chickens[i];
                        if (c == null) continue;

                        string status = c.isDead ? "DEAD" : "Alive";

                        sb.AppendLine($"{c.displayName}: {status}");
                        // Show eggs produced yesterday (previous day), but only if not day 1
                        if (r.dayIndex > 1)
                        {
                            var eggsPreviousDay = s.eggsToCollect.FindAll(e => e.dayIndex == r.dayIndex - 1 && e.chickenId == c.chickenId);
                            sb.AppendLine($"  Eggs produced today: {string.Join(", ", eggsPreviousDay.ConvertAll(e => e.eggArchetypeId))}");
                        }
                        else
                        {
                            sb.AppendLine($"  Eggs produced today: None");
                        }
                        sb.AppendLine();
                    }
                }

                chickenListText.text = sb.Length > 0 ? sb.ToString() : "No chickens recorded.";
            }
        }

        private void SetAll(string msg)
        {
            if (headerText != null) headerText.text = "Results";
            if (summaryText != null) summaryText.text = msg;
            if (chickenListText != null) chickenListText.text = "";
        }

        // Wire this to your "Next Day" button
        public void OnNextDay()
        {
            GameRoot.Instance?.Save();
            DayResolver.StartNewDay(GameRoot.Instance?.State);
            GameRoot.Instance.GoToPen();
        }
    }
}
