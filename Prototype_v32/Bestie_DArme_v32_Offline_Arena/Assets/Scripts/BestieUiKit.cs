using UnityEngine;

// Stile grafico del menu (medievale oscuro: pietra scura, oro antico, bordeaux) e controlli riutilizzabili.
// Tutto e' generato da codice (nessun asset). Funziona con il tocco: i click arrivano come eventi mouse simulati.
public static class BestieUiKit
{
    public static readonly Color Gold = new Color(0.83f, 0.69f, 0.28f);
    public static readonly Color GoldDark = new Color(0.45f, 0.36f, 0.14f);
    public static readonly Color Bordeaux = new Color(0.45f, 0.08f, 0.12f);
    public static readonly Color Parchment = new Color(0.93f, 0.88f, 0.76f);

    public static GUIStyle Title, H1, H1Wrap, H2, Label, Small, SmallBold, Tiny, Center, Btn, BtnGold, BtnSel, BtnOff, PanelBox, Field;
    public static float W = 960f, H = 540f, Scale = 1f;

    private static int builtVersion = -1;
    private static Texture2D vignette;

    private static Texture2D Box(Color fill, Color border, int b)
    {
        const int n = 24;
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false);
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
        {
            for (int x = 0; x < n; x++)
            {
                bool edge = x < b || y < b || x >= n - b || y >= n - b;
                float shade = 1.12f - 0.24f * (y / (float)n);
                px[y * n + x] = edge ? border : new Color(Mathf.Clamp01(fill.r * shade), Mathf.Clamp01(fill.g * shade), Mathf.Clamp01(fill.b * shade), fill.a);
            }
        }
        t.SetPixels(px);
        t.Apply();
        t.filterMode = FilterMode.Point;
        return t;
    }

    private static GUIStyle MakeButton(int size, Texture2D bg, Texture2D active, Color text)
    {
        GUIStyle s = new GUIStyle(GUI.skin.button);
        s.fontSize = size;
        s.fontStyle = FontStyle.Bold;
        s.alignment = TextAnchor.MiddleCenter;
        s.wordWrap = true;
        s.border = new RectOffset(3, 3, 3, 3);
        s.padding = new RectOffset(6, 6, 4, 4);
        s.normal.background = bg; s.hover.background = bg; s.focused.background = bg; s.active.background = active;
        s.normal.textColor = text; s.hover.textColor = text; s.focused.textColor = text; s.active.textColor = text;
        return s;
    }

    private static GUIStyle MakeLabel(int size, FontStyle style, TextAnchor anchor, Color color, bool wrap)
    {
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = size;
        s.fontStyle = style;
        s.alignment = anchor;
        s.wordWrap = wrap;
        s.normal.textColor = color;
        return s;
    }

    private static void Build(BestieSettings st)
    {
        float ts = st != null ? st.TextScale : 1f;
        bool hc = st != null && st.HighContrast;
        builtVersion = st != null ? st.Version : 0;

        Texture2D panelT = Box(new Color(0.06f, 0.06f, 0.08f, hc ? 0.98f : 0.88f), GoldDark, 2);
        Texture2D btnT = Box(new Color(0.20f, 0.14f, 0.15f, 1f), GoldDark, 2);
        Texture2D btnActive = Box(new Color(0.55f, 0.16f, 0.20f, 1f), Gold, 2);
        Texture2D goldT = Box(new Color(0.78f, 0.62f, 0.22f, 1f), new Color(1f, 0.9f, 0.55f), 2);
        Texture2D selT = Box(new Color(0.45f, 0.08f, 0.12f, 1f), Gold, 3);
        Texture2D offT = Box(new Color(0.12f, 0.12f, 0.13f, 1f), new Color(0.25f, 0.25f, 0.27f), 2);
        Color txt = hc ? Color.white : Parchment;
        Color dark = new Color(0.1f, 0.07f, 0.02f);

        Btn = MakeButton(Mathf.RoundToInt(19 * ts), btnT, btnActive, txt);
        BtnGold = MakeButton(Mathf.RoundToInt(21 * ts), goldT, btnActive, dark);
        BtnSel = MakeButton(Mathf.RoundToInt(19 * ts), selT, btnActive, hc ? Color.white : new Color(1f, 0.93f, 0.7f));
        BtnOff = MakeButton(Mathf.RoundToInt(19 * ts), offT, offT, new Color(0.5f, 0.5f, 0.5f));

        PanelBox = new GUIStyle(GUI.skin.box);
        PanelBox.border = new RectOffset(3, 3, 3, 3);
        PanelBox.normal.background = panelT;

        Title = MakeLabel(Mathf.RoundToInt(56 * ts), FontStyle.Bold, TextAnchor.MiddleCenter, Gold, false);
        H1 = MakeLabel(Mathf.RoundToInt(28 * ts), FontStyle.Bold, TextAnchor.MiddleLeft, Gold, false);
        H1Wrap = MakeLabel(Mathf.RoundToInt(24 * ts), FontStyle.Bold, TextAnchor.UpperLeft, Gold, true);
        H2 = MakeLabel(Mathf.RoundToInt(19 * ts), FontStyle.Bold, TextAnchor.MiddleLeft, hc ? Color.white : Parchment, false);
        Label = MakeLabel(Mathf.RoundToInt(16 * ts), FontStyle.Normal, TextAnchor.UpperLeft, txt, true);
        Small = MakeLabel(Mathf.RoundToInt(13 * ts), FontStyle.Normal, TextAnchor.UpperLeft, txt, true);
        SmallBold = MakeLabel(Mathf.RoundToInt(14 * ts), FontStyle.Bold, TextAnchor.UpperLeft, hc ? Color.white : Parchment, false);
        Tiny = MakeLabel(Mathf.RoundToInt(12 * ts), FontStyle.Normal, TextAnchor.UpperLeft, txt, false);
        Center = MakeLabel(Mathf.RoundToInt(16 * ts), FontStyle.Normal, TextAnchor.MiddleCenter, txt, true);

        Field = new GUIStyle(GUI.skin.textField);
        Field.fontSize = Mathf.RoundToInt(20 * ts);
        Field.alignment = TextAnchor.MiddleLeft;
        Field.normal.textColor = txt; Field.focused.textColor = txt; Field.hover.textColor = txt;
        Field.normal.background = btnT; Field.focused.background = selT; Field.hover.background = btnT;
        Field.border = new RectOffset(3, 3, 3, 3);

        if (vignette == null)
        {
            const int n = 64;
            vignette = new Texture2D(n, n, TextureFormat.RGBA32, false);
            Color[] px = new Color[n * n];
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float dx = (x - n * 0.5f) / (n * 0.5f), dy = (y - n * 0.5f) / (n * 0.5f);
                    float d = Mathf.Clamp01((Mathf.Sqrt(dx * dx + dy * dy) - 0.45f) / 0.9f);
                    px[y * n + x] = new Color(0.02f, 0.02f, 0.03f, d * d * 0.85f);
                }
            vignette.SetPixels(px);
            vignette.Apply();
            vignette.wrapMode = TextureWrapMode.Clamp;
        }
    }

    // Da chiamare all'inizio di ogni OnGUI: (ri)costruisce gli stili se le impostazioni sono cambiate e imposta la scala.
    public static void Begin()
    {
        BestieSettings st = BestieSettings.Instance;
        int ver = st != null ? st.Version : 0;
        if (Title == null || ver != builtVersion) Build(st);
        Scale = Mathf.Clamp(Screen.height / 540f, 0.7f, 3f);
        W = Screen.width / Scale;
        H = Screen.height / Scale;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(Scale, Scale, 1f));
    }

    public static void DrawVignette()
    {
        if (vignette == null) return;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(0f, 0f, W, H), vignette);
    }

    public static void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    public static void Panel(Rect r) { GUI.Box(r, GUIContent.none, PanelBox); }

    public static bool Button(Rect r, string text, GUIStyle style)
    {
        bool clicked = GUI.Button(r, text, style);
        if (clicked) BestieAudio.Sfx(BestieSfx.Click);
        return clicked;
    }

    // Slider a mano (pollice grande, adatto al dito): usa gli eventi mouse, quindi funziona anche col tocco.
    public static float Slider(Rect r, float value, float min, float max)
    {
        Event e = Event.current;
        int id = GUIUtility.GetControlID(FocusType.Passive);
        const float pad = 18f;
        float x0 = r.x + pad, x1 = r.xMax - pad;
        EventType et = e.GetTypeForControl(id);
        if (et == EventType.MouseDown && GUI.enabled && r.Contains(e.mousePosition))
        {
            GUIUtility.hotControl = id;
            value = Mathf.Lerp(min, max, Mathf.InverseLerp(x0, x1, e.mousePosition.x));
            e.Use();
        }
        else if (et == EventType.MouseDrag && GUIUtility.hotControl == id)
        {
            value = Mathf.Lerp(min, max, Mathf.InverseLerp(x0, x1, e.mousePosition.x));
            e.Use();
        }
        else if (et == EventType.MouseUp && GUIUtility.hotControl == id)
        {
            GUIUtility.hotControl = 0;
            e.Use();
        }
        if (e.type == EventType.Repaint)
        {
            float t = Mathf.InverseLerp(min, max, value);
            Fill(new Rect(x0, r.center.y - 5f, x1 - x0, 10f), new Color(0.16f, 0.12f, 0.12f));
            Fill(new Rect(x0, r.center.y - 5f, (x1 - x0) * t, 10f), GoldDark);
            Fill(new Rect(x0 + (x1 - x0) * t - 15f, r.center.y - 17f, 30f, 34f), Gold);
        }
        return value;
    }

    // Una riga di pulsanti affiancati (selezione singola).
    public static int Options(Rect r, string[] labels, int selected)
    {
        int n = labels.Length;
        float gap = 6f;
        float w = (r.width - gap * (n - 1)) / n;
        for (int i = 0; i < n; i++)
        {
            Rect b = new Rect(r.x + i * (w + gap), r.y, w, r.height);
            if (Button(b, labels[i], i == selected ? BtnSel : Btn)) selected = i;
        }
        return selected;
    }

    public static bool Toggle(Rect r, string label, bool value)
    {
        GUI.Label(new Rect(r.x, r.y, r.width * 0.64f, r.height), label, H2);
        Rect b = new Rect(r.x + r.width * 0.68f, r.y + 2f, r.width * 0.32f, r.height - 4f);
        if (Button(b, BestieLoc.T(value ? "on" : "off"), value ? BtnSel : Btn)) value = !value;
        return value;
    }

    public static float SliderRow(Rect r, string label, float value, float min, float max, string valueText)
    {
        GUI.Label(new Rect(r.x, r.y, r.width * 0.38f, r.height), label, H2);
        value = Slider(new Rect(r.x + r.width * 0.38f, r.y, r.width * 0.46f, r.height), value, min, max);
        GUI.Label(new Rect(r.x + r.width * 0.86f, r.y, r.width * 0.14f, r.height), valueText, H2);
        return value;
    }
}
