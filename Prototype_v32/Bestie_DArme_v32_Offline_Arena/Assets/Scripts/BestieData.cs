using UnityEngine;

public enum BestieAbilityKind { Dash, Area, Line, Zone, Buff, Cone }
public enum BestieTargeting { Self, Direction, Ground, Cone }
public enum BestieIndicatorType { SelfRing, Circle, Line, Cone }
public enum BestieReleaseMode { OnRelease, OnReady }
public enum BestieAttackShape { Arc, Line }
public enum BestieModeId { ThreeVsThree = 0, DefendKing = 1, FreeArena = 2, Training = 3 }

// Abilita': un solo schema dati per tutte le armi. Tutti i parametri sono configurabili qui (nessun valore nei pulsanti):
// Range = MaxRange, Radius = AreaRadius, Duration = ChannelDuration (durata della canalizzazione o del potenziamento).
public class BestieAbility
{
    public string Id, NameKey;
    public BestieAbilityKind Kind;
    public BestieTargeting Targeting;
    public BestieIndicatorType IndicatorType;
    public BestieReleaseMode ReleaseMode;
    public float Damage, Cooldown, Duration, Range, MinRange, Radius, ConeAngle, CastTime;
    public float Heal, Invulnerable, Knockback;
    public float SpeedMult = 1f;
    public float MovementSpeedMultiplier = 0.5f;      // velocita' di movimento durante la preparazione
    public int Ticks = 1;
    public bool MovementWhileCasting = true, CanRotateWhileCasting = true, CanCancel = true, Interruptible = true;

    public float MaxRange { get { return Range; } }
    public float AreaRadius { get { return Radius; } }
    public float ChannelDuration { get { return Duration; } }
}

public class BestieCharacter
{
    public string Id, NameKey, DescKey, RoleKey, StrengthKey, WeaknessKey;
    public float MaxHealth, Speed, BaseDamage, AttackWidth = 1f;
    public BestieAttackShape Shape;
    public float[] Range, Lockout, MinDot;          // un valore per ciascuno dei 3 colpi della combo
    public BestieAbility[] Abilities;
    public Color[] SkinColors;                      // colore principale delle 3 skin
    public string ModelResource;                    // percorso Resources del futuro modello (prefab FBX), es. Characters/orso
    // Danno piatto: i tre colpi della combo infliggono lo stesso danno (nessun moltiplicatore, decisione 29-30/12/2026).
    public float ComboDamage(int step) { return BaseDamage; }
}

public class BestieMap
{
    public string Id, NameKey, DescKey, HazardKey;
    public bool Complete;
    public float HalfX, HalfZ, Zoom = 1f, FogDensity, LightIntensity;
    public Color Floor, Wall, Fog, Ambient, LightColor;
    // Ostacoli con collisione: x, z, raggio, tipo (0 riparo, 1 albero, 2 pilastro, 3 cristallo)
    public Vector4[] Obstacles;
}

public class BestieMode
{
    public BestieModeId Id;
    public string NameKey, DescKey, MissingKey;
    public bool Complete = true;
}

public static class BestieDatabase
{
    public static readonly string[] SkinKeys = { "skin_classic", "skin_night", "skin_royal" };
    public static readonly int[] SkinUnlockLevel = { 1, 2, 4 };

    public static readonly BestieCharacter[] Characters = BuildCharacters();
    public static readonly BestieCharacter King = BuildKing();
    public static readonly BestieCharacter Dummy = BuildDummy();
    public static readonly BestieMap[] Maps = BuildMaps();
    public static readonly BestieMode[] Modes = BuildModes();

    public static int CharacterIndex(string id)
    {
        for (int i = 0; i < Characters.Length; i++) if (Characters[i].Id == id) return i;
        return 0;
    }
    public static BestieCharacter GetCharacter(string id) { return Characters[CharacterIndex(id)]; }
    public static BestieMap GetMap(string id)
    {
        for (int i = 0; i < Maps.Length; i++) if (Maps[i].Id == id) return Maps[i];
        return Maps[0];
    }
    public static BestieMode GetMode(BestieModeId id)
    {
        for (int i = 0; i < Modes.Length; i++) if (Modes[i].Id == id) return Modes[i];
        return Modes[0];
    }

