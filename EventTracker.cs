using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class EventTracker
{
    private static List<string> events = new List<string>();
    private static string filePath = Application.persistentDataPath + "/event_log.txt";

    // =========================
    // TRACK EVENT
    // =========================
    public static void Track(string eventName, object sender = null)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");

        string senderInfo = sender != null
            ? sender.GetType().Name
            : "UnknownObject";

        string log = $"[{time}] {eventName} | {senderInfo}";

        events.Add(log);

        Debug.Log(log);

        File.AppendAllText(filePath, log + Environment.NewLine);
    }

    // =========================
    // GET LAST EVENTS (CRASH HELP)
    // =========================
    public static string GetLastEvents(int count = 10)
    {
        int start = Mathf.Max(0, events.Count - count);

        string result = "=== LAST EVENTS ===\n";

        for (int i = start; i < events.Count; i++)
        {
            result += events[i] + "\n";
        }

        return result;
    }

    // =========================
    // CLEAR (OPTIONAL)
    // =========================
    public static void Clear()
    {
        events.Clear();
    }
}