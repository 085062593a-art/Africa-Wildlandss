using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

public class HandTrackingManager : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;
    public int port = 5052;
    public ParticleSystem bubblePrefab;

    [Header("Bubble Settings")]
    public int bubbleCount = 5;
    public float bubbleLifetime = 3f;
    public float bubbleMinSize = 0.5f;
    public float bubbleMaxSize = 2.0f;
    public float bubbleSpawnCooldown = 0.5f;

    private Dictionary<int, List<ParticleSystem>> handBubbles = new Dictionary<int, List<ParticleSystem>>();
    private Dictionary<int, Vector3[]> handPositions = new Dictionary<int, Vector3[]>();
    private Dictionary<int, bool> handDetected = new Dictionary<int, bool>();
    private float lastBubbleSpawnTime = 0f;
    private bool hasNewData = false;

    [Header("Hand Tracking Calibration")]
    public float handScaleFactor = 1.2f;
    public Vector3 handOffset = new Vector3(0, -2, 0);

    void Start()
    {
        client = new UdpClient(port);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    private void ReceiveData()
    {
        IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, port);
        while (true)
        {
            try
            {
                byte[] data = client.Receive(ref anyIP);
                string jsonData = Encoding.UTF8.GetString(data);
                ProcessHandData(jsonData);
                hasNewData = true;
            }
            catch (ThreadAbortException)
            {
                break;
            }
            catch (System.Exception e)
            {
                Debug.LogError("🚨 Error receiving UDP data: " + e);
            }
        }
    }

    void Update()
    {
        if (hasNewData && Time.time - lastBubbleSpawnTime >= bubbleSpawnCooldown)
        {
            lastBubbleSpawnTime = Time.time;

            foreach (var handId in handPositions.Keys)
            {
                if (!handBubbles.ContainsKey(handId))
                    handBubbles[handId] = CreateBubbleParticles(); // ✅ ฟังก์ชันสร้างพาร์ติเคิล

                HandleBubbles(handBubbles[handId], handDetected[handId], handPositions[handId]); // ✅ ฟังก์ชันจัดการฟอง
            }

            hasNewData = false;
        }
    }

    /// <summary>
    /// ✅ ฟังก์ชันสร้างพาร์ติเคิลสำหรับแต่ละมือ
    /// </summary>
    List<ParticleSystem> CreateBubbleParticles()
    {
        var bubbles = new List<ParticleSystem>();
        for (int i = 0; i < bubbleCount; i++)
        {
            ParticleSystem bubble = Instantiate(bubblePrefab);
            bubble.gameObject.SetActive(false);
            bubbles.Add(bubble);
        }
        return bubbles;
    }

    /// <summary>
    /// ✅ ฟังก์ชันจัดการพาร์ติเคิลตามตำแหน่งมือ
    /// </summary>
    void HandleBubbles(List<ParticleSystem> bubbles, bool isDetected, Vector3[] positions)
    {
        if (isDetected && positions != null)
        {
            Vector3 spawnPos = positions[0]; // จุดศูนย์กลางของฝ่ามือ
            foreach (var bubble in bubbles)
            {
                Vector3 randomOffset = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), 0);
                SpawnBubble(bubble, spawnPos + randomOffset);
            }
        }
        else
        {
            foreach (var bubble in bubbles)
                bubble.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// ✅ ฟังก์ชันเกิดฟองในตำแหน่งที่กำหนด
    /// </summary>
    void SpawnBubble(ParticleSystem bubble, Vector3 position)
    {
        var main = bubble.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = bubbleLifetime;
        main.startSize = Random.Range(bubbleMinSize, bubbleMaxSize);
        bubble.transform.position = position;
        bubble.gameObject.SetActive(true);
        bubble.Play();
    }

    /// <summary>
    /// ✅ ฟังก์ชันรับค่าจาก Mediapipe และปรับค่าตำแหน่งมือ
    /// </summary>
    void ProcessHandData(string jsonData)
    {
        try
        {
            JObject handData = JObject.Parse(jsonData);
            JArray hands = handData["hands"] as JArray;

            handPositions.Clear();
            handDetected.Clear();

            if (hands != null && hands.Count > 0)
            {
                for (int i = 0; i < hands.Count; i++)
                {
                    JObject handObj = hands[i] as JObject;
                    int handId = handObj.ContainsKey("id") ? handObj["id"].ToObject<int>() : i;
                    JArray landmarks = handObj["landmarks"] as JArray;
                    Vector3[] positions = new Vector3[21];

                    for (int j = 0; j < landmarks.Count; j++)
                    {
                        JObject landmark = landmarks[j] as JObject;
                        float x = (float)landmark["x"] * handScaleFactor;
                        float y = (float)landmark["y"] * handScaleFactor;
                        float z = (float)landmark["z"] * handScaleFactor;

                        positions[j] = new Vector3(x, y, z) + handOffset;
                    }

                    handPositions[handId] = positions;
                    handDetected[handId] = true;
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"🚨 Error processing JSON: {e}");
        }
    }
}