    private static Color[] Skins(float r1, float g1, float b1, float r2, float g2, float b2, float r3, float g3, float b3)
    {
        return new[] { new Color(r1, g1, b1), new Color(r2, g2, b2), new Color(r3, g3, b3) };
    }

    private static BestieCharacter[] BuildCharacters()
    {
        return new[]
        {
            new BestieCharacter
            {
                Id = "orso", NameKey = "ch_orso_n", DescKey = "ch_orso_d", RoleKey = "ch_orso_r", StrengthKey = "ch_orso_s", WeaknessKey = "ch_orso_w",
                MaxHealth = 130f, Speed = 3.9f, BaseDamage = 20f, Shape = BestieAttackShape.Arc,
                Range = new[] { 2.6f, 2.6f, 2.6f }, Lockout = new[] { 0.38f, 0.38f, 0.38f }, MinDot = new[] { 0.35f, 0.35f, 0.35f },
                SkinColors = Skins(0.55f, 0.29f, 0.16f, 0.22f, 0.24f, 0.34f, 0.76f, 0.60f, 0.20f), ModelResource = "Characters/orso",
                Abilities = BestieWeaponDatabase.DefaultAbilities("orso")
            },
            new BestieCharacter
            {
                Id = "lupo", NameKey = "ch_lupo_n", DescKey = "ch_lupo_d", RoleKey = "ch_lupo_r", StrengthKey = "ch_lupo_s", WeaknessKey = "ch_lupo_w",
                MaxHealth = 80f, Speed = 4.6f, BaseDamage = 14f, Shape = BestieAttackShape.Line, AttackWidth = 0.9f,
                Range = new[] { 7f, 7f, 7f }, Lockout = new[] { 0.34f, 0.34f, 0.34f }, MinDot = new[] { 0f, 0f, 0f },
                SkinColors = Skins(0.50f, 0.52f, 0.56f, 0.18f, 0.20f, 0.26f, 0.85f, 0.88f, 0.92f), ModelResource = "Characters/lupo",
                Abilities = BestieWeaponDatabase.DefaultAbilities("lupo")
            },
            new BestieCharacter
            {
                Id = "cervo", NameKey = "ch_cervo_n", DescKey = "ch_cervo_d", RoleKey = "ch_cervo_r", StrengthKey = "ch_cervo_s", WeaknessKey = "ch_cervo_w",
                MaxHealth = 110f, Speed = 4.1f, BaseDamage = 18f, Shape = BestieAttackShape.Arc,
                Range = new[] { 2.9f, 2.9f, 2.9f }, Lockout = new[] { 0.40f, 0.40f, 0.40f }, MinDot = new[] { 0.40f, 0.40f, 0.40f },
                SkinColors = Skins(0.70f, 0.52f, 0.30f, 0.90f, 0.88f, 0.82f, 0.25f, 0.45f, 0.28f), ModelResource = "Characters/cervo",
                Abilities = BestieWeaponDatabase.DefaultAbilities("cervo")
            },
            new BestieCharacter
            {
                Id = "volpe", NameKey = "ch_volpe_n", DescKey = "ch_volpe_d", RoleKey = "ch_volpe_r", StrengthKey = "ch_volpe_s", WeaknessKey = "ch_volpe_w",
                MaxHealth = 75f, Speed = 5.2f, BaseDamage = 16f, Shape = BestieAttackShape.Arc,
                Range = new[] { 2.4f, 2.4f, 2.4f }, Lockout = new[] { 0.30f, 0.30f, 0.30f }, MinDot = new[] { 0.30f, 0.30f, 0.30f },
                SkinColors = Skins(0.90f, 0.45f, 0.15f, 0.60f, 0.60f, 0.62f, 0.70f, 0.12f, 0.15f), ModelResource = "Characters/volpe",
                Abilities = BestieWeaponDatabase.DefaultAbilities("volpe")
            },
            new BestieCharacter
            {
                Id = "gufo", NameKey = "ch_gufo_n", DescKey = "ch_gufo_d", RoleKey = "ch_gufo_r", StrengthKey = "ch_gufo_s", WeaknessKey = "ch_gufo_w",
                MaxHealth = 70f, Speed = 4.3f, BaseDamage = 13f, Shape = BestieAttackShape.Line, AttackWidth = 1f,
                Range = new[] { 6f, 6f, 6f }, Lockout = new[] { 0.40f, 0.40f, 0.40f }, MinDot = new[] { 0f, 0f, 0f },
                SkinColors = Skins(0.50f, 0.42f, 0.33f, 0.40f, 0.25f, 0.60f, 0.90f, 0.90f, 0.95f), ModelResource = "Characters/gufo",
                Abilities = BestieWeaponDatabase.DefaultAbilities("gufo")
            }
        };
    }

