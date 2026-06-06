using UnityEngine;

public class DetectableObject : MonoBehaviour
{
    [Header("Particle Effect")]
    public ParticleSystem disappearEffect; // ✅ Particle ที่จะใช้แทน Object
    public float destroyDelay = 2f; // ✅ ตั้งเวลาลบ Particle หลังจากแสดงผล

    /// <summary>
    /// 🔍 เรียกเมื่อ LiDAR ตรวจจับ
    /// </summary>
    public virtual void DetectByLidar()
    {
        Debug.Log($"✅ {gameObject.name} ถูกตรวจจับโดย LiDAR!");

        // 🔥 แสดงเอฟเฟกต์ Particle
        if (disappearEffect != null)
        {
            ParticleSystem effect = Instantiate(disappearEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, destroyDelay); // ลบ Particle หลังจากแสดงผล
        }

        gameObject.SetActive(false); // ❌ ซ่อน Object
    }
}
