using UnityEngine;
using System.Collections;

public class AnimalSound : MonoBehaviour
{
    [Header("ตั้งค่าเสียง")]
    public AudioClip soundClip;       // เสียงที่จะเล่น
    public float playDuration = 0f;   // ระยะเวลาเล่นก่อนเริ่มเฟด (วินาที) | ถ้า <= 0 จะปล่อยให้เล่นจนจบคลิป
    public float fadeOutDuration = 0.5f; // ระยะเวลาเฟดเสียงลง (วินาที)

    private AudioSource audioSource;
    private Coroutine fadeRoutine;
    private float originalVolume = 1f;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;  // กันไม่ให้เล่นเองตอนเริ่มเกม
        originalVolume = audioSource.volume; // ปกติจะเป็น 1
    }

    void OnMouseEnter()
    {
        if (soundClip == null) return;

        // ถ้ามี coroutine เดิมกำลังทำงานอยู่ให้หยุดก่อน
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }

        // รีเซ็ตค่าเสียงกลับไปดังปกติทุกครั้งก่อนเล่น
        audioSource.Stop();
        audioSource.clip = soundClip;
        audioSource.volume = originalVolume;
        audioSource.Play();

        // ถ้ากำหนดเวลาไว้ และมีระยะเวลาเฟด > 0 ให้เริ่ม Coroutine เฟด
        if (playDuration > 0f && fadeOutDuration > 0f)
        {
            fadeRoutine = StartCoroutine(PlayThenFadeOut(playDuration, fadeOutDuration));
        }
        // ถ้า playDuration <= 0 จะปล่อยให้เล่นจนจบคลิปตามปกติ (ไม่เฟด)
    }

    IEnumerator PlayThenFadeOut(float playSeconds, float fadeSeconds)
    {
        // รอให้เสียงเล่นไปตามเวลาที่กำหนดก่อน
        yield return new WaitForSeconds(playSeconds);

        float startVolume = audioSource.volume;
        float t = 0f;

        while (t < fadeSeconds && audioSource.isPlaying)
        {
            t += Time.deltaTime;
            float ratio = 1f - Mathf.Clamp01(t / fadeSeconds); // ค่อยๆ ลดจาก 1 → 0
            audioSource.volume = startVolume * ratio;
            yield return null;
        }

        audioSource.Stop();
        // รีเซ็ตให้พร้อมเล่นรอบต่อไป
        audioSource.volume = originalVolume;
        fadeRoutine = null;
    }
}