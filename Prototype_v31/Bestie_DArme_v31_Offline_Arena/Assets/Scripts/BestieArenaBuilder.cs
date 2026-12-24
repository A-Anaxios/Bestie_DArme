using UnityEngine;

// Texture procedurali (nessun asset esterno): lastricato di pietra.
public static class BestieProcTex
{
    private static Texture2D stone;

    public static Texture2D Stone()
    {
        if (stone != null) return stone;
        const int n = 128;
        stone = new Texture2D(n, n, TextureFormat.RGB24, true);
        stone.wrapMode = TextureWrapMode.Repeat;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            int row = y / 32;
            for (int x = 0; x < n; x++)
            {
                int xo = (x + (row % 2) * 32) % n;
                bool mortar = (y % 32) < 2 || (xo % 64) < 2;
                float v = 0.62f + 0.32f * Mathf.PerlinNoise(x * 0.12f + row * 7f, y * 0.12f);
                if (mortar) v = 0.32f;
                px[y * n + x] = new Color(v, v, v);
            }
        }
        stone.SetPixels(px);
        stone.Apply();
        return stone;
    }
}

// Lampeggio caldo delle torce (disattivato se gli effetti particellari sono spenti).
public class BestieTorchFlicker : MonoBehaviour
{
    private Light lamp;
    private float baseIntensity, seed;
    private void Awake() { lamp = GetComponent<Light>(); baseIntensity = lamp.intensity; seed = Random.value * 50f; }
    private void Update()
    {
        BestieSettings s = BestieSettings.Instance;
        if (s != null && !s.ParticlesOn) { lamp.intensity = baseIntensity; return; }
        lamp.intensity = baseIntensity * (0.8f + 0.4f * Mathf.PerlinNoise(Time.time * 5f + seed, seed));
    }
}

