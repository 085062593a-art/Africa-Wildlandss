using UnityEngine;
using System.Collections; // ต้องมีอันนี้เพื่อให้ใช้ Coroutine (หน่วงเวลา) ได้

public class QuizManager : MonoBehaviour
{
    public int correctNumber = 5;

    [Header("UI Objects")]
    public GameObject correctUI;   // ลาก UI รูปเครื่องหมายถูกมาใส่
    public GameObject wrongUI;     // ลาก UI รูปเครื่องหมายผิดมาใส่
    public GameObject buttonGroup; // ลาก Group ของปุ่ม (NumberButtonsGroup) มาใส่

    public void SelectAnswer(int number)
    {
        if (number == correctNumber)
        {
            // ถ้าถูก: เปิด UI ถูก, ปิดปุ่มทั้งหมด, แล้วเริ่มนับเวลาถอยหลังปิด UI
            correctUI.SetActive(true);
            wrongUI.SetActive(false);
            if (buttonGroup != null) buttonGroup.SetActive(false);
            
            StartCoroutine(HideUIAfterDelay(correctUI, 2f)); // โชว์ 2 วินาทีแล้วหายไป
        }
        else
        {
            // ถ้าผิด: เปิด UI ผิด, แล้วเริ่มนับเวลาถอยหลังปิด UI
            wrongUI.SetActive(true);
            StartCoroutine(HideUIAfterDelay(wrongUI, 1.5f)); // โชว์ 1.5 วินาทีแล้วหายไป
        }
    }

    // ฟังก์ชันพิเศษสำหรับนับเวลาถอยหลัง
    IEnumerator HideUIAfterDelay(GameObject uiObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        uiObject.SetActive(false);
    }
}