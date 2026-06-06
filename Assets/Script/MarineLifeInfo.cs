using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MarineLifeData
{
    public string DisplayInfo;
    public int DetectedCount = 0;
    public List<float> DetectedAngles = new List<float>();
    public List<int> DetectionFrequencyPerSecond = new List<int>();
    public int CurrentSecondCount = 0;
}


public static class MarineLifeInfo
{
    public static Dictionary<string, MarineLifeData> InfoMap = new Dictionary<string, MarineLifeData>()
    {
        { "Turtle", new MarineLifeData {
            DisplayInfo = " Turtle\nDepth: 0 - 200 meters\nEpipelagic Zone"
        }},
        { "WhaleShark", new MarineLifeData {
            DisplayInfo = " Whale Shark\nDepth: 0 - 1000 meters\nEpipelagic - Mesopelagic Zone"
        }},
        { "Whale", new MarineLifeData {
            DisplayInfo = " Whale\nDepth: 0 - 2000 meters\nEpipelagic - Bathypelagic Zone"
        }},
        { "Dolphin", new MarineLifeData {
            DisplayInfo = " Dolphin\nDepth: 0 - 300 meters\nEpipelagic Zone"
        }}
    };

    private static float lastUpdateTime = 0f;

    public static string GetInfoByTag(string tag, float? angle = null)
    {
        if (!InfoMap.ContainsKey(tag)) return null;

        var data = InfoMap[tag];
        data.DetectedCount++;
        data.CurrentSecondCount++;

        float currentTime = Time.time;
        if (currentTime - lastUpdateTime >= 1f)
        {
            foreach (var entry in InfoMap)
            {
                entry.Value.DetectionFrequencyPerSecond.Add(entry.Value.CurrentSecondCount);
                entry.Value.CurrentSecondCount = 0;
            }
            lastUpdateTime = currentTime;
        }

        return data.DisplayInfo;
    }

    public static void PrintDetectionSummary()
    {
        UnityEngine.Debug.Log("===== สรุปความถี่ของการตรวจจับ (Detection Frequency) =====");
        foreach (var entry in InfoMap)
        {
            var d = entry.Value;
            float avg = d.DetectionFrequencyPerSecond.Count > 0
                ? (float)d.DetectionFrequencyPerSecond.Sum() / d.DetectionFrequencyPerSecond.Count
                : 0;

            UnityEngine.Debug.Log($"▶ {entry.Key} | ตรวจจับทั้งหมด: {d.DetectedCount} ครั้ง | ความถี่เฉลี่ย: {avg:F2} ครั้ง/วินาที");
        }
        UnityEngine.Debug.Log("====================================================");
    }

    public static void PrintSummaryFromOutside()
    {
        PrintDetectionSummary();
    }
}
