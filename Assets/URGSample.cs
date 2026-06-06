using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class URGSample : MonoBehaviour {

    class DetectObject
    {
        public List<long> distList;
        public List<int> idList;
        public long startDist;

        public DetectObject()
        {
            distList = new List<long>();
            idList = new List<int>();
        }
    }

    [Header("Network Settings")]
    [SerializeField] string ip_address = "192.168.0.10";
    [SerializeField] int port_number = 10940;
    
    [Header("LiDAR Mouse Emulation")]
    public bool enableMouseEmulation = true; 
    public RectTransform uiCursor;           
    public float clickCooldown = 1.0f;       
    
    [Header("Advanced Smoothing (ความนิ่งของเป้า)")]
    [Range(1, 20)] public int smoothingFrames = 10; 
    public float cursorSmoothSpeed = 15f;    
    
    private Queue<Vector2> positionHistory = new Queue<Vector2>();
    private Vector2 currentScreenPos;        
    private float lastHoverTime = 0;
    private GameObject currentHoverObject;   

    [Header("Sensor Settings")]
    public Vector3 posOffset = Vector3.zero;
    public float scale = 1f;
    public float limit = 600.0f; 
    public int noiseLimit = 12; 

    public Color distanceColor = Color.white;
    public Color strengthColor = Color.white;
    public Color[] groupColors;

    public Rect areaRect; 
    public bool debugDraw = false;

    private List<DetectObject> detectObjects;
    private List<long> distances;
    private List<long> strengths;
    private Vector3[] directions;
    private bool cached = false;
    private UrgDeviceEthernet urg;
    private int drawCount;
    private bool gd_loop = false;

    void Start () {
        distances = new List<long>();
        strengths = new List<long>();

        urg = this.gameObject.AddComponent<UrgDeviceEthernet>();
        urg.StartTCP(ip_address, port_number);

        StartCoroutine(AutoStartSensor());
    }

    IEnumerator AutoStartSensor()
    {
        yield return new WaitForSeconds(0.5f);
        urg.Write(SCIP_library.SCIP_Writer.BM());
        yield return new WaitForSeconds(0.5f);
        urg.Write(SCIP_library.SCIP_Writer.MD(0, 1080, 1, 0, 0));
        gd_loop = false; 
    }
    
    void Update () {
        
        if(gd_loop){
            urg.Write(SCIP_library.SCIP_Writer.GD(0, 1080));
        }

        Rect detectAreaRect = areaRect;
        detectAreaRect.x *= scale;
        detectAreaRect.y *= scale;
        detectAreaRect.width *= scale;
        detectAreaRect.height *= scale;
        detectAreaRect.x = -detectAreaRect.width / 2;

        float d = Mathf.PI * 2 / 1440;
        float offset = d * 540;

        if(urg.distances.Count > 0 ){
            if(!cached){
                directions = new Vector3[urg.distances.Count];
                for(int i = 0; i < directions.Length; i++){
                    float a = d * i + offset;
                    directions[i] = new Vector3(-Mathf.Cos(a), -Mathf.Sin(a), 0);
                }
                cached = true;
            }
        }

        try{ if(urg.strengths.Count > 0){ strengths.Clear(); strengths.AddRange(urg.strengths); } }catch{}
        try{ if(urg.distances.Count > 0){ distances.Clear(); distances.AddRange(urg.distances); } }catch{}

        if(debugDraw){
            for(int i = 0; i < strengths.Count; i++){
                Vector3 dir = directions[i]; long dist = strengths[i];
                Debug.DrawRay(transform.position + posOffset, Mathf.Abs( dist ) * dir * scale, strengthColor);
            }
            for(int i = 0; i < distances.Count; i++){
                Vector3 dir = directions[i]; long dist = distances[i];
                Debug.DrawRay(transform.position + posOffset, dist * dir * scale, distanceColor);
            }
        }

        detectObjects = new List<DetectObject>();
        bool endGroup = true;
        float deltaLimit = 100; 

        for(int i = 1; i < distances.Count-1; i++){
            Vector3 dir = directions[i]; long dist = distances[i];
            float delta = Mathf.Abs((float)(distances[i] - distances[i-1]));
            float delta1 = Mathf.Abs((float)(distances[i+1] - distances[i]));
                
            if(dir.y > 0){
                DetectObject detect;
                if(endGroup){
                    if(dist < limit && (delta < deltaLimit && delta1 < deltaLimit)){
                        detect = new DetectObject();
                        detect.idList.Add(i); detect.distList.Add(dist); detect.startDist = dist;
                        detectObjects.Add(detect); endGroup = false;
                    }
                }else{
                    if(delta1 >= deltaLimit || delta >= deltaLimit){
                        endGroup = true;
                    }else{
                        detect = detectObjects[detectObjects.Count-1];
                        detect.idList.Add(i); detect.distList.Add(dist);
                    }
                }
            }
        }

        DetectObject primaryTarget = null;
        int maxPoints = 0;
        
        drawCount = 0;
        for(int i = 0; i < detectObjects.Count; i++){
            DetectObject detect = detectObjects[i];

            if(detect.idList.Count < noiseLimit) continue; 

            if (detect.idList.Count > maxPoints) {
                maxPoints = detect.idList.Count;
                primaryTarget = detect;
            }
            drawCount++;
        }

        if (primaryTarget != null)
        {
            int offsetCount = primaryTarget.idList.Count / 3;
            int avgId = 0;
            for(int n = 0; n < primaryTarget.idList.Count; n++){ avgId += primaryTarget.idList[n]; }
            avgId /= primaryTarget.idList.Count;

            long avgDist = 0;
            for(int n = offsetCount; n < primaryTarget.distList.Count - offsetCount; n++){ avgDist += primaryTarget.distList[n]; }
            avgDist /= (primaryTarget.distList.Count - offsetCount * 2);

            Vector3 dir = directions[avgId];
            long dist = avgDist;

            Vector2 localPos = new Vector2(dist * dir.x * scale, dist * dir.y * scale);
            
            if (detectAreaRect.Contains(localPos))
            {
                float normX = (localPos.x - detectAreaRect.x) / detectAreaRect.width;
                float normY = (localPos.y - detectAreaRect.y) / detectAreaRect.height;
                Vector2 targetScreenPos = new Vector2(normX * Screen.width, normY * Screen.height);

                positionHistory.Enqueue(targetScreenPos);
                if (positionHistory.Count > smoothingFrames) {
                    positionHistory.Dequeue(); 
                }

                Vector2 avgScreenPos = Vector2.zero;
                foreach (Vector2 p in positionHistory) {
                    avgScreenPos += p;
                }
                avgScreenPos /= positionHistory.Count;

                if (currentScreenPos == Vector2.zero) currentScreenPos = avgScreenPos; 
                currentScreenPos = Vector2.Lerp(currentScreenPos, avgScreenPos, Time.deltaTime * cursorSmoothSpeed);

                if (uiCursor != null) {
                    uiCursor.position = currentScreenPos;
                }

                if (enableMouseEmulation) {
                    SimulateMouseAction(currentScreenPos);
                }
            }
        }
        else
        {
            positionHistory.Clear();
            
            if (currentHoverObject != null && EventSystem.current != null) {
                PointerEventData pd = new PointerEventData(EventSystem.current);
                ExecuteEvents.ExecuteHierarchy(currentHoverObject, pd, ExecuteEvents.pointerExitHandler);
                currentHoverObject = null;
            }
        }

        DrawRect(detectAreaRect, Color.green);
    }
    
    void SimulateMouseAction(Vector2 screenPos)
    {
        if (EventSystem.current == null) return;

        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = screenPos;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerData, results);

        GameObject hitObject = null;
        foreach (RaycastResult result in results)
        {
            if (result.gameObject.name == "LiDAR_Cursor") continue; 
            hitObject = result.gameObject;
            break; 
        }

        if (hitObject != currentHoverObject)
        {
            if (currentHoverObject != null) {
                // อัปเกรดเป็น ExecuteHierarchy ให้ส่งคำสั่งทะลุหากันได้
                ExecuteEvents.ExecuteHierarchy(currentHoverObject, pointerData, ExecuteEvents.pointerExitHandler);
            }
            
            currentHoverObject = hitObject;
            
            if (currentHoverObject != null) {
                // อัปเกรดเป็น ExecuteHierarchy
                ExecuteEvents.ExecuteHierarchy(currentHoverObject, pointerData, ExecuteEvents.pointerEnterHandler);
                lastHoverTime = Time.time; 
            }
        }

        if (currentHoverObject != null)
        {
            if (Time.time - lastHoverTime > clickCooldown)
            {
                // อัปเกรดเป็น ExecuteHierarchy เพื่อให้ทะลุหาปุ่ม Button 
                ExecuteEvents.ExecuteHierarchy(currentHoverObject, pointerData, ExecuteEvents.pointerClickHandler);
                
                // สั่ง Submit ซ้อนไปอีกชั้น เพื่อความชัวร์ 100% ว่าปุ่ม UI จะตอบสนอง
                ExecuteEvents.ExecuteHierarchy(currentHoverObject, pointerData, ExecuteEvents.submitHandler);
                
                Debug.Log("🎯 LiDAR Clicked: " + currentHoverObject.name);
                lastHoverTime = Time.time; 
            }
        }
    }

    void DrawRect(Rect rect, Color color)
    {
        Vector3 origin = transform.position + posOffset;
        Vector3 p0 = origin + new Vector3(rect.x, rect.y, 0);
        Vector3 p1 = origin + new Vector3(rect.x + rect.width, rect.y, 0);
        Vector3 p2 = origin + new Vector3(rect.x + rect.width, rect.y + rect.height, 0);
        Vector3 p3 = origin + new Vector3(rect.x, rect.y + rect.height, 0);
        Debug.DrawLine(p0, p1, color); Debug.DrawLine(p1, p2, color);
        Debug.DrawLine(p2, p3, color); Debug.DrawLine(p3, p0, color);
    }

    void OnGUI() { }
}