using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

public class HandTrackingParticleManager : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;
    public int port = 5052;

    [Header("Bubble Settings")]
    public ParticleSystem bubblePrefab;  // ✅ ฟองน้ำหลัก ใช้ทั้งมือซ้ายและขวา
    public float bubbleSize = 2f; // ✅ ปรับขนาดฟองน้ำใน Inspector
    public float bubbleSpeed = 1f; // ✅ ปรับความเร็วฟองน้ำใน Inspector

    private ParticleSystem leftBubble;
    private ParticleSystem rightBubble;

    private bool hasNewData = false;
    private bool isLeftHandDetected = false;
    private bool isRightHandDetected = false;

    private Vector3 leftHandPosition = Vector3.zero;
    private Vector3 rightHandPosition = Vector3.zero;

    void Start()
    {
        Debug.Log("✅ Initializing Bubble Prefabs...");

        client = new UdpClient(port);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();

        leftBubble = Instantiate(bubblePrefab);
        rightBubble = Instantiate(bubblePrefab);

        if (leftBubble == null || rightBubble == null)
        {
            Debug.LogError("🚨 Error: BubblePrefab not instantiated!");
            return;
        }

        // ✅ ตั้งค่าให้ฟองน้ำเริ่มต้นปิดไว้ก่อน
        leftBubble.gameObject.SetActive(false);
        rightBubble.gameObject.SetActive(false);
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
                Debug.Log("🚀 UDP Thread Stopped.");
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
        if (hasNewData)
        {
            Debug.Log($"📡 Update Called. Left Hand: {isLeftHandDetected}, Right Hand: {isRightHandDetected}");

            AdjustBubbleProperties(leftBubble);
            AdjustBubbleProperties(rightBubble);

            // ✅ ตรวจสอบว่ามีมือซ้าย และเปิดใช้งานฟองน้ำ
            if (isLeftHandDetected)
            {
                leftBubble.gameObject.SetActive(true); // ✅ แก้ไขให้เปิดใช้งานก่อน Play()
                MoveBubble(leftBubble, leftHandPosition);
            }
            else
            {
                leftBubble.gameObject.SetActive(false);
            }

            // ✅ ตรวจสอบว่ามีมือขวา และเปิดใช้งานฟองน้ำ
            if (isRightHandDetected)
            {
                rightBubble.gameObject.SetActive(true); // ✅ แก้ไขให้เปิดใช้งานก่อน Play()
                MoveBubble(rightBubble, rightHandPosition);
            }
            else
            {
                rightBubble.gameObject.SetActive(false);
            }

            hasNewData = false;
        }
    }

    void AdjustBubbleProperties(ParticleSystem bubble)
    {
        if (bubble == null) return;

        var main = bubble.main;
        main.startSize = bubbleSize; // ✅ ปรับขนาดฟองน้ำ
        main.startSpeed = bubbleSpeed; // ✅ ปรับความเร็วฟองน้ำ
    }

    void MoveBubble(ParticleSystem bubble, Vector3 position)
    {
        if (bubble == null)
        {
            Debug.LogError("🚨 Error: Bubble Particle is NULL!");
            return;
        }

        Debug.Log($"📌 Moving Bubble to: {position}");

        var main = bubble.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        bubble.transform.position = position;
        bubble.Play();
    }

    void ProcessHandData(string jsonData)
    {
        Debug.Log($"📡 Received JSON: {jsonData}");

        try
        {
            JObject handData = JObject.Parse(jsonData);

            if (!handData.ContainsKey("hands") || !handData.ContainsKey("handedness"))
            {
                Debug.LogWarning("🚨 JSON missing 'hands' or 'handedness' keys!");
                isLeftHandDetected = false;
                isRightHandDetected = false;
                return;
            }

            JArray hands = handData["hands"] as JArray;
            JArray handedness = handData["handedness"] as JArray;

            isLeftHandDetected = false;
            isRightHandDetected = false;
            leftHandPosition = Vector3.zero;
            rightHandPosition = Vector3.zero;

            if (hands != null && hands.Count > 0 && handedness != null && handedness.Count > 0)
            {
                for (int i = 0; i < hands.Count; i++)
                {
                    if (handedness[i] == null) continue;

                    string handType = handedness[i].ToString();
                    JArray landmarks = hands[i] as JArray;

                    if (landmarks == null || landmarks.Count == 0) continue;

                    JObject palm = landmarks[0] as JObject;

                    if (palm == null || !palm.ContainsKey("x") || !palm.ContainsKey("y") || !palm.ContainsKey("z"))
                    {
                        Debug.LogWarning("🚨 Missing palm position data!");
                        continue;
                    }

                    float x = (float)palm["x"];
                    float y = (float)palm["y"];
                    float z = (float)palm["z"];

                    x = (x - 0.5f) * 10;
                    y = -(y - 0.5f) * 10;
                    z = -z * 10;

                    Vector3 handPos = new Vector3(x, y, z);

                    if (handType == "Left")
                    {
                        leftHandPosition = handPos;
                        isLeftHandDetected = true;
                        Debug.Log($"🖐 Left Hand Detected at {handPos}");
                    }
                    else if (handType == "Right")
                    {
                        rightHandPosition = handPos;
                        isRightHandDetected = true;
                        Debug.Log($"🤚 Right Hand Detected at {handPos}");
                    }
                }
            }
            else
            {
                Debug.LogWarning("🚨 No hands detected in JSON!");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"🚨 Error processing JSON: {e}");
        }
    }

    void OnApplicationQuit()
    {
        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Abort();
        }
        client.Close();
    }
}
