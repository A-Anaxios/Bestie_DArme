using System.Collections;
using UnityEngine;

// Barra della vita sopra ogni combattente (senza collider), flash rosso al colpo e tinta arancione durante il
// segnale d'attacco dei bot. Colori della squadra dalla palette daltonici; barre dei nemici disattivabili.
[DisallowMultipleComponent]
public class BestieV28CombatFeedback : MonoBehaviour
{
    private const float BarDepth = 0.06f;
    private const float FillInset = 0.06f;
    private const float FillDepth = 0.04f;

    private static readonly WaitForSeconds FlashWait = new WaitForSeconds(0.12f);
    private static readonly Color FlashColor = new Color(1f, 0.2f, 0.14f);
    private static readonly Color TelegraphColor = new Color(1f, 0.62f, 0.12f);

    private BestieActor actor;
    private Material bodyMat, backMat, fillMat;
    private Color originalColor = Color.white;
    private bool telegraphOn, flashing;
    private Transform barRoot, fill;
    private Camera cachedCamera;
    private Coroutine flashRoutine;
    private float lastHp = -1f;
    private float barWidth, barHeight, fillMaxWidth, fillHeight, barOffsetY;

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        Renderer first = null;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (first == null) first = r;
            if (r.gameObject.name == "Body") { first = r; break; }
        }
        if (first != null)
        {
            bodyMat = first.material;
            originalColor = bodyMat.color;
        }
        CreateBar();
    }

    private void LateUpdate()
    {
        if (actor == null) return;
        if (actor.Health <= 0f)
        {
            if (barRoot != null && barRoot.gameObject.activeSelf) barRoot.gameObject.SetActive(false);
            return;
        }

        BestieSettings st = BestieSettings.Instance;
        bool show = actor.Team == 0 || st == null || st.EnemyBars;
        if (barRoot != null && barRoot.gameObject.activeSelf != show) barRoot.gameObject.SetActive(show);

        if (cachedCamera == null)
        {
            cachedCamera = Camera.main;
            if (cachedCamera == null) cachedCamera = FindObjectOfType<Camera>();
        }
        if (barRoot != null)
        {
            barRoot.position = transform.position + Vector3.up * barOffsetY;
            if (cachedCamera != null) barRoot.rotation = cachedCamera.transform.rotation;
        }
        if (fill != null)
        {
            float hp = actor.MaxHealth > 0f ? Mathf.Clamp01(actor.Health / actor.MaxHealth) : 0f;
            if (Mathf.Abs(hp - lastHp) > 0.0001f)
            {
                lastHp = hp;
                float width = Mathf.Max(0.001f, fillMaxWidth * hp);
                fill.localScale = new Vector3(width, fillHeight, FillDepth);
                fill.localPosition = new Vector3(-0.5f * (fillMaxWidth - width), 0f, -BarDepth * 0.5f);
            }
        }
    }

    public void OnDamaged()
    {
        if (bodyMat == null || !isActiveAndEnabled) return;
        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        flashing = true;
        bodyMat.color = FlashColor;
        yield return FlashWait;
        flashing = false;
        ApplyBaseColor();
        flashRoutine = null;
    }

    // Segnale di attacco imminente: il corpo del bot diventa arancione durante la preparazione.
    public void SetTelegraph(bool on)
    {
        telegraphOn = on;
        if (!flashing) ApplyBaseColor();
    }

    private void ApplyBaseColor()
    {
        if (bodyMat != null) bodyMat.color = telegraphOn ? TelegraphColor : originalColor;
    }

    private void CreateBar()
    {
        bool king = actor != null && actor.IsKing;
        float k = king ? 1.8f : 1f;
        barWidth = 1.6f * k;
        barHeight = 0.24f * k;
        fillMaxWidth = barWidth - FillInset * 2f;
        fillHeight = 0.16f * k;
        barOffsetY = king ? 3.8f : 2.35f;

        barRoot = new GameObject("Health Bar").transform;
        barRoot.position = transform.position + Vector3.up * barOffsetY;

        GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bg.name = "Health Bar Background";
        bg.transform.SetParent(barRoot, false);
        bg.transform.localScale = new Vector3(barWidth, barHeight, BarDepth);
        PrepareBarObject(bg);

        GameObject fg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fg.name = "Health Bar Fill";
        fg.transform.SetParent(barRoot, false);
        fg.transform.localScale = new Vector3(fillMaxWidth, fillHeight, FillDepth);
        fg.transform.localPosition = new Vector3(0f, 0f, -BarDepth * 0.5f);
        PrepareBarObject(fg);
        fill = fg.transform;

        Shader shader = BestieV27Factory.FindLitShader();
        if (shader == null) return;

        backMat = new Material(shader);
        backMat.color = new Color(0.035f, 0.025f, 0.025f);
        bg.GetComponent<Renderer>().material = backMat;

        Color fillColor = (actor != null && actor.Team == 0) ? BestieSettings.FriendColor : BestieSettings.EnemyColor;
        fillMat = new Material(shader);
        fillMat.color = fillColor;
        if (fillMat.HasProperty("_EmissionColor"))
        {
            fillMat.EnableKeyword("_EMISSION");
            fillMat.SetColor("_EmissionColor", fillColor * 0.8f);
        }
        fg.GetComponent<Renderer>().material = fillMat;
    }

    private static void PrepareBarObject(GameObject obj)
    {
        Collider c = obj.GetComponent<Collider>();
        if (c != null) DestroyImmediate(c);
        Renderer r = obj.GetComponent<Renderer>();
        if (r != null)
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }
    }

    private void OnDestroy()
    {
        if (bodyMat != null) Destroy(bodyMat);
        if (backMat != null) Destroy(backMat);
        if (fillMat != null) Destroy(fillMat);
        if (barRoot != null) Destroy(barRoot.gameObject);
    }
}
