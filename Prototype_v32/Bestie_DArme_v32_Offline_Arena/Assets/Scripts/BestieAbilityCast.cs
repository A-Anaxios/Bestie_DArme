using System.Collections.Generic;
using UnityEngine;

public struct BestieAim
{
    public Vector3 Origin, Direction, Point;
    public float Distance;
    public bool HasDirection, InRange;
}

public enum BestieCastResult { None, Execute, Cancel, ContinueCasting }

// AbilityCastController (logica pura, testabile): rosso durante la preparazione, verde quando e' pronta.
public class BestieCastState
{
    public BestieAbility Ability { get; private set; }
    public bool Active { get; private set; }
    public float Elapsed { get; private set; }
    public bool ReleasedEarly { get; private set; }
    private bool autoPending;

    public float CastTime { get { return Ability != null ? Ability.CastTime : 0f; } }
    public bool Ready { get { return Active && Elapsed >= CastTime; } }
    public float Progress01 { get { return CastTime <= 0f ? 1f : Mathf.Clamp01(Elapsed / CastTime); } }
    public float Remaining { get { return Mathf.Max(0f, CastTime - Elapsed); } }

    public void Begin(BestieAbility ab)
    {
        Ability = ab;
        Active = true;
        Elapsed = 0f;
        ReleasedEarly = false;
        autoPending = ab.CastTime <= 0f && ab.ReleaseMode == BestieReleaseMode.OnReady;
    }

    public void Reset() { Active = false; Elapsed = 0f; ReleasedEarly = false; autoPending = false; }

    // Restituisce true quando l'abilita' va eseguita adesso senza rilascio: modalita' "OnReady", oppure
    // rilascio anticipato di un'abilita' non annullabile che ha appena finito di prepararsi.
    public bool Tick(float dt)
    {
        if (!Active) return false;
        if (autoPending) { autoPending = false; return true; }
        bool wasReady = Ready;
        Elapsed += dt;
        if (!wasReady && Ready) return Ability.ReleaseMode == BestieReleaseMode.OnReady || ReleasedEarly;
        return false;
    }

    // backOnButton = il dito e' tornato sul pulsante dopo aver trascinato (gesto di annullamento).
    public BestieCastResult Release(bool backOnButton)
    {
        if (!Active) return BestieCastResult.None;
        if (backOnButton && Ability.CanCancel) return BestieCastResult.Cancel;
        if (Ready) return BestieCastResult.Execute;
        if (Ability.CanCancel) return BestieCastResult.Cancel;
        ReleasedEarly = true;
        return BestieCastResult.ContinueCasting;
    }

    // true se la preparazione viene davvero interrotta (solo abilita' interrompibili e non ancora pronte).
    public bool Interrupt()
    {
        if (!Active || Ready || Ability == null || !Ability.Interruptible) return false;
        Reset();
        return true;
    }
}

