using UnityEngine;

public class EmissionGlow : MonoBehaviour
{
    private Material material;
    public Color glowColor = Color.cyan; // สีของ Glow
    public float glowIntensity = 2.0f;   // ความเข้มของ Glow

    private bool isGlowing = false; // เช็คสถานะการเปิด/ปิด Glow

    void Start()
    {
        // ดึง Material ที่ Attach กับ Renderer ของ Object
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            material = renderer.material;
            material.EnableKeyword("_EMISSION"); // เปิดใช้งาน Emission
        }
    }

    void Update()
    {
        // ตรวจจับคลิกซ้าย (Mouse Click)
        if (Input.GetMouseButtonDown(0))
        {
            // ยิง Raycast ตรวจจับ Object ที่ถูกคลิก
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.transform == transform) // ถ้าคลิกที่ Object นี้
                {
                    ToggleGlow(); // เรียกใช้ฟังก์ชันเปิด/ปิด Glow
                }
            }
        }
    }

    private void ToggleGlow()
    {
        isGlowing = !isGlowing; // สลับสถานะเปิด/ปิด Glow

        if (isGlowing)
        {
            material.SetColor("_EmissionColor", glowColor * glowIntensity);
        }
        else
        {
            material.SetColor("_EmissionColor", Color.black);
        }
    }
}
