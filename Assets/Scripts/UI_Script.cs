using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Script : MonoBehaviour
{
    [SerializeField] Canvas menu = null;

    [SerializeField] TMP_Text health;
    [SerializeField] TMP_Text combo;
    [SerializeField] TMP_Text timer;
    public float elapsedTime = 0f;
    [SerializeField] Image hpFill;
    [SerializeField] Image hpGhostFill;
    [SerializeField] RectTransform hpGroup;
    [SerializeField] RectTransform comboGroup;
    [SerializeField] CanvasGroup comboFade;
    Player player;
    float maxHp = -1f;
    float lastHp = -1f;
    int lastCombo = 0;
    float ghostHold;
    float shake;
    float comboPunch;
    Vector2 hpGroupHome;
    Color hpFillColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindFirstObjectByType<Player>();
        if (hpGroup != null)
        {
            hpGroupHome = hpGroup.anchoredPosition;
        }
        if (hpFill != null)
        {
            hpFillColor = hpFill.color;
        }
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        UpdateTimer(elapsedTime);
        AnimateHud(Time.unscaledDeltaTime);
    }
    void AnimateHud(float dt)
    {
        if (player == null)
        {
            player = FindFirstObjectByType<Player>();
            if (player == null)
            {
                return;
            }
        }

        // ---- health bar ----
        float hp = player.GetHP();
        if (maxHp < 0f || hp > maxHp)
        {
            maxHp = Mathf.Max(hp, 1f);
        }
        if (lastHp >= 0f && hp < lastHp)
        {
            shake = 1f;
            ghostHold = 0.35f;
        }
        lastHp = hp;
        float ratio = Mathf.Clamp01(hp / maxHp);

        if (hpFill != null)
        {
            hpFill.fillAmount = Mathf.MoveTowards(hpFill.fillAmount, ratio, dt * 3f);
            // flash white when hit, pulse red when low
            Color c = hpFillColor;
            if (ratio <= 0.25f)
            {
                c = Color.Lerp(hpFillColor, Color.white, (Mathf.Sin(Time.unscaledTime * 10f) + 1f) * 0.2f);
            }
            hpFill.color = Color.Lerp(c, Color.white, shake);
        }
        if (hpGhostFill != null)
        {
            if (ghostHold > 0f)
            {
                ghostHold -= dt;
            }
            else
            {
                hpGhostFill.fillAmount = Mathf.MoveTowards(hpGhostFill.fillAmount, ratio, dt * 0.8f);
            }
            if (hpGhostFill.fillAmount < ratio)
            {
                hpGhostFill.fillAmount = ratio;
            }
        }
        if (hpGroup != null)
        {
            Vector2 offset = shake > 0f ? Random.insideUnitCircle * 14f * shake : Vector2.zero;
            hpGroup.anchoredPosition = hpGroupHome + offset;
        }
        shake = Mathf.MoveTowards(shake, 0f, dt * 3.5f);

        // ---- combo ----
        int c2 = player.combo;
        if (c2 > lastCombo)
        {
            comboPunch = 1f;
        }
        lastCombo = c2;
        comboPunch = Mathf.MoveTowards(comboPunch, 0f, dt * 4f);
        if (comboGroup != null)
        {
            float s = 1f + EaseOut(comboPunch) * 0.35f;
            comboGroup.localScale = new Vector3(s, s, 1f);
            comboGroup.localRotation = Quaternion.Euler(0f, 0f, comboPunch * -6f);
        }
        if (comboFade != null)
        {
            float target = c2 > 0 ? 1f : 0.45f;
            comboFade.alpha = Mathf.MoveTowards(comboFade.alpha, target, dt * 3f);
        }
    }
    static float EaseOut(float x)
    {
        return 1f - (1f - x) * (1f - x);
    }

    public void UpdateHP(int num)
    {
        health.text = num.ToString();
    }

    public void UpdateCombo(int num)
    {
        combo.text = num.ToString(); ;
    }
    public void UpdateTimer(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 1000f) % 1000f);

        timer.text = string.Format(
            "{0:00}:{1:00}<size=70%>.{2:000}</size>",
            minutes, seconds, milliseconds
        );
    }
    public float GetTime()
    {
        return elapsedTime;
    }
}
