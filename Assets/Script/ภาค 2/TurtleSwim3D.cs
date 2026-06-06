using UnityEngine;
using System.Collections;

public class TurtleSwim3D : MonoBehaviour
{
    public float swimSpeed = 2f;
    public float rotationSpeed = 2f;
    public float swimHeight = 0.5f;
    public float resetPositionX = -10f;
    public float endPositionX = 10f;

    private Vector3 swimDirection;
    private bool isDisappeared = false;

    void Start()
    {
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        swimDirection = Vector3.right;
        RotateTurtle(swimDirection);
    }

    void Update()
    {
        if (isDisappeared) return;

        float verticalOffset = Mathf.PerlinNoise(Time.time, 0f) * swimHeight;
        Vector3 moveDirection = swimDirection + new Vector3(0, verticalOffset, 0);

        transform.Translate(moveDirection * swimSpeed * Time.deltaTime, Space.World);
        RotateTurtle(swimDirection);

        if (transform.position.x > endPositionX)
        {
            ResetTurtlePosition();
        }
    }

    void ResetTurtlePosition()
    {
        transform.position = new Vector3(resetPositionX, transform.position.y, transform.position.z);
        swimDirection = Vector3.right;
        RotateTurtle(swimDirection);
    }

    void RotateTurtle(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, 180, 0) * targetRotation, rotationSpeed * Time.deltaTime);
    }

    public void DetectByLidar()
    {
        if (isDisappeared) return;
        isDisappeared = true;

        Debug.Log($"🐢 LiDAR ตรวจจับ {gameObject.name} แล้ว!");

        gameObject.SetActive(false);
        StartCoroutine(RespawnTurtle());
    }

    private IEnumerator RespawnTurtle()
    {
        yield return new WaitForSeconds(3f);

        isDisappeared = false;
        gameObject.SetActive(true);
        ResetTurtlePosition();
        Debug.Log($"🐢 {gameObject.name} กลับมาใหม่!");
    }
}