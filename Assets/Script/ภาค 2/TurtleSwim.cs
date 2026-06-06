using UnityEngine;

public class TurtleSwim : AnimalSwim
{
    public float swimHeight = 0.5f;

    protected override void Move()
    {
        float verticalOffset = Mathf.PerlinNoise(Time.time, 0f) * swimHeight;
        Vector3 moveDirection = swimDirection + new Vector3(0, verticalOffset, 0);

        transform.Translate(moveDirection * swimSpeed * Time.deltaTime, Space.World);
        RotateAnimal(swimDirection);

        if (transform.position.x > endPositionX)
        {
            ResetAnimalPosition();
        }
    }
}
