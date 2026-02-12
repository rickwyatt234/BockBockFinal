using UnityEngine;
using System.Collections.Generic;

using BockBock.Core.Framework;
using BockBock.UI.HUD.Alerts;
using BockBock.Core.Databases.Events;

public class WorldEventHelper : MonoBehaviour
{
    //World database scriptable object reference for accessing world events from a list
    public static void GenerateDailyWorldEvents(RunState state)
    {
        if (state == null) return;
        //if day 1, don't add an event
        if (state.todaySummary != null && state.todaySummary.dayIndex <= 1) return;

        // Example: Add a random event from the database each day
        var config = GameRoot.Instance != null ? GameRoot.Instance.Config : null;
        var worldEventDatabase = config != null ? config.worldEventDatabase : null;

        if (worldEventDatabase != null)
        {
            WorldEvent randomEvent = GetRandomEvent();
            if (randomEvent != null)
            {
                //Debug.Log($"[WorldEventHelper] Adding event: {randomEvent.eventName} (ID: {randomEvent.eventID})");

                AlertManager.Instance.AddEvent(randomEvent);
                //Remove event from pool so it doesn't repeat
                ///////RemoveEventFromPool(randomEvent.eventID);
            }
            else
            {
                Debug.Log("[WorldEventHelper] No random event selected");
            }
        }
    }

    private static WorldEvent GetRandomEvent()
    {
        var config = GameRoot.Instance != null ? GameRoot.Instance.Config : null;
        var worldEventDatabase = config != null ? config.worldEventDatabase : null;

        if (worldEventDatabase != null)
        {
            var availableEvents = GetAllEvents();
            if (availableEvents.Count > 0)
            {
                int randomIndex = Random.Range(0, availableEvents.Count);
                return availableEvents[randomIndex];
            }
        }
        return null;
    }

    private static List<WorldEvent> GetAllEvents()
    {
        var config = GameRoot.Instance != null ? GameRoot.Instance.Config : null;
        var worldEventDatabase = config != null ? config.worldEventDatabase : null;

        if (worldEventDatabase != null)
        {
            return worldEventDatabase.worldEvents;
        }
        return new List<WorldEvent>();
    }
    private static void RemoveEventFromPool(int eventId)
    {
        var config = GameRoot.Instance != null ? GameRoot.Instance.Config : null;
        var worldEventDatabase = config != null ? config.worldEventDatabase : null;

        if (worldEventDatabase != null)
        {
            worldEventDatabase.RemoveEventByID(eventId);
        }
    }
}
