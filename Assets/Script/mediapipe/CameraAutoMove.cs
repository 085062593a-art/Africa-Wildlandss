using UnityEngine;
using System.Collections;

public class CameraAutoMove : MonoBehaviour
{
    public float moveDistance = 2f; // ระยะที่เลื่อนลงในแต่ละครั้ง
    public float moveDuration = 3f; // ระยะเวลาในการเลื่อน (วินาที)
    private int moveCount = 0;
    private int maxMoves = 3; // จำนวนครั้งที่เลื่อนลง
    private float delayTime = 50f; // 2 นาที (120 วินาที)

    void Start()
    {
        StartCoroutine(MoveCameraDownRoutine());
    }

    IEnumerator MoveCameraDownRoutine()
    {
        while (moveCount < maxMoves)
        {
            yield return new WaitForSeconds(delayTime); // รอ 2 นาที
            yield return StartCoroutine(MoveCameraDown());
            moveCount++;
        }
    }

    IEnumerator MoveCameraDown()
    {
        Vector3 startPosition = transform.position;
        Vector3 targetPosition = startPosition + new Vector3(0, -moveDistance, 0);
        float elapsedTime = 0;

        while (elapsedTime < moveDuration)
        {
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / moveDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
    }
}
