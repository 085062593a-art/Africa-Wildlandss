using UnityEngine;
using TMPro;

public class TurtleInfo : MonoBehaviour
{
    public string turtleName = "Green Sea Turtle"; // ตั้งค่าชื่อพันธุ์
    public float depth = 50f; // ความลึกที่พบในน้ำทะเล
    public TextMeshProUGUI infoText; // UI Text สำหรับแสดงข้อมูล

    private void Start()
    {
        if (infoText != null)
        {
            infoText.gameObject.SetActive(false); // ซ่อน Text ตอนเริ่มเกม
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hand")) // ตรวจจับมือที่ถูก Lidar ตรวจพบ
        {
            ShowInfo();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Hand"))
        {
            HideInfo();
        }
    }

    public void ShowInfo()
    {
        if (infoText != null)
        {
            infoText.text = $"{turtleName}\nDepth: {depth}m";
            infoText.gameObject.SetActive(true);
        }
    }

    private void HideInfo()
    {
        if (infoText != null)
        {
            infoText.gameObject.SetActive(false);
        }
    }
}
