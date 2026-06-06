using UnityEngine;

public class ZebraMove : MonoBehaviour
{
    public float speed = 5f;
    public float loopTime = 5f;   // วิ่งกี่วินาทีแล้วรี

    private float timer = 0f;
    private Vector3 startPosition;   // เก็บตำแหน่งเริ่มต้นจริง

    void Start()
    {
        // จำตำแหน่งตอนเริ่มเกม
        startPosition = transform.position;
    }

    void Update()
    {
        // วิ่งไปทางแกน Z
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // นับเวลา
        timer += Time.deltaTime;

        // ครบเวลา → กลับตำแหน่งเดิม
        if (timer >= loopTime)
        {
            transform.position = startPosition;
            timer = 0f;
        }
    }
}