// AbilityTargetingController (logica pura, testabile): da trascinamento del dito o puntatore del mouse a direzione e punto
// di destinazione, sempre entro portata minima e massima.
public static class BestieAbilityTargeting
{
    private static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward;
    }

    // drag: trascinamento in frazioni del raggio di mira (y verso l'alto dello schermo = verso +z nel mondo).
    public static BestieAim FromDrag(BestieAbility ab, Vector3 origin, Vector3 forward, Vector2 drag, bool dragged,
        bool hasEnemy, Vector3 enemyPos, bool assist)
    {
        BestieAim a = new BestieAim();
        a.Origin = origin;
        a.InRange = true;
        Vector3 dir = Flat(forward);
        if (dragged && drag.sqrMagnitude > 0.0001f) dir = new Vector3(drag.x, 0f, drag.y).normalized;
        else if (assist && hasEnemy)
        {
            Vector3 d = enemyPos - origin; d.y = 0f;
            if (d.sqrMagnitude > 0.01f) dir = d.normalized;
        }
        a.Direction = dir;
        a.HasDirection = ab.Targeting != BestieTargeting.Self;
        switch (ab.Targeting)
        {
            case BestieTargeting.Self:
                a.Point = origin; a.Distance = 0f; break;
            case BestieTargeting.Ground:
            {
                float dist;
                if (dragged) dist = Mathf.Lerp(ab.MinRange, ab.Range, Mathf.Clamp01(drag.magnitude));
                else if (assist && hasEnemy)
                {
                    Vector3 d = enemyPos - origin; d.y = 0f;
                    dist = Mathf.Clamp(d.magnitude, ab.MinRange, ab.Range);
                }
                else dist = Mathf.Lerp(ab.MinRange, ab.Range, 0.6f);
                a.Distance = dist; a.Point = origin + dir * dist; break;
            }
            default:
                a.Distance = ab.Range; a.Point = origin + dir * ab.Range; break;
        }
        return a;
    }

    // Mouse/PC: punto del terreno sotto il puntatore. Oltre la portata massima la mira si ferma al limite ma
    // InRange diventa false (indicatore rosso, esecuzione negata).
    public static BestieAim FromPoint(BestieAbility ab, Vector3 origin, Vector3 forward, Vector3 point)
    {
        BestieAim a = new BestieAim();
        a.Origin = origin;
        a.InRange = true;
        Vector3 d = point - origin; d.y = 0f;
        float raw = d.magnitude;
        Vector3 dir = raw > 0.05f ? d / raw : Flat(forward);
        a.Direction = dir;
        a.HasDirection = ab.Targeting != BestieTargeting.Self;
        switch (ab.Targeting)
        {
            case BestieTargeting.Self:
                a.Point = origin; a.Distance = 0f; break;
            case BestieTargeting.Ground:
            {
                float dist = Mathf.Clamp(raw, ab.MinRange, ab.Range);
                a.Distance = dist; a.Point = origin + dir * dist;
                if (raw > ab.Range + 0.01f) a.InRange = false;
                break;
            }
            default:
                a.Distance = ab.Range; a.Point = origin + dir * ab.Range; break;
        }
        return a;
    }

    public static bool InCone(Vector3 origin, Vector3 dir, float range, float angleDeg, Vector3 point)
    {
        Vector3 d = point - origin; d.y = 0f;
        float dist = d.magnitude;
        if (dist > range) return false;
        if (dist < 0.01f) return true;
        return Vector3.Dot(d / dist, dir) >= Mathf.Cos(angleDeg * 0.5f * Mathf.Deg2Rad);
    }
}

// AbilityPreviewController: testi e icone dell'anteprima (menu), costruiti dai parametri reali dell'abilita'.
public static class BestieAbilityPreview
{
    private static readonly string[] TypeKeys = { "type_dash", "type_area", "type_line", "type_zone", "type_cone", "type_buff" };

    private static int TypeIndex(BestieAbility ab)
    {
        switch (ab.Kind)
        {
            case BestieAbilityKind.Dash: return 0;
            case BestieAbilityKind.Area: return 1;
            case BestieAbilityKind.Line: return 2;
            case BestieAbilityKind.Zone: return 3;
            case BestieAbilityKind.Cone: return 4;
            default: return 5;
        }
    }

    public static string TypeName(BestieAbility ab) { return BestieLoc.T(TypeKeys[TypeIndex(ab)]); }

    public static string Description(BestieAbility ab)
    {
        string s;
        switch (ab.Kind)
        {
            case BestieAbilityKind.Dash: s = BestieLoc.T("desc_dash"); break;
            case BestieAbilityKind.Area: s = BestieLoc.T("desc_area"); break;
            case BestieAbilityKind.Line: s = BestieLoc.T("desc_line"); break;
            case BestieAbilityKind.Zone: s = BestieLoc.T("desc_zone"); break;
            case BestieAbilityKind.Cone: s = BestieLoc.T("desc_cone"); break;
            default: s = BestieLoc.T("desc_buff"); break;
        }
        if (ab.Ticks > 1) s += " " + BestieLoc.Tf("desc_hits", ab.Ticks, ab.Duration.ToString("0.#"));
        if (ab.Heal > 0f) s += " " + BestieLoc.Tf("desc_heal", ab.Heal.ToString("0"));
        if (ab.Invulnerable > 0f) s += " " + BestieLoc.Tf("desc_inv", ab.Invulnerable.ToString("0.#"));
        if (ab.SpeedMult > 1f) s += " " + BestieLoc.Tf("desc_speed", ab.SpeedMult.ToString("0.#"));
        return s;
    }

    private static void Add(ref string s, string part)
    {
        if (s.Length > 0) s += " | ";
        s += part;
    }

