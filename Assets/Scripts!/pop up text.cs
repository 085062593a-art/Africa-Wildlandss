using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class LionInfoFadeUI : MonoBehaviour
{
    [Header("ลาก GameObject ป้ายมาได้เลย (ไม่ต้องมี CanvasGroup มาก่อน)")]
    public GameObject infoPanel;        // ลากป้าย (Image/Panel/Button) มาใส่ช่องนี้

    [Min(0f)] public float fadeDuration = 0.5f;

    CanvasGroup cg;
    Coroutine fadeRoutine;
    bool isShown;

    void Awake()
    {
        if (infoPanel == null)
        {
            Debug.LogWarning($"{name}: ยังไม่ได้ลาก infoPanel");
            return;
        }

        // หา CanvasGroup ถ้าไม่มีจะสร้างให้
        cg = infoPanel.GetComponent<CanvasGroup>();
        if (cg == null) cg = infoPanel.AddComponent<CanvasGroup>();

        SetInstantVisible(false);
    }

    void OnMouseEnter() { ShowInfo(); }
    void OnMouseExit()  { HideInfo();  }

    public void ShowInfo()
    {
        if (cg == null || isShown) return;
        isShown = true;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        infoPanel.SetActive(true);
        cg.blocksRaycasts = true;
        cg.interactable   = true;
        fadeRoutine = StartCoroutine(Fade(cg.alpha, 1f, false));
    }

    public void HideInfo()
    {
        if (cg == null || !isShown) return;
        isShown = false;
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        cg.blocksRaycasts = false;
        cg.interactable   = false;
        fadeRoutine = StartCoroutine(Fade(cg.alpha, 0f, true));
    }

    void SetInstantVisible(bool visible)
    {
        infoPanel.SetActive(visible);
        if (cg == null) return;
        cg.alpha         = visible ? 1f : 0f;
        cg.blocksRaycasts= visible;
        cg.interactable  = visible;
    }

    IEnumerator Fade(float startA, float endA, bool disableAtEnd)
    {
        float t = 0f, d = Mathf.Max(0.0001f, fadeDuration);
        while (t < d)
        {
            cg.alpha = Mathf.Lerp(startA, endA, t / d);
            t += Time.deltaTime;
            yield return null;
        }
        cg.alpha = endA;
        if (disableAtEnd && Mathf.Approximately(endA, 0f))
            infoPanel.SetActive(false);
        fadeRoutine = null;
    }
}