    private static BestieCharacter BuildKing()
    {
        return new BestieCharacter
        {
            Id = "re", NameKey = "ch_re_n", DescKey = "ch_re_n", RoleKey = "ch_re_n", StrengthKey = "ch_re_n", WeaknessKey = "ch_re_n",
            MaxHealth = 300f, Speed = 0f, BaseDamage = 0f, Shape = BestieAttackShape.Arc,
            Range = new[] { 0f, 0f, 0f }, Lockout = new[] { 1f, 1f, 1f }, MinDot = new[] { 0f, 0f, 0f },
            SkinColors = Skins(0.62f, 0.12f, 0.18f, 0.62f, 0.12f, 0.18f, 0.62f, 0.12f, 0.18f), Abilities = new BestieAbility[0]
        };
    }

    private static BestieCharacter BuildDummy()
    {
        return new BestieCharacter
        {
            Id = "dummy", NameKey = "ch_dummy_n", DescKey = "ch_dummy_n", RoleKey = "ch_dummy_n", StrengthKey = "ch_dummy_n", WeaknessKey = "ch_dummy_n",
            MaxHealth = 250f, Speed = 0f, BaseDamage = 0f, Shape = BestieAttackShape.Arc,
            Range = new[] { 0f, 0f, 0f }, Lockout = new[] { 1f, 1f, 1f }, MinDot = new[] { 0f, 0f, 0f },
            SkinColors = Skins(0.55f, 0.5f, 0.4f, 0.55f, 0.5f, 0.4f, 0.55f, 0.5f, 0.4f), Abilities = new BestieAbility[0]
        };
    }

