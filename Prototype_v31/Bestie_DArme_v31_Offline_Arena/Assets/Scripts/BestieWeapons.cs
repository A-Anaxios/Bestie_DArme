using UnityEngine;
using Kind = BestieAbilityKind;
using Tg = BestieTargeting;

// Armi: ogni personaggio ha 3 armi iniziali, tutte disponibili subito. L'arma cambia modello, statistiche del colpo base
// e le tre abilita'. Gli identificativi (es. "orso_hammer", "orso_hammer_1") sono stabili: sono usati nei salvataggi.
public class BestieWeapon
{
    public string Id, CharacterId, NameKey, DescKey;
    public float DamageMult = 1f, LockoutMult = 1f, RangeBonus;
    public BestieAbility[] Abilities;
}

public static class BestieWeaponDatabase
{
    public static readonly BestieWeapon[] All = Build();

    public static BestieWeapon Get(string id)
    {
        for (int i = 0; i < All.Length; i++) if (All[i].Id == id) return All[i];
        return All[0];
    }

    public static BestieWeapon[] ForCharacter(string characterId)
    {
        System.Collections.Generic.List<BestieWeapon> list = new System.Collections.Generic.List<BestieWeapon>();
        for (int i = 0; i < All.Length; i++) if (All[i].CharacterId == characterId) list.Add(All[i]);
        return list.ToArray();
    }

    public static BestieWeapon Default(string characterId)
    {
        for (int i = 0; i < All.Length; i++) if (All[i].CharacterId == characterId) return All[i];
        return null;
    }

    public static BestieAbility[] DefaultAbilities(string characterId)
    {
        BestieWeapon w = Default(characterId);
        return w != null ? w.Abilities : new BestieAbility[0];
    }

    // Parametri di ogni abilita': tutti qui, nessun valore nel codice dei pulsanti.
    // (id, tipo, puntamento, danno, ricarica, preparazione, durata/canale, portata, raggio, ampiezza cono, colpi, spinta, cura, invuln., velocita')
    private static BestieAbility A(string id, Kind kind, Tg tg, float dmg, float cd, float cast, float dur, float range, float radius,
        float cone, int ticks, float knock, float heal, float inv, float spd,
        float minRange = 0f, BestieReleaseMode rel = BestieReleaseMode.OnRelease, float moveMult = 0.5f)
    {
        BestieIndicatorType ind = tg == Tg.Direction ? BestieIndicatorType.Line
            : (tg == Tg.Cone ? BestieIndicatorType.Cone
            : (tg == Tg.Ground ? BestieIndicatorType.Circle
            : (radius > 0f ? BestieIndicatorType.Circle : BestieIndicatorType.SelfRing)));
        return new BestieAbility
        {
            Id = id, NameKey = "wa_" + id + "_n", Kind = kind, Targeting = tg, IndicatorType = ind,
            Damage = dmg, Cooldown = cd, CastTime = cast, Duration = dur, Range = range, MinRange = minRange, Radius = radius,
            ConeAngle = cone, Ticks = ticks, Knockback = knock, Heal = heal, Invulnerable = inv, SpeedMult = spd,
            ReleaseMode = rel, MovementSpeedMultiplier = moveMult
        };
    }

    private static BestieWeapon W(string id, string character, float dmgMult, float lockMult, float rangeBonus,
        BestieAbility a1, BestieAbility a2, BestieAbility a3)
    {
        return new BestieWeapon
        {
            Id = id, CharacterId = character, NameKey = "wp_" + id + "_n", DescKey = "wp_" + id + "_d",
            DamageMult = dmgMult, LockoutMult = lockMult, RangeBonus = rangeBonus, Abilities = new[] { a1, a2, a3 }
        };
    }

