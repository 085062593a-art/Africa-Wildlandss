using UnityEngine;

public class CrocodilePop : MonoBehaviour
{
    [Header("--- Time Settings ---")]
    public float waitBeforeSink = 10f; // ตั้งเป็น 10 วินาทีตามที่ต้องการ

    [Header("--- Loop Settings (ขยับขึ้นลงปกติ) ---")]
    public float moveSpeed = 10f;     
    public float moveDistance = 5f;   
    public float waitTime = 1f;       

    [Header("--- Sink Settings (ตอนมุดหาย) ---")]
    public float sinkSpeed = 20f;     
    public float sinkDistance = 100f; 
    public float fadeSpeed = 0.5f;    
    public bool startSinking = false; // ตัวนี้จะถูกติ๊กถูกเองเมื่อครบ 10 วิ

    private Vector3 startPos;
    private float timer = 0f;
    private bool movingUp = true;
    private bool isFinished = false;
    private float currentAlpha = 1f;
    private Material[] crocodileMaterials;

    void Start()
    {
        startPos = transform.localPosition;
        
        // ดึง Material เตรียมไว้สำหรับ Fade
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        System.Collections.Generic.List<Material> allMats = new System.Collections.Generic.List<Material>();
        foreach (Renderer r in renderers) {
            allMats.AddRange(r.materials);
        }
        crocodileMaterials = allMats.ToArray();

        // ⭐ สั่งให้เริ่มมุดหายหลังจากผ่านไป 10 วินาที (หรือตามค่า waitBeforeSink)
        Invoke("TriggerSink", waitBeforeSink);
    }

    void TriggerSink()
    {
        startSinking = true;
    }

    void Update()
    {
        if (isFinished) return;

        // โหมด 1: ขยับวนลูปขึ้นลง (ถ้ายังไม่ครบ 10 วิ)
        if (!startSinking)
        {
            Vector3 targetLoopPos = startPos + new Vector3(0, moveDistance, 0);
            Vector3 currentTarget = movingUp ? targetLoopPos : startPos;

            transform.localPosition = Vector3.MoveTowards(transform.localPosition, currentTarget, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.localPosition, currentTarget) < 0.01f)
            {
                timer += Time.deltaTime;
                if (timer >= waitTime)
                {
                    movingUp = !movingUp;
                    timer = 0f;
                }
            }
        }
        // โหมด 2: มุดหายสาบสูญ (เมื่อครบ 10 วิแล้ว)
        else
        {
            Vector3 buriedPos = startPos + new Vector3(0, -sinkDistance, 0);
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, buriedPos, sinkSpeed * Time.deltaTime);

            // เริ่ม Fade Out
            currentAlpha -= fadeSpeed * Time.deltaTime;
            UpdateAlpha(Mathf.Clamp01(currentAlpha));

            if (currentAlpha <= 0.01f)
            {
                isFinished = true;
                Destroy(gameObject); 
            }
        }
    }

    void UpdateAlpha(float alpha)
    {
        foreach (Material m in crocodileMaterials)
        {
            if (m.HasProperty("_Color")) {
                Color c = m.color; c.a = alpha; m.color = c;
            } else if (m.HasProperty("_BaseColor")) {
                Color c = m.GetColor("_BaseColor"); c.a = alpha; m.SetColor("_BaseColor", c);
            }
        }
    }
}