// Costruisce arena e atmosfera di una mappa (luci, nebbia, pavimento, mura, torce, ostacoli).
public static class BestieArenaBuilder
{
    private static GameObject Block(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color, bool stone, Vector3 euler)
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
        if (stone)
        {
            Renderer r = o.GetComponent<Renderer>();
            if (r != null)
            {
                r.material.mainTexture = BestieProcTex.Stone();
                r.material.mainTextureScale = new Vector2(Mathf.Max(1f, Mathf.Max(scale.x, scale.z) / 3f), Mathf.Max(1f, scale.y > 2f ? scale.y / 3f : Mathf.Min(scale.x, scale.z) / 3f));
            }
        }
        return o;
    }

    private static void Glow(GameObject o, Color c)
    {
        Renderer r = o.GetComponent<Renderer>();
        if (r == null) return;
        Material m = r.material;
        if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", c); }
    }

    public static void Torch(Transform parent, Vector3 pos, Color flame, float range, float intensity)
    {
        Block(parent, PrimitiveType.Cube, "Torch Pole", pos + Vector3.up * 1.3f, new Vector3(0.45f, 2.6f, 0.45f), new Color(0.32f, 0.2f, 0.12f), false, Vector3.zero);
        GameObject f = Block(parent, PrimitiveType.Sphere, "Torch Flame", pos + Vector3.up * 2.8f, Vector3.one * 0.45f, flame, false, Vector3.zero);
        Glow(f, flame * 2f);
        Light l = f.AddComponent<Light>();
        l.type = LightType.Point; l.range = range; l.intensity = intensity; l.color = flame;
        f.AddComponent<BestieTorchFlicker>();
    }

    public static Transform Build(BestieMap map)
    {
        Transform root = new GameObject("Arena").transform;
        BestieSettings st = BestieSettings.Instance;

        RenderSettings.ambientLight = map.Ambient;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = map.Fog;
        RenderSettings.fogDensity = map.FogDensity;

        Light sun = new GameObject("Moonlight").AddComponent<Light>();
        sun.transform.SetParent(root, false);
        sun.type = LightType.Directional;
        sun.intensity = map.LightIntensity;
        sun.color = map.LightColor;
        sun.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        sun.shadows = (st != null && st.ShadowsOn) ? LightShadows.Hard : LightShadows.None;

        float fx = map.HalfX + 1.5f, fz = map.HalfZ + 1.5f;
        Block(root, PrimitiveType.Cube, "Floor", new Vector3(0f, -0.5f, 0f), new Vector3(fx * 2f, 1f, fz * 2f), map.Floor * 1.6f, true, Vector3.zero);
        Block(root, PrimitiveType.Cube, "North Wall", new Vector3(0f, 1.2f, fz), new Vector3(fx * 2f, 3.4f, 0.8f), map.Wall * 1.6f, true, Vector3.zero);
        Block(root, PrimitiveType.Cube, "South Wall", new Vector3(0f, 1.2f, -fz), new Vector3(fx * 2f, 3.4f, 0.8f), map.Wall * 1.6f, true, Vector3.zero);
        Block(root, PrimitiveType.Cube, "East Wall", new Vector3(fx, 1.2f, 0f), new Vector3(0.8f, 3.4f, fz * 2f), map.Wall * 1.6f, true, Vector3.zero);
        Block(root, PrimitiveType.Cube, "West Wall", new Vector3(-fx, 1.2f, 0f), new Vector3(0.8f, 3.4f, fz * 2f), map.Wall * 1.6f, true, Vector3.zero);

        for (int i = -1; i <= 1; i++)
            Block(root, PrimitiveType.Cube, "Banner", new Vector3(i * 4f, 1.6f, fz - 0.5f), new Vector3(1.2f, 2.4f, 0.1f), new Color(0.45f, 0.08f, 0.12f), false, Vector3.zero);

        Color flame = map.Id == "ghiaccio" ? new Color(0.7f, 0.85f, 1f) : new Color(1f, 0.38f, 0.1f);
        float tx = map.HalfX - 0.5f, tz = map.HalfZ - 0.5f;
        Torch(root, new Vector3(-tx, 0f, -tz), flame, 7f, 2.1f);
        Torch(root, new Vector3(tx, 0f, -tz), flame, 7f, 2.1f);
        Torch(root, new Vector3(-tx, 0f, tz), flame, 7f, 2.1f);
        Torch(root, new Vector3(tx, 0f, tz), flame, 7f, 2.1f);

        Vector4[] obs = map.Obstacles;
        for (int i = 0; i < obs.Length; i++)
        {
            float x = obs[i].x, z = obs[i].y;
            int kind = Mathf.RoundToInt(obs[i].w);
            if (kind == 0)
                Block(root, PrimitiveType.Cube, "Cover", new Vector3(x, 0.35f, z), new Vector3(2.2f, 1.7f, 1.2f), new Color(0.28f, 0.27f, 0.25f), true, Vector3.zero);
            else if (kind == 1)
            {
                Block(root, PrimitiveType.Cylinder, "Trunk", new Vector3(x, 1.6f, z), new Vector3(0.7f, 1.6f, 0.7f), new Color(0.25f, 0.16f, 0.09f), false, Vector3.zero);
                Block(root, PrimitiveType.Sphere, "Foliage", new Vector3(x, 3.6f, z), new Vector3(3.0f, 2.6f, 3.0f), new Color(0.08f, 0.25f, 0.10f), false, Vector3.zero);
                Block(root, PrimitiveType.Sphere, "Foliage Top", new Vector3(x, 4.8f, z), new Vector3(1.8f, 1.6f, 1.8f), new Color(0.10f, 0.30f, 0.12f), false, Vector3.zero);
            }
            else if (kind == 2)
            {
                Block(root, PrimitiveType.Cylinder, "Pillar", new Vector3(x, 2.2f, z), new Vector3(1.6f, 2.2f, 1.6f), new Color(0.30f, 0.29f, 0.32f), true, Vector3.zero);
                Block(root, PrimitiveType.Cube, "Pillar Cap", new Vector3(x, 4.5f, z), new Vector3(2.1f, 0.4f, 2.1f), new Color(0.24f, 0.23f, 0.26f), true, Vector3.zero);
            }
            else
            {
                GameObject c1 = Block(root, PrimitiveType.Cube, "Crystal", new Vector3(x, 1.6f, z), new Vector3(1.2f, 3.2f, 1.2f), new Color(0.55f, 0.85f, 1f), false, new Vector3(0f, 45f, 0f));
                Glow(c1, new Color(0.3f, 0.6f, 0.8f));
                GameObject c2 = Block(root, PrimitiveType.Cube, "Crystal Small", new Vector3(x + 0.7f, 0.9f, z - 0.4f), new Vector3(0.6f, 1.8f, 0.6f), new Color(0.6f, 0.9f, 1f), false, new Vector3(10f, 20f, 15f));
                Glow(c2, new Color(0.3f, 0.6f, 0.8f));
            }
        }
        return root;
    }

    public static void Throne(Transform parent, Vector3 kingPos)
    {
        Vector3 b = new Vector3(kingPos.x, 0f, kingPos.z);
        Color stone = new Color(0.32f, 0.30f, 0.34f), gold = new Color(0.9f, 0.72f, 0.25f), red = new Color(0.45f, 0.06f, 0.10f);
        Block(parent, PrimitiveType.Cube, "Throne Dais", b + new Vector3(0f, 0.15f, 0f), new Vector3(3.2f, 0.3f, 2.8f), stone, true, Vector3.zero);
        Block(parent, PrimitiveType.Cube, "Throne Back", b + new Vector3(0f, 1.6f, -1.0f), new Vector3(2.0f, 2.8f, 0.4f), red, false, Vector3.zero);
        Block(parent, PrimitiveType.Cube, "Throne Back Top", b + new Vector3(0f, 3.1f, -1.0f), new Vector3(2.2f, 0.3f, 0.5f), gold, false, Vector3.zero);
        Block(parent, PrimitiveType.Cube, "Throne Arm L", b + new Vector3(-1.0f, 0.7f, -0.3f), new Vector3(0.3f, 0.8f, 1.2f), gold, false, Vector3.zero);
        Block(parent, PrimitiveType.Cube, "Throne Arm R", b + new Vector3(1.0f, 0.7f, -0.3f), new Vector3(0.3f, 0.8f, 1.2f), gold, false, Vector3.zero);
    }
}
