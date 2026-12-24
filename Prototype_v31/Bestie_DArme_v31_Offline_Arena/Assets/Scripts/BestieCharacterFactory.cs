using UnityEngine;

// Costruisce i personaggi. I modelli sono PROVVISORI (primitive). Per sostituirli: importare un modello FBX riggato,
// creare un prefab con un figlio "Body" (il renderer che lampeggia) e salvarlo in Resources/Characters/<id>.prefab
// (es. Resources/Characters/orso.prefab): verra' usato automaticamente al posto delle primitive.
public static class BestieCharacterFactory
{
    public static Color SkinColor(BestieCharacter def, int skin)
    {
        return def.SkinColors[Mathf.Clamp(skin, 0, def.SkinColors.Length - 1)];
    }

    private static Color Shade(Color c, float k) { return new Color(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), 1f); }

    private static GameObject Part(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color, Vector3 euler)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        o.name = name;
        Collider c = o.GetComponent<Collider>();
        if (c != null) Object.Destroy(c);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        o.transform.localScale = scale;
        o.transform.localEulerAngles = euler;
        BestieV27Factory.Paint(o, color);
        return o;
    }

    private static void Glow(GameObject o, Color c)
    {
        Renderer r = o.GetComponent<Renderer>();
        if (r == null) return;
        Material m = r.material;
        if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c); }
    }

    public static GameObject CreateModel(BestieCharacter def, string name, int skin, Vector3 pos)
    {
        GameObject root = new GameObject(name);
        root.transform.position = pos;

        GameObject prefab = string.IsNullOrEmpty(def.ModelResource) ? null : Resources.Load<GameObject>(def.ModelResource);
        if (prefab != null)
        {
            GameObject inst = Object.Instantiate(prefab, root.transform);
            inst.name = "Body";
            inst.transform.localPosition = new Vector3(0f, -0.8f, 0f);
            return root;
        }

        Color c = SkinColor(def, skin);
        Transform t = root.transform;
        Part(t, PrimitiveType.Capsule, "Body", Vector3.zero, new Vector3(1.05f, 1.1f, 0.9f), c, Vector3.zero);
        Part(t, PrimitiveType.Sphere, "Head", new Vector3(0f, 1.15f, 0.05f), new Vector3(0.85f, 0.78f, 0.78f), Shade(c, 1.18f), Vector3.zero);
        Decorate(def.Id, t, c);
        return root;
    }

    private static void Decorate(string id, Transform t, Color c)
    {
        Color dark = Shade(c, 0.6f), light = Shade(c, 1.3f);
        Color steel = new Color(0.62f, 0.64f, 0.70f), wood = new Color(0.45f, 0.32f, 0.20f), gold = new Color(0.90f, 0.72f, 0.25f);
        Vector3 z = Vector3.zero;
        switch (id)
        {
            case "orso":
                Part(t, PrimitiveType.Sphere, "Ear L", new Vector3(-0.38f, 1.58f, 0f), new Vector3(0.30f, 0.30f, 0.20f), dark, z);
                Part(t, PrimitiveType.Sphere, "Ear R", new Vector3(0.38f, 1.58f, 0f), new Vector3(0.30f, 0.30f, 0.20f), dark, z);
                Part(t, PrimitiveType.Sphere, "Snout", new Vector3(0f, 1.08f, 0.42f), new Vector3(0.34f, 0.26f, 0.30f), light, z);
                Part(t, PrimitiveType.Cube, "Hammer Handle", new Vector3(0.62f, 0.75f, 0.15f), new Vector3(0.18f, 1.05f, 0.18f), wood, z);
                Part(t, PrimitiveType.Cube, "Hammer Head", new Vector3(0.62f, 1.30f, 0.15f), new Vector3(0.72f, 0.34f, 0.40f), steel, z);
                break;
            case "lupo":
                Part(t, PrimitiveType.Cube, "Ear L", new Vector3(-0.30f, 1.66f, 0f), new Vector3(0.20f, 0.45f, 0.15f), dark, new Vector3(0f, 0f, 10f));
                Part(t, PrimitiveType.Cube, "Ear R", new Vector3(0.30f, 1.66f, 0f), new Vector3(0.20f, 0.45f, 0.15f), dark, new Vector3(0f, 0f, -10f));
                Part(t, PrimitiveType.Cube, "Snout", new Vector3(0f, 1.05f, 0.45f), new Vector3(0.30f, 0.25f, 0.50f), light, z);
                Part(t, PrimitiveType.Cube, "Tail", new Vector3(0f, 0.5f, -0.7f), new Vector3(0.20f, 0.20f, 0.70f), dark, new Vector3(30f, 0f, 0f));
                Part(t, PrimitiveType.Cube, "Bow", new Vector3(0.70f, 0.90f, 0.20f), new Vector3(0.08f, 1.30f, 0.08f), wood, z);
                Part(t, PrimitiveType.Cube, "Bow Top", new Vector3(0.70f, 1.50f, 0.12f), new Vector3(0.08f, 0.45f, 0.08f), wood, new Vector3(-30f, 0f, 0f));
                Part(t, PrimitiveType.Cube, "Bow Bottom", new Vector3(0.70f, 0.30f, 0.12f), new Vector3(0.08f, 0.45f, 0.08f), wood, new Vector3(30f, 0f, 0f));
                Part(t, PrimitiveType.Cube, "Bow String", new Vector3(0.70f, 0.90f, 0.02f), new Vector3(0.02f, 1.35f, 0.02f), steel, z);
                break;
            case "cervo":
                for (int s = -1; s <= 1; s += 2)
                {
                    Part(t, PrimitiveType.Cube, "Antler", new Vector3(0.25f * s, 1.80f, 0f), new Vector3(0.08f, 0.60f, 0.08f), wood, new Vector3(0f, 0f, -20f * s));
                    Part(t, PrimitiveType.Cube, "Prong", new Vector3(0.38f * s, 1.95f, 0f), new Vector3(0.07f, 0.35f, 0.07f), wood, new Vector3(0f, 0f, 25f * s));
                    Part(t, PrimitiveType.Cube, "Ear", new Vector3(0.42f * s, 1.45f, 0f), new Vector3(0.28f, 0.14f, 0.10f), dark, z);
                }
                Part(t, PrimitiveType.Cube, "Spear", new Vector3(0.65f, 1.00f, 0.20f), new Vector3(0.08f, 2.20f, 0.08f), wood, z);
                Part(t, PrimitiveType.Cube, "Spear Tip", new Vector3(0.65f, 2.20f, 0.20f), new Vector3(0.14f, 0.35f, 0.14f), steel, new Vector3(0f, 45f, 0f));
                Part(t, PrimitiveType.Cylinder, "Shield", new Vector3(-0.65f, 0.90f, 0.25f), new Vector3(0.80f, 0.06f, 0.80f), gold, new Vector3(90f, 0f, 0f));
                break;
            case "volpe":
                Part(t, PrimitiveType.Cube, "Ear L", new Vector3(-0.30f, 1.72f, 0f), new Vector3(0.22f, 0.60f, 0.12f), c, new Vector3(0f, 0f, 8f));
                Part(t, PrimitiveType.Cube, "Ear R", new Vector3(0.30f, 1.72f, 0f), new Vector3(0.22f, 0.60f, 0.12f), c, new Vector3(0f, 0f, -8f));
                Part(t, PrimitiveType.Cube, "Snout", new Vector3(0f, 1.05f, 0.45f), new Vector3(0.24f, 0.20f, 0.45f), light, z);
                Part(t, PrimitiveType.Sphere, "Tail", new Vector3(0f, 0.5f, -0.75f), new Vector3(0.50f, 0.50f, 0.95f), c, z);
                Part(t, PrimitiveType.Sphere, "Tail Tip", new Vector3(0f, 0.5f, -1.2f), new Vector3(0.36f, 0.36f, 0.36f), Color.white, z);
                Part(t, PrimitiveType.Cube, "Blade L", new Vector3(-0.65f, 0.80f, 0.25f), new Vector3(0.06f, 0.90f, 0.14f), steel, z);
                Part(t, PrimitiveType.Cube, "Blade R", new Vector3(0.65f, 0.80f, 0.25f), new Vector3(0.06f, 0.90f, 0.14f), steel, z);
                break;
            case "gufo":
                Part(t, PrimitiveType.Sphere, "Eye L", new Vector3(-0.22f, 1.20f, 0.38f), new Vector3(0.28f, 0.28f, 0.14f), Color.white, z);
                Part(t, PrimitiveType.Sphere, "Eye R", new Vector3(0.22f, 1.20f, 0.38f), new Vector3(0.28f, 0.28f, 0.14f), Color.white, z);
                Part(t, PrimitiveType.Sphere, "Pupil L", new Vector3(-0.22f, 1.20f, 0.46f), new Vector3(0.10f, 0.10f, 0.06f), Color.black, z);
                Part(t, PrimitiveType.Sphere, "Pupil R", new Vector3(0.22f, 1.20f, 0.46f), new Vector3(0.10f, 0.10f, 0.06f), Color.black, z);
                Part(t, PrimitiveType.Cube, "Tuft L", new Vector3(-0.30f, 1.62f, 0f), new Vector3(0.15f, 0.35f, 0.15f), dark, z);
                Part(t, PrimitiveType.Cube, "Tuft R", new Vector3(0.30f, 1.62f, 0f), new Vector3(0.15f, 0.35f, 0.15f), dark, z);
                Part(t, PrimitiveType.Cube, "Wing L", new Vector3(-0.62f, 0.50f, -0.10f), new Vector3(0.10f, 0.90f, 0.60f), dark, new Vector3(0f, 0f, 15f));
                Part(t, PrimitiveType.Cube, "Wing R", new Vector3(0.62f, 0.50f, -0.10f), new Vector3(0.10f, 0.90f, 0.60f), dark, new Vector3(0f, 0f, -15f));
                Part(t, PrimitiveType.Cube, "Staff", new Vector3(0.70f, 0.95f, 0.20f), new Vector3(0.10f, 1.90f, 0.10f), wood, z);
                GameObject crystal = Part(t, PrimitiveType.Sphere, "Crystal", new Vector3(0.70f, 2.05f, 0.20f), new Vector3(0.40f, 0.40f, 0.40f), new Color(0.4f, 0.9f, 1f), z);
                Glow(crystal, new Color(0.3f, 0.8f, 1f));
                break;
            case "re":
                Part(t, PrimitiveType.Cube, "Crown", new Vector3(0f, 1.62f, 0f), new Vector3(0.62f, 0.18f, 0.62f), gold, z);
                for (int k = -1; k <= 1; k++) Part(t, PrimitiveType.Cube, "Crown Spike", new Vector3(0.22f * k, 1.80f, 0f), new Vector3(0.12f, 0.24f, 0.12f), gold, z);
                Part(t, PrimitiveType.Cube, "Cape", new Vector3(0f, 0.6f, -0.5f), new Vector3(1.1f, 1.7f, 0.12f), new Color(0.45f, 0.06f, 0.10f), z);
                Part(t, PrimitiveType.Cube, "Scepter", new Vector3(0.6f, 0.9f, 0.2f), new Vector3(0.10f, 1.5f, 0.10f), gold, z);
                break;
            default:    // manichino da addestramento
                Part(t, PrimitiveType.Cube, "Pole", new Vector3(0f, -0.2f, -0.1f), new Vector3(0.18f, 1.5f, 0.18f), wood, z);
                Part(t, PrimitiveType.Cylinder, "Target", new Vector3(0f, 0.7f, 0.5f), new Vector3(0.7f, 0.05f, 0.7f), new Color(0.8f, 0.2f, 0.15f), new Vector3(90f, 0f, 0f));
                break;
        }
    }

    // Disco sotto i piedi: verde/blu = squadra del giocatore, rosso/arancio = nemici (palette daltonici).
    private static void TeamRing(Transform root, int team)
    {
        Color c = team == 0 ? BestieSettings.FriendColor : BestieSettings.EnemyColor;
        GameObject ring = Part(root, PrimitiveType.Cylinder, "Team Ring", new Vector3(0f, -0.77f, 0f), new Vector3(1.7f, 0.015f, 1.7f), c, Vector3.zero);
        Glow(ring, c * 0.8f);
    }

    public static GameObject CreateHero(BestieCharacter def, string name, Vector3 pos, int team, int skin, bool isPlayer)
    {
        GameObject root = CreateModel(def, name, skin, pos);
        BestieActor a = root.AddComponent<BestieActor>();
        a.Def = def; a.Team = team; a.IsPlayer = isPlayer; a.HeroName = name;
        a.IsKing = def.Id == "re";
        a.MaxHealth = def.MaxHealth; a.Health = def.MaxHealth; a.Speed = def.Speed;
        TeamRing(root.transform, team);
        root.AddComponent<BestieV28CombatFeedback>();
        return root;
    }
}
