using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
public class UIButtonJuice : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler,
    ISelectHandler, IDeselectHandler
{
    public float hoverScale = 1.06f;
    public float pressScale = 0.95f;
    public float labelPressOffset = 12f;
    bool hovered, pressed;
    RectTransform label;
    Vector2 labelHome;
    void Awake()
    {
        label = GetComponentInChildren<TMP_Text>().rectTransform;
        labelHome = label.anchoredPosition;
    }
    void OnDisable()
    {
        hovered = pressed = false;
        transform.localScale = Vector3.one;
        label.anchoredPosition = labelHome;
    }
    void Update()
    {
        float target = pressed ? pressScale : hovered ? hoverScale : 1f;
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * target, Time.unscaledDeltaTime * 18f);
        label.anchoredPosition = labelHome + (pressed ? Vector2.down * labelPressOffset : Vector2.zero);
    }
    public void OnPointerEnter(PointerEventData e) { hovered = true; }
    public void OnPointerExit(PointerEventData e) { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData e) { pressed = true; }
    public void OnPointerUp(PointerEventData e) { pressed = false; }
    public void OnSelect(BaseEventData e) { hovered = true; }
    public void OnDeselect(BaseEventData e) { hovered = false; }
}