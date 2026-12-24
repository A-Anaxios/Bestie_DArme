using UnityEngine;

// AbilityIndicatorRenderer: disegna sul terreno portata, direzione, area, cono e avanzamento del cast.
// Rosso = non ancora pronta o bersaglio non valido, VERDE = pronta: si puo' rilasciare.
// Usa lo shader "Sprites/Default" (sempre incluso nella build, supporta la trasparenza) e mesh generate da codice.
public class BestieAbilityIndicator : MonoBehaviour
{
    private static readonly Color Red = new Color(1f, 0.15f, 0.12f);
    private static readonly Color Green = new Color(0.2f, 1f, 0.3f);

    public static Color ColorFor(bool ready, bool valid) { return (ready && valid) ? Green : Red; }

    public bool Visible { get; private set; }
    public Vector3 LabelPoint { get; private set; }

    private Material mat;
    private MaterialPropertyBlock mpb;
    private int colorId;
    private GameObject root;
    private MeshRenderer circleFill, circleProg, coneFill, coneProg, beamFill, beamProg;
    private Mesh coneFillMesh, coneProgMesh;
    private LineRenderer rangeRing, areaRing, aimLine;
    private float builtAngle = -1f;

    private static Mesh CircleMesh(int seg)
    {
        Vector3[] v = new Vector3[seg + 1];
        int[] t = new int[seg * 3];
        for (int i = 0; i < seg; i++)
        {
            float a = i * Mathf.PI * 2f / seg;
            v[i + 1] = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            t[i * 3] = 0; t[i * 3 + 1] = i + 1; t[i * 3 + 2] = (i + 1) % seg + 1;
        }
        Mesh m = new Mesh();
        m.vertices = v; m.triangles = t; m.RecalculateBounds();
        return m;
    }

    private static Mesh QuadMesh()
    {
        Mesh m = new Mesh();
        m.vertices = new[] { new Vector3(-0.5f, 0f, 0f), new Vector3(0.5f, 0f, 0f), new Vector3(0.5f, 0f, 1f), new Vector3(-0.5f, 0f, 1f) };
        m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        m.RecalculateBounds();
        return m;
    }

    private static void FillCone(Mesh m, float angleDeg)
    {
        const int seg = 24;
        Vector3[] v = new Vector3[seg + 2];
        int[] t = new int[seg * 3];
        float half = angleDeg * 0.5f * Mathf.Deg2Rad;
        for (int i = 0; i <= seg; i++)
        {
            float a = -half + i * (half * 2f) / seg;
            v[i + 1] = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
        }
        for (int i = 0; i < seg; i++) { t[i * 3] = 0; t[i * 3 + 1] = i + 1; t[i * 3 + 2] = i + 2; }
        m.Clear();
        m.vertices = v; m.triangles = t; m.RecalculateBounds();
    }

    private MeshRenderer MakeShape(string name, Mesh mesh)
    {
        GameObject o = new GameObject(name);
        o.transform.SetParent(root.transform, false);
        o.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer r = o.AddComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        o.SetActive(false);
        return r;
    }

