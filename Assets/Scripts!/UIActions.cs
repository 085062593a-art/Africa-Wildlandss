using UnityEngine;
using UnityEngine.SceneManagement;

public class UIActions : MonoBehaviour   // <- ต้องสืบทอด MonoBehaviour
{
    [Header("Back target")]
    [SerializeField] string backSceneName = "MENU"; // ตั้งชื่อซีนปลายทางใน Inspector

    public void GoBack()            // ผูกกับปุ่มย้อนกลับ
    {
        if (!string.IsNullOrEmpty(backSceneName))
            SceneManager.LoadScene(backSceneName);
        else
            Debug.LogWarning("backSceneName is empty.");
    }

    // เผื่อใช้
    public void LoadNext() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    public void Reload()   => SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
