using UnityEngine;

[DisallowMultipleComponent]
public class MapCameraDirectorTimed : MonoBehaviour
{
    [Header("Bindings")]
    public Transform cameraRig;           // พาเรนต์ของกล้อง (ถ้าเว้นจะใช้ transform นี้)
    public Camera cam;                    // Main Camera
    public Transform centerTarget;        // จุดมุมรวม (Idle)

    [Header("Idle View (มุมรวม)")]
    public float idleDistance = 15f;
    public float idleHeight   = 6f;
    public float idleFOV      = 50f;

    [Header("Focus (ตอนซูมดูสัตว์)")]
    public LayerMask animalLayer;         // ใส่เลเยอร์ Animal
    public string requiredTag = "";       // ถ้าอยากกรอง Tag (เช่น "Animal") ไม่ใช้ปล่อยว่าง
    public float defaultFocusDistance = 6f;
    public float defaultFocusHeight   = 2.2f;
    public float defaultFocusFOV      = 45f;

    [Header("Timing (ตั้งค่าระยะเวลา)")]
    public float focusInTime     = 0.6f;  // เวลาซูมเข้า
    public float holdSeconds     = 1.5f;  // เวลาค้างโฟกัสก่อนดึงกลับ
    public float returnTime      = 1.2f;  // เวลาดึงกลับศูนย์
    public float clickDebounce   = 0.12f; // กันกดรัว ๆ

    [Header("Smoothing (ความนุ่มนวล)")]
    public float moveSmooth  = 12f;       // ใช้ตอน Idle เดินเข้าที่
    public float rotateSmooth= 12f;
    public float fovSmooth   = 8f;
    [Range(0f,1f)] public float returnEase = 0.8f; // 0 = linear, 1 = ease in/out

    [Header("Raycast")]
    public float rayDistance = 200f;

    enum State { Idle, FocusingIn, Holding, Returning }
    State state = State.Idle;

    // snapshots สำหรับ transition
    Vector3 startPos, endPos;
    Quaternion startRot, endRot;
    float startFOV, endFOV;
    float t = 0f;                // 0..1 ตัวจับเวลาในแต่ละเฟส
    float holdTimer = 0f;
    float lastClickTime = -999f;

    // จุดเล็งที่ "ล็อกไว้" ตอนเริ่มโฟกัส เพื่อไม่ให้กล้องหมุนตามแอนิเมชันสัตว์
    Vector3 lockedAimPoint;

    void Awake()
    {
        if (!cameraRig) cameraRig = transform;
        if (!cam) cam = Camera.main;
    }

    void Update()
    {
        switch (state)
        {
            case State.Idle:
                // ตำแหน่ง idle เป้าหมาย
                Pose idle = GetIdlePose();
                // ค่อย ๆ เข้าที่ด้วย exp-smoothing
                cameraRig.position = ExpMove(cameraRig.position, idle.pos, moveSmooth);
                cameraRig.rotation = ExpRotate(cameraRig.rotation, idle.rot, rotateSmooth);
                cam.fieldOfView   = ExpFloat(cam.fieldOfView, idleFOV, fovSmooth);

                // รอคลิกสัตว์
                if (Input.GetMouseButtonDown(0) && Time.unscaledTime - lastClickTime > clickDebounce)
                {
                    if (TryPickAnimal(out PoliconTarget target, out Vector3 hitPoint))
                    {
                        BeginFocus(target, hitPoint);
                    }
                }
                break;

            case State.FocusingIn:
                t += Time.deltaTime / Mathf.Max(0.0001f, focusInTime);
                float eIn = EaseInOut(t);
                LerpPose(eIn);
                if (t >= 1f)
                {
                    state = State.Holding;
                    holdTimer = 0f;
                }
                break;

            case State.Holding:
                holdTimer += Time.deltaTime;
                // ค้างนิ่ง ๆ ที่ปลายทาง (ล็อกทิศไว้แล้ว)
                if (holdTimer >= holdSeconds)
                {
                    BeginReturn();
                }
                break;

            case State.Returning:
                t += Time.deltaTime / Mathf.Max(0.0001f, returnTime);
                float eOut = Mathf.Lerp(t, EaseInOut(t), returnEase); // ยิ่ง returnEase สูง ยิ่งเนียน
                LerpPose(eOut);
                if (t >= 1f)
                {
                    state = State.Idle;
                }
                break;
        }
    }

    // ---------- Core ----------

    struct Pose { public Vector3 pos; public Quaternion rot; public float fov; }

