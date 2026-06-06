using UnityEngine;

public class PlayAnimalSound : MonoBehaviour
{
    [Header("ตั้งค่าเสียงสัตว์")]
    public AudioClip animalSound;  // เสียงสัตว์ที่ต้องการให้เล่น

    private AudioSource audioSource;

    void Start()
    {
        // ดึง component AudioSource จาก GameObject เดียวกัน
        audioSource = GetComponent<AudioSource>();

        // ป้องกันเสียงจากการเล่นวน (loop)
        audioSource.loop = false;
    }

    // ฟังก์ชันนี้จะถูกเรียกเมื่อกดปุ่ม
    public void PlaySound()
    {
        if (animalSound != null)
        {
            // เล่นเสียงทุกครั้งที่กด (สามารถกดซ้ำได้)
            audioSource.PlayOneShot(animalSound);
        }
        else
        {
            Debug.LogWarning("ยังไม่ได้ใส่เสียงสัตว์ใน Inspector!");
        }
    }
}