    private static BestieWeapon[] Build()
    {
        return new[]
        {
            // ---------------- Orso
            W("orso_hammer", "orso", 1f, 1f, 0f,
                A("orso_hammer_1", Kind.Dash, Tg.Direction, 32, 5, 0.4f, 0, 3.2f, 2.3f, 0, 1, 5, 0, 0, 1),
                A("orso_hammer_2", Kind.Area, Tg.Self, 38, 8, 0.8f, 0, 0, 3.5f, 0, 1, 6, 0, 0, 1),
                A("orso_hammer_3", Kind.Buff, Tg.Self, 0, 12, 0, 0.55f, 0, 0, 0, 1, 0, 35, 0.55f, 1)),
            W("orso_axe", "orso", 1.1f, 0.9f, -0.2f,
                A("orso_axe_1", Kind.Cone, Tg.Cone, 36, 6, 0.6f, 0, 4.2f, 0, 120, 1, 3, 0, 0, 1),
                A("orso_axe_2", Kind.Area, Tg.Self, 11, 11, 0.3f, 1.6f, 0, 3.0f, 0, 4, 1, 0, 0, 1),
                A("orso_axe_3", Kind.Buff, Tg.Self, 0, 12, 0, 4, 0, 0, 0, 1, 0, 10, 0, 1.4f)),
            W("orso_maul", "orso", 1.25f, 1.2f, 0.2f,
                A("orso_maul_1", Kind.Zone, Tg.Ground, 45, 10, 1.2f, 0, 5, 2.8f, 0, 1, 6, 0, 0, 1, 1f),
                A("orso_maul_2", Kind.Cone, Tg.Cone, 50, 9, 1.0f, 0, 3.4f, 0, 90, 1, 7, 0, 0, 1),
                A("orso_maul_3", Kind.Buff, Tg.Self, 0, 14, 0.5f, 1.2f, 0, 0, 0, 1, 0, 20, 1.2f, 1)),
            // ---------------- Lupo
            W("lupo_longbow", "lupo", 1f, 1.1f, 1f,
                A("lupo_longbow_1", Kind.Zone, Tg.Ground, 9, 9, 1.0f, 1.6f, 7, 2.8f, 0, 4, 0, 0, 0, 1),
                A("lupo_longbow_2", Kind.Line, Tg.Direction, 40, 6, 0.8f, 0, 10, 1.1f, 0, 1, 2, 0, 0, 1),
                A("lupo_longbow_3", Kind.Buff, Tg.Self, 0, 10, 0, 3, 0, 0, 0, 1, 0, 0, 0.25f, 1.6f)),
            W("lupo_recurve", "lupo", 0.9f, 0.8f, -0.5f,
                A("lupo_recurve_1", Kind.Line, Tg.Direction, 12, 5, 0.2f, 0.9f, 8, 0.9f, 0, 3, 0, 0, 0, 1),
                A("lupo_recurve_2", Kind.Dash, Tg.Direction, 0, 6, 0, 0, 4.5f, 0, 0, 1, 0, 0, 0.4f, 1),
                A("lupo_recurve_3", Kind.Zone, Tg.Ground, 7, 11, 0.6f, 2.0f, 6, 2.2f, 0, 5, 0, 0, 0, 1)),
            W("lupo_crossbow", "lupo", 1.3f, 1.4f, 0.5f,
                A("lupo_crossbow_1", Kind.Line, Tg.Direction, 60, 8, 1.4f, 0, 11, 0.8f, 0, 1, 3, 0, 0, 1),
                A("lupo_crossbow_2", Kind.Zone, Tg.Ground, 40, 12, 0.7f, 0, 5, 2.4f, 0, 1, 5, 0, 0, 1, 1.5f),
                A("lupo_crossbow_3", Kind.Buff, Tg.Self, 0, 14, 1.0f, 0.4f, 0, 0, 0, 1, 0, 15, 0.4f, 1, 0f, BestieReleaseMode.OnReady, 0.3f)),
            // ---------------- Cervo
            W("cervo_sword", "cervo", 1f, 0.95f, 0f,
                A("cervo_sword_1", Kind.Line, Tg.Direction, 34, 5, 0.3f, 0, 5, 1.2f, 0, 1, 3, 0, 0, 1),
                A("cervo_sword_2", Kind.Buff, Tg.Self, 0, 11, 0, 1.5f, 0, 0, 0, 1, 0, 10, 1.5f, 1),
                A("cervo_sword_3", Kind.Dash, Tg.Direction, 30, 9, 0.5f, 0, 4.5f, 2.0f, 0, 1, 6, 0, 0, 1)),
            W("cervo_greatsword", "cervo", 1.3f, 1.25f, 0.3f,
                A("cervo_greatsword_1", Kind.Cone, Tg.Cone, 52, 8, 1.0f, 0, 3.8f, 0, 100, 1, 4, 0, 0, 1),
                A("cervo_greatsword_2", Kind.Area, Tg.Self, 30, 10, 0.6f, 0, 0, 3.2f, 0, 1, 5, 0, 0, 1),
                A("cervo_greatsword_3", Kind.Buff, Tg.Self, 0, 13, 0.8f, 0.8f, 0, 0, 0, 1, 0, 25, 0.8f, 1)),
            W("cervo_spear", "cervo", 0.95f, 1f, 0.8f,
                A("cervo_spear_1", Kind.Line, Tg.Direction, 44, 6, 0.5f, 0, 7, 1.0f, 0, 1, 3, 0, 0, 1),
                A("cervo_spear_2", Kind.Dash, Tg.Direction, 22, 8, 0.3f, 0, 5, 2.0f, 0, 1, 3, 0, 0.3f, 1),
                A("cervo_spear_3", Kind.Cone, Tg.Cone, 30, 7, 0.4f, 0, 4.5f, 0, 60, 1, 2, 0, 0, 1)),
            // ---------------- Volpe
            W("volpe_daggers", "volpe", 1f, 0.85f, 0f,
                A("volpe_daggers_1", Kind.Area, Tg.Self, 15, 4.5f, 0, 0.4f, 0, 2.8f, 0, 2, 2, 0, 0, 1),
                A("volpe_daggers_2", Kind.Dash, Tg.Direction, 18, 7, 0.2f, 0, 4.5f, 1.8f, 0, 1, 2, 0, 0.6f, 1),
                A("volpe_daggers_3", Kind.Area, Tg.Self, 10, 12, 0.4f, 1.8f, 0, 3.0f, 0, 6, 1, 0, 0, 1)),
            W("volpe_claws", "volpe", 0.9f, 0.75f, -0.3f,
                A("volpe_claws_1", Kind.Cone, Tg.Cone, 22, 3, 0, 0, 3.0f, 0, 90, 1, 1, 0, 0, 1),
                A("volpe_claws_2", Kind.Dash, Tg.Direction, 26, 7, 0.4f, 0, 5.5f, 1.8f, 0, 1, 2, 0, 0, 1),
                A("volpe_claws_3", Kind.Buff, Tg.Self, 0, 12, 0, 4, 0, 0, 0, 1, 0, 0, 0, 1.5f)),
            W("volpe_scimitar", "volpe", 1.15f, 1f, 0.3f,
                A("volpe_scimitar_1", Kind.Cone, Tg.Cone, 40, 6, 0.5f, 0, 3.8f, 0, 150, 1, 2, 0, 0, 1),
                A("volpe_scimitar_2", Kind.Dash, Tg.Direction, 0, 8, 0, 0, 4.0f, 0, 0, 1, 0, 0, 0.7f, 1),
                A("volpe_scimitar_3", Kind.Zone, Tg.Ground, 55, 13, 1.0f, 0, 4, 1.6f, 0, 1, 3, 0, 0, 1)),
            // ---------------- Gufo
            W("gufo_staff", "gufo", 1f, 1f, 0f,
                A("gufo_staff_1", Kind.Line, Tg.Direction, 36, 4, 0.4f, 0, 9, 0.9f, 0, 1, 1, 0, 0, 1),
                A("gufo_staff_2", Kind.Dash, Tg.Direction, 0, 8, 0, 0, 5, 0, 0, 1, 0, 0, 0.8f, 1),
                A("gufo_staff_3", Kind.Zone, Tg.Ground, 55, 14, 1.5f, 0, 5, 3.6f, 0, 1, 6, 0, 0, 1)),
            W("gufo_scepter", "gufo", 0.9f, 0.9f, -0.5f,
                A("gufo_scepter_1", Kind.Line, Tg.Direction, 14, 6, 0.3f, 0.9f, 7, 1.4f, 0, 3, 0, 0, 0, 1),
                A("gufo_scepter_2", Kind.Buff, Tg.Self, 0, 12, 0.6f, 1.2f, 0, 0, 0, 1, 0, 10, 1.2f, 1),
                A("gufo_scepter_3", Kind.Zone, Tg.Ground, 9, 15, 1.0f, 2.4f, 6, 3.0f, 0, 6, 0, 0, 0, 1)),
            W("gufo_tome", "gufo", 1.1f, 1.2f, 0.5f,
                A("gufo_tome_1", Kind.Zone, Tg.Ground, 46, 8, 1.0f, 0, 7, 2.2f, 0, 1, 3, 0, 0, 1),
                A("gufo_tome_2", Kind.Buff, Tg.Self, 0, 13, 1.2f, 0, 0, 0, 0, 1, 0, 45, 0, 1),
                A("gufo_tome_3", Kind.Cone, Tg.Cone, 42, 9, 0.8f, 0, 5.5f, 0, 80, 1, 3, 0, 0, 1))
        };
    }
}

