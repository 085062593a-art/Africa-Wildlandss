using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems; // ต้องใช้ตัวนี้เพื่อให้รับค่าจาก LiDAR ได้

// เพิ่ม IPointerEnterHandler และ IPointerExitHandler ต่อท้าย
public class LionInteraction : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("UI Components")]
    public GameObject infoPanel;   // Panel ที่มีข้อความหรือภาพข้อมูล

    [Header("Animation Settings")]
    public float jumpForce = 0.3f; // ระยะกระดิกขึ้น
    public float jumpDuration = 0.2f; // เวลากระดิกขึ้นลง

    private Vector3 originalPosition; // เก็บตำแหน่งเริ่มต้นไว้

    void Start()
    {
        originalPosition = transform.position;

        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    // -------------------------------------------------------------
    // ฟังก์ชันนี้จะทำงานอัตโนมัติเมื่อ "จุดแดง LiDAR" เลื่อนมาทับตัวสิงโต
    // -------------------------------------------------------------
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowInfo();
    }

    // -------------------------------------------------------------
    // ฟังก์ชันนี้จะทำงานอัตโนมัติเมื่อ "จุดแดง LiDAR" เลื่อนออกไปจากตัวสิงโต
    // -------------------------------------------------------------
    public void OnPointerExit(PointerEventData eventData)
    {
        HideInfo();
    }

    // -------------------------------------------------------------
    // ฟังก์ชันนี้จะทำงานเมื่อ "จุดแดง LiDAR" ชี้ค้างไว้จนครบเวลาที่กำหนด (คลิก)
    // -------------------------------------------------------------
    public void OnPointerClick(PointerEventData eventData)
    {
        // เผื่ออนาคตอยากให้กดคลิกที่ตัวสิงโตแล้วเกิดอะไรขึ้น ให้มาเขียนโค้ดตรงนี้ครับ
        Debug.Log("คลิกโดนสิงโตแล้ว!"); 
    }

    void ShowInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(true);

        // ให้กระดิกขึ้นเบา ๆ แล้วกลับลง
        StopAllCoroutines();
        StartCoroutine(HoverJump());
    }

    void HideInfo()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        // คืนตำแหน่งกลับที่เดิม (กันพลาด)
        StopAllCoroutines();
        transform.position = originalPosition;
    }

    IEnumerator HoverJump()
    {
        Vector3 targetPos = originalPosition + Vector3.up * jumpForce;
        float t = 0;

        // ขึ้น
        while (t < jumpDuration)
        {
            transform.position = Vector3.Lerp(originalPosition, targetPos, t / jumpDuration);
            t += Time.deltaTime;
            yield return null;
        }

        // ลงกลับ
        t = 0;
        while (t < jumpDuration)
        {
            transform.position = Vector3.Lerp(targetPos, originalPosition, t / jumpDuration);
            t += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPosition;
    }
}