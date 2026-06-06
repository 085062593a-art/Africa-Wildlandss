using UnityEngine;
using UnityEngine.SceneManagement;

public class AutoSceneChange : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "NextScene"; // กำหนดซีนจาก Inspector
    [SerializeField] private float timeToChange = 300f; // ตั้งค่าเวลาใน Inspector

    void Start()
    {
        // ตั้งค่าขนาดหน้าต่างเกมเป็น 1920x700 (เฉพาะโหมด Windowed)
        Screen.SetResolution(1920, 700, true); // false = โหมดหน้าต่าง (Windowed)

        // เริ่มจับเวลาเปลี่ยนซีน
        Invoke("ChangeScene", timeToChange);
    }

    void ChangeScene()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}
