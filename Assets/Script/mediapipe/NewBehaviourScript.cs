using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SimpleOcean : MonoBehaviour
{
    [Header("Ocean Settings")]
    public int width = 50;
    public int length = 50;
    public float waveHeight = 1f;
    public float waveFrequency = 0.5f;
    public float waveSpeed = 1f;

    [Header("Material Settings")]
    public Material oceanMaterial;
    public Material foamMaterial;

    private Mesh mesh;
    private Vector3[] baseVertices;

    void Start()
    {
        GenerateMesh();
        ApplyMaterials();
    }

    void Update()
    {
        AnimateWaves();
    }

    void GenerateMesh()
    {
        mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        Vector3[] vertices = new Vector3[(width + 1) * (length + 1)];
        int[] triangles = new int[width * length * 6];
        Vector2[] uv = new Vector2[vertices.Length];

        for (int z = 0, i = 0; z <= length; z++)
        {
            for (int x = 0; x <= width; x++, i++)
            {
                vertices[i] = new Vector3(x, 0, z);
                uv[i] = new Vector2((float)x / width, (float)z / length);
            }
        }

        int vert = 0;
        int tris = 0;
        for (int z = 0; z < length; z++)
        {
            for (int x = 0; x < width; x++)
            {
                triangles[tris + 0] = vert + 0;
                triangles[tris + 1] = vert + width + 1;
                triangles[tris + 2] = vert + 1;
                triangles[tris + 3] = vert + 1;
                triangles[tris + 4] = vert + width + 1;
                triangles[tris + 5] = vert + width + 2;

                vert++;
                tris += 6;
            }
            vert++;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();

        baseVertices = mesh.vertices;
    }

    void AnimateWaves()
    {
        Vector3[] vertices = mesh.vertices;
        float time = Time.time * waveSpeed;

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 v = baseVertices[i];
            v.y = Mathf.PerlinNoise(v.x * waveFrequency + time, v.z * waveFrequency + time) * waveHeight;
            vertices[i] = v;
        }

        mesh.vertices = vertices;
        mesh.RecalculateNormals();
    }

    void ApplyMaterials()
    {
        var renderer = GetComponent<MeshRenderer>();
        if (oceanMaterial != null && foamMaterial != null)
        {
            renderer.materials = new Material[] { oceanMaterial, foamMaterial };
        }
        else if (oceanMaterial != null)
        {
            renderer.material = oceanMaterial;
        }
    }
}
