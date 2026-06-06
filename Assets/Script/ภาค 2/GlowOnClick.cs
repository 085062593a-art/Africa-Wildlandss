using UnityEngine;

public class GlowOnClick : MonoBehaviour
{
    private Material originalMaterial;
    private Material glowMaterial;
    private bool isGlowing = false;

    [Header("Glow Settings")]
    public Color glowColor = Color.cyan; // สีของ Glow
    public float glowIntensity = 2.0f;   // ความเข้มของ Glow

    void Start()
    {
        // ดึง Material ของ Object มาเก็บไว้
        originalMaterial = GetComponent<Renderer>().material;
        glowMaterial = new Material(originalMaterial);
        glowMaterial.EnableKeyword("_EMISSION");
    }

    void OnMouseDown()
    {
        isGlowing = !isGlowing; // Toggle สลับสถานะ Glow

        if (isGlowing)
        {
            glowMaterial.SetColor("_EmissionColor", glowColor * glowIntensity);
            GetComponent<Renderer>().material = glowMaterial;
        }
        else
        {
            glowMaterial.SetColor("_EmissionColor", Color.black);
            GetComponent<Renderer>().material = originalMaterial;
        }
    }
}
