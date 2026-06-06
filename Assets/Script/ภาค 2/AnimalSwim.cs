using UnityEngine;
using System.Collections;

public class AnimalSwim : MonoBehaviour
{
    public float swimSpeed = 2f;
    public float rotationSpeed = 2f;
    public float resetPositionX = -10f;
    public float endPositionX = 10f;
    public float respawnTime = 3f;

    protected Vector3 swimDirection;
    protected bool isDisappeared = false;

    void Start()
    {
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        swimDirection = Vector3.right;
        RotateAnimal(swimDirection);
    }

    void Update()
    {
        Move();
    }

    /// <summary>
    /// ✅ ฟังก์ชันเคลื่อนที่ (ให้ลูกคลาส Override)
    /// </summary>
    protected virtual void Move()
    {
        if (isDisappeared) return;

        transform.Translate(swimDirection * swimSpeed * Time.deltaTime, Space.World);
        RotateAnimal(swimDirection);

        if (transform.position.x > endPositionX)
        {
            ResetAnimalPosition();
        }
    }

    protected void ResetAnimalPosition()
    {
        transform.position = new Vector3(resetPositionX, transform.position.y, transform.position.z);
        swimDirection = Vector3.right;
        RotateAnimal(swimDirection);
    }

    protected void RotateAnimal(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 180, 0) * targetRotation, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// ✅ เรียกเมื่อ Lidar ตรวจจับ
    /// </summary>
    public void DetectByLidar()
    {
        if (isDisappeared) return;
        isDisappeared = true;

        Debug.Log($"🔍 LiDAR ตรวจจับ {gameObject.name} แล้ว!");

        gameObject.SetActive(false);
        StartCoroutine(RespawnAnimal());
    }

    private IEnumerator RespawnAnimal()
    {
        yield return new WaitForSeconds(respawnTime);

        isDisappeared = false;
        gameObject.SetActive(true);
        ResetAnimalPosition();
        Debug.Log($"🐟 {gameObject.name} กลับมาใหม่!");
    }
}