    Pose GetIdlePose()
    {
        Vector3 forward = (centerTarget && centerTarget.forward.sqrMagnitude > 0.01f) ?
                          centerTarget.forward : Vector3.forward;
        Vector3 pos = centerTarget.position - forward.normalized * idleDistance + Vector3.up * idleHeight;
        Quaternion rot = Quaternion.LookRotation((centerTarget.position - pos).normalized, Vector3.up);
        return new Pose { pos = pos, rot = rot, fov = idleFOV };
    }

    Pose GetFocusPose(PoliconTarget p, Vector3 aimPointLocked)
    {
        // ใช้ per-animal ถ้าเปิดไว้ ไม่งั้นใช้ค่า default
        float dist = p && p.usePerAnimalFraming ? p.focusDistance : defaultFocusDistance;
        float h    = p && p.usePerAnimalFraming ? p.focusHeight   : defaultFocusHeight;
        float fov  = p && p.usePerAnimalFraming ? p.focusFOV      : defaultFocusFOV;

        // เอาทิศ “จากศูนย์มายังสัตว์” เพื่อกันกล้องไปด้านหลังแบบสุ่ม
        Vector3 viewDir = (aimPointLocked - (centerTarget ? centerTarget.position : cameraRig.position)).normalized;
        if (viewDir.sqrMagnitude < 0.001f) viewDir = cameraRig.forward;

        Vector3 pos = aimPointLocked - viewDir * dist + Vector3.up * h;
        Quaternion rot = Quaternion.LookRotation((aimPointLocked - pos).normalized, Vector3.up);
        return new Pose { pos = pos, rot = rot, fov = fov };
    }

    void BeginFocus(PoliconTarget target, Vector3 hitPoint)
    {
        lastClickTime = Time.unscaledTime;

        // ล็อกจุดเล็งไว้ (ไม่ตามแอนิเมชัน)
        lockedAimPoint = target ? target.GetAimPoint() : hitPoint;

        Pose from = new Pose { pos = cameraRig.position, rot = cameraRig.rotation, fov = cam.fieldOfView };
        Pose to   = GetFocusPose(target, lockedAimPoint);

        startPos = from.pos;  startRot = from.rot;  startFOV = from.fov;
        endPos   = to.pos;    endRot   = to.rot;    endFOV   = to.fov;

        t = 0f;
        state = State.FocusingIn;
    }

    void BeginReturn()
    {
        Pose from = new Pose { pos = cameraRig.position, rot = cameraRig.rotation, fov = cam.fieldOfView };
        Pose to   = GetIdlePose();

        startPos = from.pos;  startRot = from.rot;  startFOV = from.fov;
        endPos   = to.pos;    endRot   = to.rot;    endFOV   = to.fov;

        t = 0f;
        state = State.Returning;
    }

    void LerpPose(float k)
    {
        cameraRig.position = Vector3.LerpUnclamped(startPos, endPos, k);
        cameraRig.rotation = Quaternion.SlerpUnclamped(startRot, endRot, k);
        cam.fieldOfView    = Mathf.LerpUnclamped(startFOV, endFOV, k);
    }

    bool TryPickAnimal(out PoliconTarget tgt, out Vector3 hitPoint)
    {
        tgt = null; hitPoint = Vector3.zero;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, animalLayer, QueryTriggerInteraction.Ignore))
        {
            if (string.IsNullOrEmpty(requiredTag) || hit.collider.CompareTag(requiredTag))
            {
                tgt = hit.collider.GetComponentInParent<PoliconTarget>() ??
                      hit.collider.GetComponent<PoliconTarget>();
                hitPoint = hit.point;
                return true;
            }
        }
        return false;
    }

    // ---------- Helpers ----------

    float EaseInOut(float x) => x <= 0f ? 0f : (x >= 1f ? 1f : (x*x*(3f - 2f*x))); // smoothstep

    Vector3 ExpMove(Vector3 curr, Vector3 target, float smooth)
    {
        float k = 1f - Mathf.Exp(-smooth * Time.deltaTime);
        return Vector3.LerpUnclamped(curr, target, k);
    }

    Quaternion ExpRotate(Quaternion curr, Quaternion target, float smooth)
    {
        float k = 1f - Mathf.Exp(-smooth * Time.deltaTime);
        return Quaternion.SlerpUnclamped(curr, target, k);
    }

    float ExpFloat(float curr, float target, float smooth)
    {
        float k = 1f - Mathf.Exp(-smooth * Time.deltaTime);
        return Mathf.LerpUnclamped(curr, target, k);
    }
}
