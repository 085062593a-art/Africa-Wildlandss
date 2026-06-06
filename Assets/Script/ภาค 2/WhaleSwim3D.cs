using UnityEngine;
using System.Collections;

public class WhaleSwim3D : MonoBehaviour
{
    public float swimSpeed = 1.8f;
    public float rotationSpeed = 1f;
    public float swimHeight = 2.0f;
    public float resetPositionX = 15f;
    public float endPositionX = -15f;

    [Header("Direction Settings")]
    private bool isFacingLeft = true;

    [Header("Particle Effect")]
    public ParticleSystem detectionEffect;
    public float respawnTime = 5f;

    private Vector3 swimDirection;
    private bool isDisappeared = false;

    void Start()
    {
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        isFacingLeft = true;
        swimDirection = Vector3.left;
        transform.rotation = Quaternion.Euler(0, -90, 0);
        RotateWhale();
    }

    void Update()
    {
        if (isDisappeared) return;

        float verticalOffset = Mathf.Sin(Time.time * 0.8f) * swimHeight;
        Vector3 moveDirection = swimDirection + new Vector3(0, verticalOffset, 0);

        transform.Translate(moveDirection * swimSpeed * Time.deltaTime, Space.World);
        RotateWhale();

        if ((isFacingLeft && transform.position.x < endPositionX) || (!isFacingLeft && transform.position.x > resetPositionX))
        {
            ResetWhalePosition();
        }
    }

    void ResetWhalePosition()
    {
        transform.position = new Vector3(isFacingLeft ? resetPositionX : endPositionX, transform.position.y, transform.position.z);
        swimDirection = isFacingLeft ? Vector3.left : Vector3.right;
        RotateWhale();
    }

    void RotateWhale()
    {
        float yRotation = isFacingLeft ? -90f : 90f;
        float zTilt = isFacingLeft ? 10f : -10f;

        Quaternion targetRotation = Quaternion.Euler(0, yRotation, zTilt);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// ✅ ฟังก์ชันเมื่อ LiDAR ตรวจจับวาฬ
    /// </summary>
    public void DetectByLidar()
    {
        if (isDisappeared) return;
        isDisappeared = true;

        Debug.Log($"🐋 LiDAR ตรวจจับ {gameObject.name} แล้ว!");

        // ✅ ตรวจสอบว่ามี Particle Effect หรือไม่
        if (detectionEffect != null)
        {
            ParticleSystem effect = Instantiate(detectionEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }
        else
        {
            Debug.LogWarning("⚠ ไม่มี Particle Effect สำหรับ WhaleSwim3D!");
        }

        gameObject.SetActive(false);
        StartCoroutine(RespawnWhale());
    }

    private IEnumerator RespawnWhale()
    {
        yield return new WaitForSeconds(respawnTime);

        isDisappeared = false;
        gameObject.SetActive(true);
        ResetWhalePosition();
        Debug.Log($"🐋 {gameObject.name} กลับมาใหม่!");
    }
}
