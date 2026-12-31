using UnityEngine;

// Numeri dei danni che salgono sopra i combattenti (opzione "Numeri dei danni"). Pool fisso, stringhe in cache.
public class BestieDamageNumbers : MonoBehaviour
{
    public static BestieDamageNumbers Instance;
    private const int Max = 14;

    private readonly Vector3[] pos = new Vector3[Max];
    private readonly string[] text = new string[Max];
    private readonly float[] born = new float[Max];
    private readonly bool[] onFriend = new bool[Max];
    private string[] cache;
    private int next;
    private GUIStyle style;
    private Camera cam;

    private void Awake()
    {
        Instance = this;
        cache = new string[301];
        for (int i = 0; i < cache.Length; i++) cache[i] = i.ToString();
        for (int i = 0; i < Max; i++) born[i] = -10f;
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public static void Show(Vector3 worldPos, float amount, bool friendlyTarget)
    {
        BestieDamageNumbers d = Instance;
        if (d == null) return;
        BestieSettings s = BestieSettings.Instance;
        if (s != null && !s.DamageNumbers) return;
        int i = d.next;
        d.next = (d.next + 1) % Max;
        d.pos[i] = worldPos;
        d.text[i] = d.cache[Mathf.Clamp(Mathf.RoundToInt(amount), 0, d.cache.Length - 1)];
        d.born[i] = Time.unscaledTime;
        d.onFriend[i] = friendlyTarget;
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (cam == null) { cam = Camera.main; if (cam == null) return; }
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }
        BestieSettings st = BestieSettings.Instance;
        float ts = st != null ? st.TextScale : 1f;
        float scale = Screen.height / 540f;
        style.fontSize = Mathf.RoundToInt(24f * scale * ts);
        for (int i = 0; i < Max; i++)
        {
            float age = Time.unscaledTime - born[i];
            if (age < 0f || age > 0.9f) continue;
            Vector3 sp = cam.WorldToScreenPoint(pos[i] + Vector3.up * (age * 1.4f));
            if (sp.z < 0f) continue;
            float alpha = 1f - age / 0.9f;
            Rect r = new Rect(sp.x - 60f, Screen.height - sp.y - 20f, 120f, 40f);
            style.normal.textColor = new Color(0f, 0f, 0f, alpha);
            GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), text[i], style);
            style.normal.textColor = onFriend[i] ? new Color(1f, 0.35f, 0.3f, alpha) : new Color(1f, 0.92f, 0.5f, alpha);
            GUI.Label(r, text[i], style);
        }
    }
}
