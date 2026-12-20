using System.Collections;
using UnityEngine;

// v28 - Feedback di combattimento: barra della vita sopra ogni personaggio e flash rosso quando viene colpito.
// Le barre non hanno collider e non sono figlie del personaggio, quindi non interferiscono con attacchi e fisica.
[DisallowMultipleComponent]
public class BestieV28CombatFeedback : MonoBehaviour
{
    // Dimensioni in unita' di mondo. La camera e' ortografica (size 12.5, circa 43 px per unita' a 1080p):
    // con queste misure la barra e' alta circa 10 px in landscape e il riempimento circa 7 px.
    private const float BarWidth = 1.6f;
    private const float BarHeight = 0.24f;
    private const float BarDepth = 0.06f;
    private const float FillInset = 0.06f;
    private const float FillHeight = 0.16f;
    private const float FillDepth = 0.04f;
    private const float FillMaxWidth = BarWidth - FillInset * 2f;
    private const float BarOffsetY = 2.35f;

    private static readonly WaitForSeconds FlashWait = new WaitForSeconds(0.12f);
    private static readonly Color FlashColor = new Color(1f, 0.2f, 0.14f);

    private BestieActor actor;
    private Material bodyMat, backMat, fillMat;
    private Color originalColor = Color.white;
    private bool telegraphOn, flashing;
    private static readonly Color TelegraphColor = new Color(1f, 0.62f, 0.12f);
    private Transform barRoot, fill;
    private Camera cachedCamera;
    private Coroutine flashRoutine;
    private float lastHp = -1f;

    private void Awake()
    {
        actor = GetComponent<BestieActor>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.gameObject.name == "Body")
            {
                bodyMat = r.material;
                originalColor = bodyMat.color;
                break;
            }
        }
        CreateBar();
    }

    private void LateUpdate()
    {
        if (actor == null) return;

        // Personaggio sconfitto: nasconde subito la barra (il corpo resta visibile per 0.8 s prima di sparire).
        if (actor.Health <= 0f)
        {
            if (barRoot != null && barRoot.gameObject.activeSelf) barRoot.gameObject.SetActive(false);
            return;
        }

        // La camera di gioco non ha il tag MainCamera: Camera.main sarebbe null, quindi si cerca la prima camera.
        if (cachedCamera == null)
        {
            cachedCamera = Camera.main;
            if (cachedCamera == null) cachedCamera = FindObjectOfType<Camera>();
        }

        if (barRoot != null)
        {
            barRoot.position = transform.position + Vector3.up * BarOffsetY;
            // Con camera ortografica la barra si allinea alla rotazione della camera: sempre frontale e leggibile.
            if (cachedCamera != null) barRoot.rotation = cachedCamera.transform.rotation;
        }

        if (fill != null)
        {
            float hp = actor.MaxHealth > 0f ? Mathf.Clamp01(actor.Health / actor.MaxHealth) : 0f;
            if (Mathf.Abs(hp - lastHp) > 0.0001f)
            {
                lastHp = hp;
                float width = Mathf.Max(0.001f, FillMaxWidth * hp);
                // Si modifica solo la larghezza: altezza e spessore restano quelli della barra.
                fill.localScale = new Vector3(width, FillHeight, FillDepth);
                fill.localPosition = new Vector3(-0.5f * (FillMaxWidth - width), 0f, -BarDepth * 0.5f);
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

    // v29 - segnale di attacco imminente: il corpo del bot diventa arancione durante la preparazione.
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
        barRoot = new GameObject("V28 Health Bar").transform;
        barRoot.position = transform.position + Vector3.up * BarOffsetY;

        GameObject bg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bg.name = "Health Bar Background";
        bg.transform.SetParent(barRoot, false);
        bg.transform.localScale = new Vector3(BarWidth, BarHeight, BarDepth);
        PrepareBarObject(bg);

        GameObject fg = GameObject.CreatePrimitive(PrimitiveType.Cube);
        fg.name = "Health Bar Fill";
        fg.transform.SetParent(barRoot, false);
        fg.transform.localScale = new Vector3(FillMaxWidth, FillHeight, FillDepth);
        fg.transform.localPosition = new Vector3(0f, 0f, -BarDepth * 0.5f);
        PrepareBarObject(fg);
        fill = fg.transform;

        Shader shader = BestieV27Factory.FindLitShader();
        if (shader == null) return;

        backMat = new Material(shader);
        backMat.color = new Color(0.035f, 0.025f, 0.025f);
        bg.GetComponent<Renderer>().material = backMat;

        Color fillColor = actor != null && actor.IsPlayer
            ? new Color(0.25f, 0.82f, 0.36f)
            : new Color(0.86f, 0.24f, 0.20f);
        fillMat = new Material(shader);
        fillMat.color = fillColor;
        // Emissione: il colore resta vivido e leggibile indipendentemente dall'illuminazione della scena.
        if (fillMat.HasProperty("_EmissionColor"))
        {
            fillMat.EnableKeyword("_EMISSION");
            fillMat.SetColor("_EmissionColor", fillColor * 0.8f);
        }
        fg.GetComponent<Renderer>().material = fillMat;
    }

    // Nessun collider (non interferisce con OverlapSphere e attacchi) e nessuna ombra (meno lavoro su Android).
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
