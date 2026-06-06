using UnityEngine;

[DisallowMultipleComponent]
public class PoliconTarget : MonoBehaviour
{
    [Header("Where should camera aim on this animal?")]
    public Transform focusPoint;  // ถ้าไม่ใส่ จะใช้ transform.position + up

    [Header("Per-animal focus framing (optional)")]
    public bool  usePerAnimalFraming = true;
    public float focusDistance = 6f;
    public float focusHeight   = 2.2f;
    public float focusFOV      = 45f;

    public Vector3 GetAimPoint()
    {
        return (focusPoint ? focusPoint.position : transform.position + Vector3.up * 1.2f);
    }
}
