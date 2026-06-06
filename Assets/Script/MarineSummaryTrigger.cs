using UnityEngine;

public class MarineSummaryTrigger : MonoBehaviour
{
    void Update()
    {
        // หากกดปุ่ม P จะเรียกสรุปผลจาก MarineLifeInfo
        if (Input.GetKeyDown(KeyCode.P))
        {
            MarineLifeInfo.PrintSummaryFromOutside();
        }
    }
}
