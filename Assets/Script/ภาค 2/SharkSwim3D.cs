using UnityEngine;
using System.Collections;

public class SharkSwim3D : MonoBehaviour
{
    public float swimSpeed = 3.5f;  // 🦈 ฉลามว่ายเร็วกว่าเต่า
    public float rotationSpeed = 1.5f;
    public float swimHeight = 1.0f;  // ฉลามขยับขึ้น-ลงมากกว่า
    public float resetPositionX = 12f;  // ว่ายจากขวาไปซ้าย
    public float endPositionX = -12f;

    [Header("Particle Effect")]
    public ParticleSystem detectionEffect; // 🔥 Particle Effect เมื่อถูกตรวจจับ
    public float respawnTime = 3f; // ⏳ เวลาก่อนเกิดใหม่

    private Vector3 swimDirection;
    private bool isDisappeared = false;

    void Start()
    {
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        swimDirection = Vector3.left;  // 🦈 ฉลามว่ายจากขวาไปซ้าย
        RotateShark();
    }

    void Update()
    {
        if (isDisappeared) return;

        // 🌊 ทำให้ฉลามขยับขึ้น-ลงแบบนุ่มนวล
        float verticalOffset = Mathf.Sin(Time.time * 1.5f) * swimHeight;
        Vector3 moveDirection = swimDirection + new Vector3(0, verticalOffset, 0);

        transform.Translate(moveDirection * swimSpeed * Time.deltaTime, Space.World);
        RotateShark();

        // ✅ รีเซ็ตตำแหน่งเมื่อไปถึงขอบซ้ายสุด
        if (transform.position.x < endPositionX)
        {
            ResetSharkPosition();
        }
    }

    void ResetSharkPosition()
    {
        transform.position = new Vector3(resetPositionX, transform.position.y, transform.position.z);
        swimDirection = Vector3.left;
        RotateShark();
    }

    /// <summary>
    /// ✅ หมุนให้ฉลามว่ายแนวนอนและหันหัวไปทางที่ถูกต้อง
    /// </summary>
    void RotateShark()
    {
        // **ใช้ Quaternion เพื่อให้ฉลามหันไปตามแนวระนาบ (แกน Y)**
        if (swimDirection == Vector3.left)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0); // หันหัวไปทางซ้าย
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0); // หันหัวไปทางขวา
        }
    }

    /// <summary>
    /// ✅ Lidar ตรวจจับ -> ทำให้หายไปและเกิด Particle
    /// </summary>
    public void DetectByLidar()
    {
        if (isDisappeared) return;
        isDisappeared = true;

        Debug.Log($"🦈 LiDAR ตรวจจับ {gameObject.name} แล้ว!");

        // 🔥 แสดง Particle Effect
        if (detectionEffect != null)
        {
            ParticleSystem effect = Instantiate(detectionEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        gameObject.SetActive(false);
        StartCoroutine(RespawnShark());
    }

    private IEnumerator RespawnShark()
    {
        yield return new WaitForSeconds(respawnTime);

        isDisappeared = false;
        gameObject.SetActive(true);
        ResetSharkPosition();
        Debug.Log($"🦈 {gameObject.name} กลับมาใหม่!");
    }
}
