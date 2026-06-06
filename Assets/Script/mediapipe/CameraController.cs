using UnityEngine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    public float moveDistance = 2.0f; // ระยะที่กล้องจะเลื่อนลง (ปรับตามต้องการ)
    public float moveDuration = 1.0f; // ระยะเวลาที่ใช้ในการเลื่อนลง
    public int moveTimes = 3; // จำนวนครั้งที่ต้องการให้กล้องเลื่อนลง
    public float delayBetweenMoves = 120.0f; // 2 นาที (120 วินาที)

    void Start()
    {
        StartCoroutine(MoveCameraDown());
    }

    IEnumerator MoveCameraDown()
    {
        for (int i = 0; i < moveTimes; i++)
        {
            Vector3 startPosition = transform.position;
            Vector3 targetPosition = startPosition + Vector3.down * moveDistance;

            float elapsedTime = 0f;

            while (elapsedTime < moveDuration)
            {
                transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / moveDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            transform.position = targetPosition;
            Debug.Log($"✅ กล้องเลื่อนลงครั้งที่ {i + 1}");

            if (i < moveTimes - 1)
            {
                Debug.Log($"⏳ รอ {delayBetweenMoves / 60} นาที ก่อนเลื่อนครั้งถัดไป...");
                yield return new WaitForSeconds(delayBetweenMoves); // รอ 2 นาที
            }
        }

        Debug.Log("🚀 กล้องเลื่อนลงครบ 3 ครั้งแล้ว!");
    }
}
