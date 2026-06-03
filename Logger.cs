using System;
using System.IO;
using UnityEngine;

public static class Logger
{
    private static string logFilePath = Application.persistentDataPath + "/game_logs.txt";

    // =========================
    // INFO LOG
    // =========================
    public static void Info(string message, object sender = null)
    {
        Print("INFO", message, sender, Color.cyan, Debug.Log);
    }

    // =========================
    // WARNING LOG
    // =========================
    public static void Warning(string message, object sender = null)
    {
        Print("WARNING", message, sender, Color.yellow, Debug.LogWarning);
    }

    // =========================
    // ERROR LOG (string)
    // =========================
    public static void Error(string message, object sender = null)
    {
        Print("ERROR", message, sender, Color.red, Debug.LogError);
    }

    // =========================
    // EXCEPTION LOG (MAIN FEATURE)
    // =========================
    public static void Error(Exception e, object sender = null)
    {
        string fullMessage = $"{e.Message}\n{e.StackTrace}";
        Print("EXCEPTION", fullMessage, sender, Color.red, Debug.LogError);
    }

    // =========================
    // SUCCESS LOG (custom)
    // =========================
    public static void Success(string message, object sender = null)
    {
        Print("SUCCESS", message, sender, Color.green, Debug.Log);
    }

    // =========================
    // CORE LOGGER
    // =========================
    private static void Print(string level, string message, object sender, Color color, Action<object> unityLog)
    {
        string time = DateTime.Now.ToString("HH:mm:ss");

        string senderInfo = sender != null
            ? sender.GetType().Name
            : "UnknownObject";

        string finalMessage = $"[{time}] [{level}] [{senderInfo}] {message}";

        // Unity Console Output
        unityLog(finalMessage);

        // Optional File Logging
        WriteToFile(finalMessage);
    }

    // =========================
    // FILE LOGGING
    // =========================
    private static void WriteToFile(string message)
    {
        try
        {
            File.AppendAllText(logFilePath, message + Environment.NewLine);
        }
        catch
        {
            // avoid crash if file write fails
        }
    }
}