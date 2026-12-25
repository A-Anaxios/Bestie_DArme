using UnityEngine;

// Sfondo 3D del menu: cortile di una fortezza di notte (pietra, torce, nebbia) e piedistallo con l'anteprima del
// personaggio, che ruota da solo oppure si trascina con il dito. Il modello e' quello provvisorio del gioco.
public class BestieMenuBackdrop : MonoBehaviour
{
    public bool PreviewVisible = true;
    public float PreviewAnchor { set { targetAnchor = value; } }

    private Camera cam;
    private Transform previewRoot, hero;
    private BestieCharacter shownDef;
    private int shownSkin = -1;
    private string shownWeapon;
    private float yaw = 160f, dragIdle, currentX, targetAnchor = 0.27f;
    private const float CamDistance = 9f;

    private static GameObject Make(Transform parent, PrimitiveType type, string name, Vector3 pos, Vector3 scale, Color color, bool stone, Vector3 euler)
    {
        GameObject o = GameObject.CreatePrimitive(type);
        o.name = name;
        Collider c = o.GetComponent<Collider>();
        if (c != null) Destroy(c);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = pos;
        o.transform.localScale = scale;
        o.transform.localEulerAngles = euler;
        BestieV27Factory.Paint(o, color);
        if (stone)
        {
            Renderer r = o.GetComponent<Renderer>();
            r.material.mainTexture = BestieProcTex.Stone();
            r.material.mainTextureScale = new Vector2(Mathf.Max(1f, scale.x / 3f), Mathf.Max(1f, Mathf.Max(scale.y, scale.z) / 3f));
        }
        return o;
    }

    private void Awake()
    {
        RenderSettings.ambientLight = new Color(0.30f, 0.28f, 0.33f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = new Color(0.09f, 0.09f, 0.13f);
        RenderSettings.fogDensity = 0.035f;

        GameObject camGo = new GameObject("Menu Camera");
        camGo.tag = "MainCamera";
        cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 32f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.08f);
        camGo.AddComponent<AudioListener>();
        camGo.transform.position = new Vector3(0f, 2.6f, -CamDistance);
        camGo.transform.LookAt(new Vector3(0f, 1.5f, 0f));

        Light moon = new GameObject("Moon").AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.color = new Color(0.6f, 0.65f, 0.9f);
        moon.intensity = 0.55f;
        moon.transform.rotation = Quaternion.Euler(40f, -30f, 0f);

        Transform root = new GameObject("Backdrop").transform;
        Color stone = new Color(0.55f, 0.55f, 0.6f);
        Make(root, PrimitiveType.Cube, "Floor", new Vector3(0f, -0.5f, 2f), new Vector3(34f, 1f, 30f), stone, true, Vector3.zero);
        Make(root, PrimitiveType.Cube, "Back Wall", new Vector3(0f, 4f, 8f), new Vector3(34f, 9f, 1.2f), new Color(0.45f, 0.45f, 0.5f), true, Vector3.zero);
        for (int i = -7; i <= 7; i++)
            Make(root, PrimitiveType.Cube, "Merlon", new Vector3(i * 2.2f, 9.3f, 8f), new Vector3(1.2f, 1.1f, 1.2f), new Color(0.42f, 0.42f, 0.47f), true, Vector3.zero);
        for (int s = -1; s <= 1; s += 2)
        {
            Make(root, PrimitiveType.Cylinder, "Tower", new Vector3(9.5f * s, 5.5f, 7f), new Vector3(3.2f, 5.5f, 3.2f), new Color(0.40f, 0.40f, 0.45f), true, Vector3.zero);
            Make(root, PrimitiveType.Cube, "Tower Top", new Vector3(9.5f * s, 11.2f, 7f), new Vector3(4f, 0.6f, 4f), new Color(0.3f, 0.3f, 0.34f), true, Vector3.zero);
            Make(root, PrimitiveType.Cube, "Side Wall", new Vector3(13f * s, 3f, 0f), new Vector3(1.2f, 7f, 22f), new Color(0.45f, 0.45f, 0.5f), true, Vector3.zero);
        }
        Make(root, PrimitiveType.Cube, "Gate", new Vector3(0f, 2.3f, 7.3f), new Vector3(3.4f, 4.6f, 0.3f), new Color(0.06f, 0.04f, 0.04f), false, Vector3.zero);
        Make(root, PrimitiveType.Cube, "Gate Frame", new Vector3(0f, 4.8f, 7.2f), new Vector3(4.2f, 0.4f, 0.4f), BestieUiKit.GoldDark, false, Vector3.zero);
        for (int i = -2; i <= 2; i++)
            if (i != 0) Make(root, PrimitiveType.Cube, "Banner", new Vector3(i * 3.6f, 4.5f, 7.2f), new Vector3(1.2f, 3.4f, 0.1f), BestieUiKit.Bordeaux, false, Vector3.zero);

        Color flame = new Color(1f, 0.38f, 0.1f);
        BestieArenaBuilder.Torch(root, new Vector3(-4f, 0f, 6f), flame, 8f, 2.4f);
        BestieArenaBuilder.Torch(root, new Vector3(4f, 0f, 6f), flame, 8f, 2.4f);
        BestieArenaBuilder.Torch(root, new Vector3(-8f, 0f, 2.5f), flame, 8f, 2.4f);
        BestieArenaBuilder.Torch(root, new Vector3(8f, 0f, 2.5f), flame, 8f, 2.4f);

        previewRoot = new GameObject("Preview").transform;
        previewRoot.position = new Vector3(0f, 0.2f, 0f);
        Make(previewRoot, PrimitiveType.Cylinder, "Dais", new Vector3(0f, -0.1f, 0f), new Vector3(3f, 0.1f, 3f), new Color(0.4f, 0.4f, 0.45f), true, Vector3.zero);
        GameObject ring = Make(previewRoot, PrimitiveType.Cylinder, "Dais Ring", new Vector3(0f, 0.01f, 0f), new Vector3(2.6f, 0.02f, 2.6f), BestieUiKit.Gold, false, Vector3.zero);
        Material rm = ring.GetComponent<Renderer>().material;
        if (rm.HasProperty("_EmissionColor")) { rm.EnableKeyword("_EMISSION"); rm.SetColor("_EmissionColor", BestieUiKit.GoldDark); }
        Light warm = new GameObject("Hero Light").AddComponent<Light>();
        warm.transform.SetParent(previewRoot, false);
        warm.transform.localPosition = new Vector3(0f, 3.2f, -3f);
        warm.type = LightType.Point;
        warm.color = new Color(1f, 0.75f, 0.5f);
        warm.intensity = 1.6f;
        warm.range = 9f;
    }