    private LineRenderer MakeRing(string name)
    {
        GameObject o = new GameObject(name);
        o.transform.SetParent(root.transform, false);
        LineRenderer lr = o.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.positionCount = 48;
        for (int i = 0; i < 48; i++)
        {
            float a = i * Mathf.PI * 2f / 48f;
            lr.SetPosition(i, new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)));
        }
        lr.sharedMaterial = mat;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lr.receiveShadows = false;
        o.SetActive(false);
        return lr;
    }

    private void Awake()
    {
        Shader sh = Shader.Find("Sprites/Default");
        if (sh == null) sh = BestieV27Factory.FindLitShader();
        mat = new Material(sh);
        mpb = new MaterialPropertyBlock();
        colorId = Shader.PropertyToID("_Color");
        root = new GameObject("Ability Indicator Shapes");
        root.transform.SetParent(transform, false);

        Mesh circle = CircleMesh(48);
        circleFill = MakeShape("Circle Fill", circle);
        circleProg = MakeShape("Circle Progress", circle);
        coneFillMesh = new Mesh(); coneProgMesh = new Mesh();
        coneFill = MakeShape("Cone Fill", coneFillMesh);
        coneProg = MakeShape("Cone Progress", coneProgMesh);
        Mesh quad = QuadMesh();
        beamFill = MakeShape("Beam Fill", quad);
        beamProg = MakeShape("Beam Progress", quad);
        rangeRing = MakeRing("Range Ring");
        areaRing = MakeRing("Area Ring");
        aimLine = MakeRing("Aim Line");
        aimLine.loop = false;
        aimLine.positionCount = 2;
        root.SetActive(false);
    }

    private void OnDestroy()
    {
        if (mat != null) Destroy(mat);
        if (coneFillMesh != null) Destroy(coneFillMesh);
        if (coneProgMesh != null) Destroy(coneProgMesh);
    }

    private void SetColor(MeshRenderer r, Color c)
    {
        mpb.SetColor(colorId, c);
        r.SetPropertyBlock(mpb);
    }

    private static void SetRing(LineRenderer lr, Vector3 center, float radius, float width, Color c)
    {
        lr.gameObject.SetActive(true);
        lr.transform.position = center;
        lr.transform.localScale = new Vector3(radius, 1f, radius);
        lr.widthMultiplier = width;
        lr.startColor = c; lr.endColor = c;
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
        Visible = false;
    }

    // progress: 0..1 del cast. ready = cast completato. valid = bersaglio utilizzabile (in portata).
    public void Show(BestieAbility ab, Vector3 origin, BestieAim aim, float progress, bool ready, bool valid)
    {
        if (root == null) return;
        root.SetActive(true);
        Visible = true;
        circleFill.gameObject.SetActive(false); circleProg.gameObject.SetActive(false);
        coneFill.gameObject.SetActive(false); coneProg.gameObject.SetActive(false);
        beamFill.gameObject.SetActive(false); beamProg.gameObject.SetActive(false);
        areaRing.gameObject.SetActive(false); aimLine.gameObject.SetActive(false); rangeRing.gameObject.SetActive(false);

        Color c = ColorFor(ready, valid);
        Color fill = new Color(c.r, c.g, c.b, 0.26f);
        Color prog = new Color(c.r, c.g, c.b, 0.62f);
        float y = 0.1f;
        Vector3 o = new Vector3(origin.x, y, origin.z);
        Quaternion rot = aim.HasDirection ? Quaternion.LookRotation(aim.Direction, Vector3.up) : Quaternion.identity;
        float p = Mathf.Clamp01(progress);
        LabelPoint = new Vector3(aim.Point.x, 0.1f, aim.Point.z);

        // Anello della portata massima attorno al personaggio (distanza massima raggiungibile).
        if (ab.Targeting != BestieTargeting.Self && ab.Range > 0f)
            SetRing(rangeRing, o, ab.Range, 0.07f, new Color(1f, 1f, 1f, 0.4f));

        switch (ab.IndicatorType)
        {
            case BestieIndicatorType.Line:
            {
                float width = Mathf.Max(0.5f, ab.Radius);
                beamFill.gameObject.SetActive(true); beamProg.gameObject.SetActive(true);
                beamFill.transform.SetPositionAndRotation(o, rot);
                beamFill.transform.localScale = new Vector3(width, 1f, ab.Range);
                beamProg.transform.SetPositionAndRotation(o + Vector3.up * 0.01f, rot);
                beamProg.transform.localScale = new Vector3(width * 0.8f, 1f, Mathf.Max(0.05f, ab.Range * p));
                SetColor(beamFill, fill); SetColor(beamProg, prog);
                break;
            }
            case BestieIndicatorType.Cone:
            {
                if (!Mathf.Approximately(builtAngle, ab.ConeAngle))
                {
                    FillCone(coneFillMesh, ab.ConeAngle);
                    FillCone(coneProgMesh, ab.ConeAngle);
                    builtAngle = ab.ConeAngle;
                }
                coneFill.gameObject.SetActive(true); coneProg.gameObject.SetActive(true);
                coneFill.transform.SetPositionAndRotation(o, rot);
                coneFill.transform.localScale = new Vector3(ab.Range, 1f, ab.Range);
                coneProg.transform.SetPositionAndRotation(o + Vector3.up * 0.01f, rot);
                coneProg.transform.localScale = new Vector3(ab.Range * Mathf.Max(0.05f, p), 1f, ab.Range * Mathf.Max(0.05f, p));
                SetColor(coneFill, fill); SetColor(coneProg, prog);
                break;
            }
            default:
            {
                bool ground = ab.Targeting == BestieTargeting.Ground;
                Vector3 center = ground ? new Vector3(aim.Point.x, y, aim.Point.z) : o;
                float radius = ab.Radius > 0f ? ab.Radius : 1.4f;
                circleFill.gameObject.SetActive(true); circleProg.gameObject.SetActive(true);
                circleFill.transform.SetPositionAndRotation(center, Quaternion.identity);
                circleFill.transform.localScale = new Vector3(radius, 1f, radius);
                circleProg.transform.SetPositionAndRotation(center + Vector3.up * 0.01f, Quaternion.identity);
                float pr = radius * Mathf.Max(0.05f, p);
                circleProg.transform.localScale = new Vector3(pr, 1f, pr);
                SetColor(circleFill, fill); SetColor(circleProg, prog);
                SetRing(areaRing, center, radius, 0.1f, c);
                if (ground)
                {
                    aimLine.gameObject.SetActive(true);
                    aimLine.transform.position = Vector3.zero;
                    aimLine.transform.localScale = Vector3.one;
                    aimLine.widthMultiplier = 0.1f;
                    aimLine.startColor = c; aimLine.endColor = c;
                    aimLine.SetPosition(0, o);
                    aimLine.SetPosition(1, center);
                }
                break;
            }
        }
    }
}
