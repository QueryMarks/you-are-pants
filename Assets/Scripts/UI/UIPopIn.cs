using UnityEngine;
public class UIPopIn : MonoBehaviour
{
    public float delay = 0f;
    public float duration = 0.45f;
    CanvasGroup group;
    float t;
    void OnEnable()
    {
        group = GetComponent<CanvasGroup>();
        if (group == null) group = gameObject.AddComponent<CanvasGroup>();
        t = -delay;
        group.alpha = 0f;
    }
    void Update()
    {
        t += Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(t / duration);
        float e = 1f + 2.70158f * Mathf.Pow(k - 1f, 3f) + 1.70158f * Mathf.Pow(k - 1f, 2f); // ease-out-back
        transform.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, e);
        group.alpha = Mathf.Clamp01(k * 2.5f);
    }
}