using UnityEngine;

public class GerstnerWave : MonoBehaviour
{
    [Header("Wave Settings")]
    public float amplitude = 1f;            // ความสูงคลื่น
    public float wavelength = 10f;          // ความยาวคลื่น
    public float speed = 1f;                // ความเร็วคลื่น
    public Vector2 direction = new Vector2(1, 0); // ทิศทางคลื่น
    public int waveCount = 16;              // จำนวนคลื่นย่อย (เพิ่มความสมจริงมากขึ้น)
    public float choppiness = 1.2f;         // ความคมของคลื่น (เพิ่มความเสมือนจริง)
    public float steepness = 0.7f;          // ความชันของคลื่น
    public float frequencyMultiplier = 1f; // ปรับความถี่ของคลื่น
    public float phaseOffset = 0.5f;       // ควบคุมความแตกต่างของเฟสระหว่างคลื่น

    private Mesh mesh;
    private Vector3[] baseVertices;

    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        baseVertices = mesh.vertices;
    }

    void Update()
    {
        Vector3[] vertices = new Vector3[baseVertices.Length];

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = baseVertices[i];
            Vector3 newPosition = vertex;

            // ใช้หลายคลื่นเพื่อสร้างความไหลลื่นและเสมือนจริงแบบ Crest
            for (int w = 0; w < waveCount; w++)
            {
                float angle = (360f / waveCount) * w;
                Vector2 waveDir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)).normalized;

                float k = 2 * Mathf.PI / wavelength * frequencyMultiplier;
                float phase = (speed * k) + (w * phaseOffset);
                float dot = Vector2.Dot(new Vector2(vertex.x, vertex.z), waveDir);

                float waveHeight = amplitude * Mathf.Sin(dot * k + Time.time * phase);

                // เพิ่มความเสมือนจริงด้วย Choppiness และ Steepness
                float q = steepness / (k * amplitude * waveCount);
                newPosition.x += q * waveDir.x * Mathf.Cos(dot * k + Time.time * phase) * choppiness;
                newPosition.z += q * waveDir.y * Mathf.Cos(dot * k + Time.time * phase) * choppiness;
                newPosition.y += waveHeight;
            }

            newPosition.y /= waveCount;
            vertices[i] = newPosition;
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateTangents(); // ปรับปรุงการแสดงผลด้วยการคำนวณ Tangent ใหม่
    }
}