    public static string StatsLine(BestieAbility ab)
    {
        string s = "";
        if (ab.Damage > 0f) Add(ref s, BestieLoc.T("lbl_damage") + " " + (ab.Ticks > 1 ? ab.Damage.ToString("0") + "x" + ab.Ticks : ab.Damage.ToString("0")));
        if (ab.Heal > 0f) Add(ref s, BestieLoc.T("lbl_heal") + " " + ab.Heal.ToString("0"));
        if (ab.Targeting != BestieTargeting.Self && ab.Range > 0f) Add(ref s, BestieLoc.T("lbl_range") + " " + ab.Range.ToString("0.#"));
        if (ab.Radius > 0f && ab.Kind != BestieAbilityKind.Line) Add(ref s, BestieLoc.T("lbl_area") + " " + ab.Radius.ToString("0.#"));
        if (ab.ConeAngle > 0f) Add(ref s, BestieLoc.T("lbl_angle") + " " + ab.ConeAngle.ToString("0") + "°");
        Add(ref s, BestieLoc.T("lbl_cast") + " " + (ab.CastTime > 0f ? ab.CastTime.ToString("0.#") + BestieLoc.T("lbl_secs") : BestieLoc.T("lbl_instant")));
        if (ab.Kind != BestieAbilityKind.Buff && ab.Duration > 0f) Add(ref s, BestieLoc.T("lbl_channel") + " " + ab.Duration.ToString("0.#") + BestieLoc.T("lbl_secs"));
        Add(ref s, BestieLoc.T("lbl_cooldown") + " " + ab.Cooldown.ToString("0.#") + BestieLoc.T("lbl_secs"));
        return s;
    }

    public static string WeaponStats(BestieWeapon w)
    {
        return BestieLoc.Tf("wp_stats", w.DamageMult.ToString("0.##"), (1f / Mathf.Max(0.1f, w.LockoutMult)).ToString("0.##"),
            (w.RangeBonus >= 0f ? "+" : "") + w.RangeBonus.ToString("0.#"));
    }
}

// Icone procedurali (nessun asset): una per tipo di abilita', colorabili con GUI.color.
public static class BestieIcons
{
    private static readonly Texture2D[] cache = new Texture2D[6];

    public static Texture2D Get(BestieAbility ab)
    {
        int i;
        switch (ab.Kind)
        {
            case BestieAbilityKind.Dash: i = 0; break;
            case BestieAbilityKind.Area: i = 1; break;
            case BestieAbilityKind.Line: i = 2; break;
            case BestieAbilityKind.Zone: i = 3; break;
            case BestieAbilityKind.Cone: i = 4; break;
            default: i = 5; break;
        }
        if (cache[i] == null) cache[i] = Make(i);
        return cache[i];
    }

    private static Texture2D Make(int type)
    {
        const int n = 48;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
                px[y * n + x] = Inside(type, u, v) ? Color.white : new Color(1f, 1f, 1f, 0f);
            }
        t.SetPixels(px);
        t.Apply();
        t.filterMode = FilterMode.Bilinear;
        return t;
    }

    private static bool Inside(int type, float u, float v)
    {
        float r = Mathf.Sqrt(u * u + v * v);
        switch (type)
        {
            case 0: return (Mathf.Abs(v) < 0.12f && u > -0.8f && u < 0.35f) || (u >= 0.3f && u < 0.85f && Mathf.Abs(v) < (0.85f - u) * 0.95f);
            case 1: return Mathf.Abs(r - 0.62f) < 0.1f || r < 0.14f;
            case 2: return (Mathf.Abs(u) < 0.11f && v > -0.85f && v < 0.4f) || (v >= 0.35f && v < 0.9f && Mathf.Abs(u) < (0.9f - v) * 0.8f);
            case 3: return Mathf.Abs(r - 0.55f) < 0.08f || (r < 0.85f && r > 0.25f && (Mathf.Abs(u) < 0.06f || Mathf.Abs(v) < 0.06f)) || r < 0.1f;
            case 4: return v > -0.7f && r < 0.95f && Mathf.Abs(u) < (v + 0.7f) * 0.7f;
            default: return (Mathf.Abs(u) < 0.14f && Mathf.Abs(v) < 0.7f) || (Mathf.Abs(v) < 0.14f && Mathf.Abs(u) < 0.7f);
        }
    }
}
