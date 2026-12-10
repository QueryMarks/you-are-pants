using UnityEngine;
public class UIFloat : MonoBehaviour
{
    public float bobAmount = 12f;
    public float bobPeriod = 2.4f;
    public float swayDegrees = 0f;
    public float swayPeriod = 3.1f;
    [Range(0f, 1f)] public float phase = 0f;
    public float riseSpeed = 0f;
    public float wobble = 0f;
    RectTransform rect;
    Vector2 home;
    void Awake()
    {
        rect = (RectTransform)transform;
        home = rect.anchoredPosition;
    }
    void Update()
    {
        float t = Time.unscaledTime + phase * bobPeriod;
        Vector2 p = home;
        p.y += Mathf.Sin(t * 2f * Mathf.PI / bobPeriod) * bobAmount;
        if (riseSpeed > 0f)
        {
            p.y = Mathf.Repeat(home.y + 740f + t * riseSpeed, 1480f) - 740f;
            p.x += Mathf.Sin(t * 1.7f) * wobble;
        }
        rect.anchoredPosition = p;
        rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2f * Mathf.PI / swayPeriod) * swayDegrees);
    }
}