// WeaponSelectionController: arma scelta per ogni personaggio, salvata in PlayerPrefs ("bd_weapon_<personaggio>").
public static class BestieWeaponSelection
{
    public static string Get(string characterId)
    {
        BestieWeapon def = BestieWeaponDatabase.Default(characterId);
        if (def == null) return "";
        string saved = BestieSave.GetString("weapon_" + characterId, "");
        if (saved.Length > 0)
        {
            BestieWeapon w = BestieWeaponDatabase.Get(saved);
            if (w.Id == saved && w.CharacterId == characterId) return saved;
        }
        return def.Id;
    }

    public static void Set(string characterId, string weaponId)
    {
        BestieWeapon w = BestieWeaponDatabase.Get(weaponId);
        if (w.Id != weaponId || w.CharacterId != characterId) return;
        BestieSave.SetString("weapon_" + characterId, weaponId);
        BestieSave.Flush();
    }
}

// AbilityLoadoutController: le tre abilita' attive dipendono dall'arma scelta e cambiano subito con essa.
public static class BestieLoadout
{
    public static BestieAbility[] For(string characterId, string weaponId)
    {
        BestieWeapon w = BestieWeaponDatabase.Get(weaponId);
        if (w.CharacterId != characterId) w = BestieWeaponDatabase.Default(characterId);
        return w != null ? w.Abilities : new BestieAbility[0];
    }

    public static BestieAbility[] Current(string characterId)
    {
        return For(characterId, BestieWeaponSelection.Get(characterId));
    }
}