    private static BestieMap[] BuildMaps()
    {
        return new[]
        {
            new BestieMap
            {
                Id = "cortile", NameKey = "map_cortile_n", DescKey = "map_cortile_d", HazardKey = "map_cortile_h", Complete = true,
                HalfX = 10.5f, HalfZ = 8.5f, Zoom = 1f, Floor = new Color(0.19f, 0.21f, 0.25f), Wall = new Color(0.12f, 0.14f, 0.19f),
                Fog = new Color(0.12f, 0.15f, 0.20f), FogDensity = 0.012f, Ambient = new Color(0.42f, 0.44f, 0.52f),
                LightColor = new Color(0.68f, 0.74f, 1f), LightIntensity = 0.85f,
                Obstacles = new[] { new Vector4(-5f, 1.8f, 1.0f, 0f), new Vector4(0f, 1.8f, 1.0f, 0f), new Vector4(5f, 1.8f, 1.0f, 0f) }
            },
            new BestieMap
            {
                Id = "foresta", NameKey = "map_foresta_n", DescKey = "map_foresta_d", HazardKey = "map_foresta_h", Complete = false,
                HalfX = 12f, HalfZ = 9.5f, Zoom = 1.1f, Floor = new Color(0.12f, 0.20f, 0.10f), Wall = new Color(0.07f, 0.12f, 0.07f),
                Fog = new Color(0.06f, 0.12f, 0.09f), FogDensity = 0.03f, Ambient = new Color(0.25f, 0.33f, 0.30f),
                LightColor = new Color(0.5f, 0.7f, 0.6f), LightIntensity = 0.6f,
                Obstacles = new[]
                {
                    new Vector4(-8f, 2f, 0.9f, 1f), new Vector4(8f, 2f, 0.9f, 1f), new Vector4(-4f, 0f, 0.9f, 1f), new Vector4(4f, 0f, 0.9f, 1f),
                    new Vector4(0f, 3.5f, 0.9f, 1f), new Vector4(-8f, -3f, 0.9f, 1f), new Vector4(8f, -3f, 0.9f, 1f)
                }
            },
            new BestieMap
            {
                Id = "sotterranei", NameKey = "map_sotterranei_n", DescKey = "map_sotterranei_d", HazardKey = "map_sotterranei_h", Complete = false,
                HalfX = 9f, HalfZ = 7.5f, Zoom = 0.95f, Floor = new Color(0.14f, 0.13f, 0.15f), Wall = new Color(0.09f, 0.08f, 0.10f),
                Fog = new Color(0.05f, 0.04f, 0.06f), FogDensity = 0.045f, Ambient = new Color(0.20f, 0.18f, 0.22f),
                LightColor = new Color(0.9f, 0.6f, 0.4f), LightIntensity = 0.35f,
                Obstacles = new[]
                {
                    new Vector4(-4.5f, 0f, 0.9f, 2f), new Vector4(4.5f, 0f, 0.9f, 2f), new Vector4(0f, 1.5f, 0.9f, 2f),
                    new Vector4(-7f, -2.5f, 0.9f, 2f), new Vector4(7f, -2.5f, 0.9f, 2f)
                }
            },
            new BestieMap
            {
                Id = "ghiaccio", NameKey = "map_ghiaccio_n", DescKey = "map_ghiaccio_d", HazardKey = "map_ghiaccio_h", Complete = false,
                HalfX = 11f, HalfZ = 9f, Zoom = 1.05f, Floor = new Color(0.62f, 0.75f, 0.85f), Wall = new Color(0.45f, 0.58f, 0.70f),
                Fog = new Color(0.55f, 0.68f, 0.80f), FogDensity = 0.02f, Ambient = new Color(0.55f, 0.62f, 0.72f),
                LightColor = new Color(0.8f, 0.9f, 1f), LightIntensity = 0.9f,
                Obstacles = new[]
                {
                    new Vector4(-6f, 2f, 0.9f, 3f), new Vector4(6f, 2f, 0.9f, 3f), new Vector4(-3f, -1.5f, 0.9f, 3f),
                    new Vector4(3f, -1.5f, 0.9f, 3f), new Vector4(0f, 0.5f, 0.9f, 3f), new Vector4(-9f, -2f, 0.9f, 3f), new Vector4(9f, -2f, 0.9f, 3f)
                }
            }
        };
    }

    private static BestieMode[] BuildModes()
    {
        return new[]
        {
            new BestieMode { Id = BestieModeId.ThreeVsThree, NameKey = "mode_3v3_n", DescKey = "mode_3v3_d", MissingKey = "mode_3v3_m" },
            new BestieMode { Id = BestieModeId.DefendKing, NameKey = "mode_king_n", DescKey = "mode_king_d", MissingKey = "mode_king_m" },
            new BestieMode { Id = BestieModeId.FreeArena, NameKey = "mode_free_n", DescKey = "mode_free_d", MissingKey = "mode_free_m" },
            new BestieMode { Id = BestieModeId.Training, NameKey = "mode_train_n", DescKey = "mode_train_d", MissingKey = "mode_train_m" }
        };
    }
}
