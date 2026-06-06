using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;

    void Awake()
    {
        // ระบบ Singleton: ป้องกันไม่ให้เกิดตัวคุมเสียงซ้ำกันตอนกลับมาหน้าเมนู
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // สั่งให้อยู่ข้ามฉากได้
        }
        else
        {
            Destroy(gameObject); // ถ้ามีอยู่แล้วให้ทำลายตัวที่สร้างซ้ำทิ้งซะ
        }
    }
}