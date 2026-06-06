using UnityEngine;

public class CrocodilePop2: MonoBehaviour
{
    [Header("--- Time Settings ---")]
    public float waitBeforeSink = 10f; 

    [Header("--- Loop Settings (ขยับวนลูป) ---")]
    public float moveSpeed = 5f;     
    public Vector3 moveAmount = new Vector3(0, 5f, 2f); // ปรับได้ทั้ง X, Y, Z (เช่น Y ขึ้นลง, Z หน้าหลัง)
    public float waitTime = 1f;       

    [Header("--- Sink Settings (ตอนมุดหาย) ---")]
    public float sinkSpeed = 15f;     
    public Vector3 sinkDirection = new Vector3(0, -50f, 10f); // มุดลงพร้อมถอยหลังก็ได้
    public float fadeSpeed = 0.5f;    
    public bool startSinking = false; 

    private Vector3 startPos;
    private float timer = 0f;
    private bool movingToTarget = true;
    private bool isFinished = false;
    private float currentAlpha = 1f;
    private Material[] crocodileMaterials;

    void Start()
    {
        startPos = transform.localPosition;
        
        // ดึง Material ทั้งหมดเตรียมไว้สำหรับ Fade
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        System.Collections.Generic.List<Material> allMats = new System.Collections.Generic.List<Material>();
        foreach (Renderer r in renderers) {
            allMats.AddRange(r.materials);
        }
        crocodileMaterials = allMats.ToArray();

        Invoke("TriggerSink", waitBeforeSink);
    }

    void TriggerSink() { startSinking = true; }

    void Update()
    {
        if (isFinished) return;

        if (!startSinking)
        {
            // --- โหมดลูป XYZ ---
            Vector3 targetLoopPos = startPos + moveAmount;
            Vector3 currentTarget = movingToTarget ? targetLoopPos : startPos;

            transform.localPosition = Vector3.MoveTowards(transform.localPosition, currentTarget, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.localPosition, currentTarget) < 0.01f)
            {
                timer += Time.deltaTime;
                if (timer >= waitTime)
                {
                    movingToTarget = !movingToTarget;
                    timer = 0f;
                }
            }
        }
        else
        {
            // --- โหมดมุดหาย XYZ ---
            Vector3 buriedPos = startPos + sinkDirection;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, buriedPos, sinkSpeed * Time.deltaTime);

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