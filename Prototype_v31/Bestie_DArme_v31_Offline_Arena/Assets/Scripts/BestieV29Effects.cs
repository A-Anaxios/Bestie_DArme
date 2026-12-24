using UnityEngine;

// v29 - Effetti visivi leggeri (scintille d'impatto, anelli, tagli) con pool riusato: nessuna allocazione in gioco.
public class BestieV29Effects : MonoBehaviour
{
    public static BestieV29Effects Instance;

    private const int KindSpark = 0;
    private const int KindRing = 1;
    private const int KindSlash = 2;
    private const int KindCount = 3;
    private const int PoolSize = 14;
    private const int Total = KindCount * PoolSize;

    private readonly Transform[] tr = new Transform[Total];
    private readonly GameObject[] go = new GameObject[Total];
    private readonly Material[] mat = new Material[Total];
    private readonly bool[] hasEmission = new bool[Total];
    private readonly bool[] active = new bool[Total];
    private readonly float[] startTime = new float[Total];
    private readonly float[] duration = new float[Total];
    private readonly Vector3[] scaleFrom = new Vector3[Total];
    private readonly Vector3[] scaleTo = new Vector3[Total];
    private readonly int[] cursor = new int[KindCount];
    private int emissionId;

    private void Awake()
    {
        Instance = this;
        emissionId = Shader.PropertyToID("_EmissionColor");
        Shader shader = BestieV27Factory.FindLitShader();
        for (int k = 0; k < KindCount; k++)
        {
            PrimitiveType type = k == KindSpark ? PrimitiveType.Sphere : (k == KindRing ? PrimitiveType.Cylinder : PrimitiveType.Cube);
            for (int i = 0; i < PoolSize; i++)
            {
                int idx = k * PoolSize + i;
                GameObject o = GameObject.CreatePrimitive(type);
                o.name = "V29 Fx";
                Collider c = o.GetComponent<Collider>();
                if (c != null) DestroyImmediate(c);
                Renderer r = o.GetComponent<Renderer>();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                if (shader != null)
                {
                    Material m = new Material(shader);
                    hasEmission[idx] = m.HasProperty("_EmissionColor");
                    if (hasEmission[idx]) m.EnableKeyword("_EMISSION");
                    r.material = m;
                    mat[idx] = m;
                }
                o.transform.SetParent(transform, false);
                o.SetActive(false);
                tr[idx] = o.transform;
                go[idx] = o;
            }
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        for (int i = 0; i < Total; i++) if (mat[i] != null) Destroy(mat[i]);
    }

    private void Update()
    {
        float now = Time.time;
        for (int i = 0; i < Total; i++)
        {
            if (!active[i]) continue;
            float t = (now - startTime[i]) / duration[i];
            if (t >= 1f)
            {
                active[i] = false;
                go[i].SetActive(false);
                continue;
            }
            float ease = 1f - (1f - t) * (1f - t);
            tr[i].localScale = Vector3.LerpUnclamped(scaleFrom[i], scaleTo[i], ease);
        }
    }

    private void Play(int kind, Vector3 pos, Quaternion rot, Vector3 from, Vector3 to, float seconds, Color color)
    {
        int idx = kind * PoolSize + cursor[kind];
        cursor[kind] = (cursor[kind] + 1) % PoolSize;
        Transform t = tr[idx];
        if (t == null) return;
        t.SetPositionAndRotation(pos, rot);
        t.localScale = from;
        Material m = mat[idx];
        if (m != null)
        {
            m.color = color;
            if (hasEmission[idx]) m.SetColor(emissionId, color * 1.4f);
        }
        scaleFrom[idx] = from;
        scaleTo[idx] = to;
        startTime[idx] = Time.time;
        duration[idx] = Mathf.Max(0.03f, seconds);
        active[idx] = true;
        go[idx].SetActive(true);
    }

    private static bool SkipParticles
    {
        get
        {
            BestieSettings s = BestieSettings.Instance;
            return Instance == null || (s != null && !s.ParticlesOn);
        }
    }

    // Scintilla sferica che si espande (impatti, morte, schivata riuscita). Disattivata con "Effetti particellari" spento.
    public static void Spark(Vector3 pos, float fromScale, float toScale, float seconds, Color color)
    {
        if (SkipParticles) return;
        Instance.Play(KindSpark, pos, Quaternion.identity, Vector3.one * fromScale, Vector3.one * toScale, seconds, color);
    }

    // Disco piatto a terra che si espande (finale della combo, abilita', schivata).
    public static void Ring(Vector3 center, float fromDiameter, float toDiameter, float seconds, Color color)
    {
        if (Instance == null) return;
        Vector3 pos = new Vector3(center.x, 0.07f, center.z);
        Instance.Play(KindRing, pos, Quaternion.identity,
            new Vector3(fromDiameter, 0.03f, fromDiameter), new Vector3(toDiameter, 0.03f, toDiameter), seconds, color);
    }

    // Barra del colpo di arma, perpendicolare alla direzione dell'attacco.
    public static void Slash(Vector3 pos, float yawDegrees, Vector3 from, Vector3 to, float seconds, Color color)
    {
        if (SkipParticles) return;
        Instance.Play(KindSlash, pos, Quaternion.Euler(0f, yawDegrees, 0f), from, to, seconds, color);
    }
}
