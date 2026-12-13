using System.IO;
using UnityEngine;

public static class StatisticsManager
{
    private static readonly string FilePath = Path.Combine(Application.persistentDataPath, "statistics.json");

    public static StatisticsData LoadStatistics()
    {
        if (!File.Exists(FilePath))
        {
            return new StatisticsData();
        }

        string json = File.ReadAllText(FilePath);

        StatisticsData data = JsonUtility.FromJson<StatisticsData>(json);

        return data;
    }

    public static void SaveSession(SessionData sessionData)
    {
        StatisticsData statistics = LoadStatistics();
        statistics.Sessions.Add(sessionData);
        string json = JsonUtility.ToJson(statistics, true);
        File.WriteAllText(FilePath, json);
        Debug.Log($"Файл статистики: {FilePath}");
    }
}
