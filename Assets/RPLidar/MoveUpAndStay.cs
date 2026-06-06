using System.Collections;
using UnityEngine;

public class MoveUpAndStay : MonoBehaviour
{
    public float moveHeight = 2f; // ความสูงที่ต้องการให้เลื่อนขึ้น
    public float moveSpeed = 2f;  // ความเร็วในการเลื่อนขึ้น
    public float stayTime = 20f;  // เวลาที่จะค้างอยู่

    private Vector3 originalPosition;
    private bool isMoving = false;

    void Start()
    {
        originalPosition = transform.position;
        StartCoroutine(MoveUpAndReturn());
    }

    IEnumerator MoveUpAndReturn()
    {
        if (isMoving) yield break;
        isMoving = true;

        Vector3 targetPosition = originalPosition + Vector3.up * moveHeight;

        // เลื่อนขึ้นไป
        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        // ค้างอยู่ที่จุดสูงสุด
        yield return new WaitForSeconds(stayTime);

        // เลื่อนกลับลงมา
        while (Vector3.Distance(transform.position, originalPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, originalPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        isMoving = false;
    }
}