    public void SetPreview(BestieCharacter def, int skin, string weaponId = null)
    {
        if (def == shownDef && skin == shownSkin && weaponId == shownWeapon && hero != null) return;
        shownDef = def;
        shownSkin = skin;
        shownWeapon = weaponId;
        if (hero != null) Destroy(hero.gameObject);
        GameObject m = BestieCharacterFactory.CreateModel(def, "Preview Hero", skin, Vector3.zero, weaponId);
        hero = m.transform;
        hero.SetParent(previewRoot, false);
        hero.localPosition = new Vector3(0f, 0.8f, 0f);
        hero.localScale = Vector3.one * 1.3f;
    }

    public void AddYaw(float degrees)
    {
        yaw += degrees;
        dragIdle = 2f;
    }

    private void Update()
    {
        if (previewRoot == null || cam == null) return;
        previewRoot.gameObject.SetActive(PreviewVisible);
        float halfW = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * CamDistance * cam.aspect;
        float targetX = (targetAnchor - 0.5f) * 2f * halfW;
        currentX = Mathf.Lerp(currentX, targetX, Time.deltaTime * 6f);
        previewRoot.position = new Vector3(currentX, 0.2f, 0f);
        if (dragIdle > 0f) dragIdle -= Time.deltaTime; else yaw += 18f * Time.deltaTime;
        if (hero != null) hero.localRotation = Quaternion.Euler(0f, yaw, 0f);

        Transform ct = cam.transform;
        ct.position = new Vector3(Mathf.Sin(Time.time * 0.15f) * 0.6f, 2.6f + Mathf.Sin(Time.time * 0.2f) * 0.08f, -CamDistance);
        ct.LookAt(new Vector3(0f, 1.5f, 0f));
    }
}
