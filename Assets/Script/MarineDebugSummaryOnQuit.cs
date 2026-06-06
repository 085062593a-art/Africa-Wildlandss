using UnityEngine;

public class MarineDebugSummaryOnQuit : MonoBehaviour
{
    private void OnApplicationQuit()
    {
        MarineLifeInfo.PrintDetectionSummary();
    }
}
