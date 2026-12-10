using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class HitFX
{
    public static readonly Color PlayerColor = new Color(1f, 0.89f, 0.48f);
    public static readonly Color EnemyColor = new Color(1f, 0.44f, 0.71f);
    static readonly HashSet<Health> flashing = new HashSet<Health>();
    static Color ColorFor(DMG_ALIGN align)
    {
        return align == DMG_ALIGN.PLAYERDMG ? PlayerColor : EnemyColor;
    }
    public static void Swipe(Transform hitbox, float radius, DMG_ALIGN align)
    {
        float size = Mathf.Max(radius, 0.15f) / 0.44f * 1.15f;
        FxSprite fx = Spawn("fx_slash", hitbox.position, ColorFor(align), 0.16f);
        fx.follow = hitbox;
        fx.facing = Mathf.Sign(hitbox.lossyScale.x);
        fx.scaleFrom = size * 0.85f;
        fx.scaleTo = size * 1.1f;
        fx.rotFrom = 35f;
        fx.rotTo = -25f;
    }
    public static void OnDamaged(Health victim, Damager damager)
    {
        if (damager.owner == null)
        {
            return;
        }
        Collider col = victim.GetComponentInChildren<Collider>();
        Vector3 center = col != null ? col.bounds.center : victim.transform.position;
        Vector3 point = Vector3.Lerp(center, damager.transform.position, 0.35f);
        Color c = ColorFor(damager.damageAlign);
        FxSprite burst = Spawn("fx_burst", point, Color.white, 0.14f);
        burst.scaleFrom = 1.1f;
        burst.pop = true;
        burst.rotFrom = burst.rotTo = Random.Range(-20f, 20f);
        FxSprite ring = Spawn("fx_ring", point, c, 0.22f);
        ring.scaleFrom = 0.3f;
        ring.scaleTo = 1.3f;
        if (victim.healthAlign == DMG_ALIGN.ENEMYDMG)
            victim.StartCoroutine(Flash(victim, c));
    }
    static FxSprite Spawn(string spriteName, Vector3 pos, Color color, float life)
    {
        GameObject go = new GameObject(spriteName);
        go.transform.position = pos + Vector3.back * 0.3f;
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Resources.Load<Sprite>("FX/" + spriteName);
        sr.color = color;
        sr.sortingOrder = 100;
        FxSprite fx = go.AddComponent<FxSprite>();
        fx.life = life;
        return fx;
    }
    static IEnumerator Flash(Health victim, Color c)
    {
        if (!flashing.Add(victim)) yield break;
        SpriteRenderer[] sprites = victim.GetComponentsInChildren<SpriteRenderer>();
        Color[] original = new Color[sprites.Length];
        Color tint = Color.Lerp(c, Color.white, 0.35f);
        for (int i = 0; i < sprites.Length; i++)
        {
            original[i] = sprites[i].color;
            sprites[i].color = new Color(tint.r, tint.g, tint.b, original[i].a);
        }
        yield return new WaitForSeconds(0.12f);
        for (int i = 0; i < sprites.Length; i++)
            if (sprites[i] != null) sprites[i].color = original[i];
        flashing.Remove(victim);
    }
}
public class FxSprite : MonoBehaviour
{
    public float life = 0.15f;
    public Transform follow;
    public float facing = 1f;
    public float scaleFrom = 1f, scaleTo = 1f;
    public float rotFrom, rotTo;
    public bool pop;
    float age;
    SpriteRenderer sr;
    Color color;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        color = sr.color;
    }
    void Update()
    {
        age += Time.deltaTime;
        float k = age / life;
        if (k >= 1f) { 
            Destroy(gameObject); return; 
        }
        if (follow != null) transform.position = follow.position + Vector3.back * 0.3f;
        float s;
        if (pop)
        {
            s = scaleFrom * (k < 0.3f ? Mathf.Lerp(0.4f, 1.2f, k / 0.3f) : Mathf.Lerp(1.2f, 0.2f, (k - 0.3f) / 0.7f));
        }
        else
        {
            s = Mathf.Lerp(scaleFrom, scaleTo, 1f - (1f - k) * (1f - k));
        }
        transform.localScale = new Vector3(s * facing, s, 1f);
        transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(rotFrom, rotTo, k) * facing);
        sr.color = new Color(color.r, color.g, color.b, pop ? color.a : color.a * (1f - k));
    }
}