using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

public class HandJointTracker : MonoBehaviour
{
    UdpClient client;
    Thread receiveThread;
    public int port = 5052;
    public GameObject jointPrefab; // ✅ Prefab ที่ใช้เป็น Joint
    private List<GameObject> leftHandJoints = new List<GameObject>();
    private List<GameObject> rightHandJoints = new List<GameObject>();
    private bool hasNewData = false;
    private Vector3[][] handPositions = new Vector3[2][]; // 0 = Left, 1 = Right

    void Start()
    {
        client = new UdpClient(port);
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();

        // ✅ สร้าง Joint ไว้ล่วงหน้า (21 จุดต่อมือ)
        for (int i = 0; i < 21; i++)
        {
            leftHandJoints.Add(Instantiate(jointPrefab));
            rightHandJoints.Add(Instantiate(jointPrefab));
        }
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
            for (int i = 0; i < 21; i++)
            {
                if (handPositions[0] != null && i < handPositions[0].Length)
                    leftHandJoints[i].transform.position = handPositions[0][i];

                if (handPositions[1] != null && i < handPositions[1].Length)
                    rightHandJoints[i].transform.position = handPositions[1][i];
            }
            hasNewData = false;
        }
    }

    void ProcessHandData(string jsonData)
    {
        try
        {
            JObject handData = JObject.Parse(jsonData);
            JArray hands = handData["hands"] as JArray;

            handPositions[0] = null;
            handPositions[1] = null;

            if (hands != null && hands.Count > 0)
            {
                for (int i = 0; i < hands.Count; i++)
                {
                    JArray landmarks = hands[i] as JArray;
                    Vector3[] positions = new Vector3[21];

                    for (int j = 0; j < landmarks.Count; j++)
                    {
                        JObject landmark = landmarks[j] as JObject;

                        float x = (float)landmark["x"];
                        float y = (float)landmark["y"];
                        float z = (float)landmark["z"];

                        // ✅ ปรับตำแหน่งให้ตรงกับ Unity
                        x = (x - 0.5f) * 10;  // Mirror X
                        y = -(y - 0.5f) * 10; // Mirror Y ให้ตรงกับ Unity
                        z = -z * 10;          // Flip Z ให้มืออยู่ด้านหน้า

                        positions[j] = new Vector3(x, y, z);
                    }

                    // ✅ กำหนดมือซ้าย-ขวาตามลำดับที่ได้จาก Python
                    if (i == 0)
                        handPositions[0] = positions;
                    else if (i == 1)
                        handPositions[1] = positions;
                }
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
