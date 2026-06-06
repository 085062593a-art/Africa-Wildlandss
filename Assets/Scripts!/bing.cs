using UnityEngine;

public class HideColliderMesh : MonoBehaviour
{
    void Start()
    {
        MeshRenderer mesh = GetComponent<MeshRenderer>();
        if (mesh != null)
        {
            mesh.enabled = false;  // ปิดการมองเห็นเฉพาะ Mesh
        }
    }
}