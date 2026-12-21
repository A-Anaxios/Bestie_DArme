using UnityEngine;

// Input unificato. I tocchi sono letti uno per uno (fingerId): joystick e pulsanti funzionano insieme
// (IMGUI gestisce un solo tocco). Layout, dimensioni, lato (mancini) e sensibilita' vengono dalle Opzioni.
public class BestieV29Input : MonoBehaviour
{
    public const int ButtonAttack = 0;
    public const int ButtonDodge = 1;
    public const int ButtonAbility1 = 2;
    public const int ButtonAbility2 = 3;
    public const int ButtonAbility3 = 4;
    public const int ButtonPause = 5;
    public const int ButtonCount = 6;

    public Vector2 Move;
    public bool AttackPressed, DodgePressed, Ability1Pressed, Ability2Pressed, Ability3Pressed, PausePressed;
    public int OverlayCount;                  // 0 = nessun pannello, 2 = risultati, 3 = pausa
    public int OverlayPressed = -1;           // indice del pulsante del pannello toccato
    public readonly bool[] Held = new bool[ButtonCount];
    public readonly Rect[] ButtonRects = new Rect[ButtonCount];
    public readonly Rect[] OverlayRects = new Rect[3];
    public float GuiScale = 1f, GuiWidth = 800f, GuiHeight = 480f;
    public bool StickActive;
    public Vector2 StickBaseGui, StickThumbGui;

    private readonly int[] buttonFinger = new int[ButtonCount];
    private int moveFinger = -1;
    private Vector2 moveOrigin, touchMove;
    private int lastWidth = -1, lastHeight = -1;

    private void Awake()
    {
        for (int i = 0; i < ButtonCount; i++) buttonFinger[i] = -1;
        Layout();
    }

    // Layout in "unita' GUI": la scala segue l'altezza dello schermo (480 unita' = scala 1).
    private void Layout()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        GuiScale = Mathf.Clamp(Screen.height / 480f, 0.8f, 3f);
        GuiWidth = Screen.width / GuiScale;
        GuiHeight = Screen.height / GuiScale;

        BestieSettings st = BestieSettings.Instance;
        float bs = st != null ? st.ButtonScale : 1f;
        float ox = st != null ? st.OffsetX : 0f, oy = st != null ? st.OffsetY : 0f;
        bool left = st != null && st.LeftHanded;

        float w = GuiWidth, h = GuiHeight;
        float margin = 24f, attack = 124f * bs, ability = 80f * bs, dodge = 88f * bs, gap = 16f;
        float ax = Mathf.Clamp(w - margin - attack - ox, w * 0.45f, w - attack - 4f);
        float ay = Mathf.Clamp(h - margin - attack - oy, 90f, h - attack - 4f);
        ButtonRects[ButtonAttack] = new Rect(ax, ay, attack, attack);
        ButtonRects[ButtonDodge] = new Rect(ax - gap - dodge, ay + attack - dodge, dodge, dodge);
        float ry = ay - gap - ability;
        float right = ax + attack;
        ButtonRects[ButtonAbility3] = new Rect(right - ability, ry, ability, ability);
        ButtonRects[ButtonAbility2] = new Rect(right - ability * 2f - gap, ry, ability, ability);
        ButtonRects[ButtonAbility1] = new Rect(right - ability * 3f - gap * 2f, ry, ability, ability);
        if (left)
        {
            for (int i = 0; i <= ButtonAbility3; i++)
            {
                Rect r = ButtonRects[i];
                ButtonRects[i] = new Rect(w - r.x - r.width, r.y, r.width, r.height);
            }
        }
        ButtonRects[ButtonPause] = new Rect(w - 24f - 56f, 14f, 56f, 56f);
        for (int i = 0; i < 3; i++) OverlayRects[i] = new Rect(w * 0.5f - 160f, h * 0.5f - 30f + i * 74f, 320f, 64f);
    }

    private Vector2 ToGui(Vector2 screenPos)
    {
        return new Vector2(screenPos.x / GuiScale, (Screen.height - screenPos.y) / GuiScale);
    }

    private int HitButton(Vector2 g)
    {
        int best = -1;
        float bestDist = float.MaxValue;
        for (int i = 0; i < ButtonCount; i++)
        {
            Rect r = ButtonRects[i];
            if (g.x < r.xMin - 12f || g.x > r.xMax + 12f || g.y < r.yMin - 12f || g.y > r.yMax + 12f) continue;
            float dx = g.x - r.center.x, dy = g.y - r.center.y;
            float d = dx * dx + dy * dy;
            if (d < bestDist) { bestDist = d; best = i; }
        }
        return best;
    }

    private int HitOverlay(Vector2 g)
    {
        for (int i = 0; i < OverlayCount; i++)
        {
            Rect r = OverlayRects[i];
            if (g.x >= r.xMin - 8f && g.x <= r.xMax + 8f && g.y >= r.yMin - 8f && g.y <= r.yMax + 8f) return i;
        }
        return -1;
    }

    private void Press(int button)
    {
        if (button == ButtonAttack) AttackPressed = true;
        else if (button == ButtonDodge) DodgePressed = true;
        else if (button == ButtonAbility1) Ability1Pressed = true;
        else if (button == ButtonAbility2) Ability2Pressed = true;
        else if (button == ButtonAbility3) Ability3Pressed = true;
        else if (button == ButtonPause) PausePressed = true;
    }

    private KeyCode Key(int action)
    {
        BestieSettings st = BestieSettings.Instance;
        return st != null ? st.Keys[action] : BestieSettings.DefaultKeys[action];
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Layout();

        BestieMatch m = BestieMatch.Instance;
        OverlayCount = m == null ? 0 : (m.Over ? 2 : (m.Paused ? 3 : 0));
        bool overlay = OverlayCount > 0;

        if (Application.isMobilePlatform) ProcessTouches(overlay); else ProcessMouse(overlay);
        ProcessKeyboard(overlay, m);

        Vector2 kb = ReadKeyboardMove();
        Move = kb.sqrMagnitude > 0.01f ? kb : touchMove;
    }

    private bool InStickZone(Vector2 screenPos)
    {
        BestieSettings st = BestieSettings.Instance;
        bool left = st != null && st.LeftHanded;
        return left ? screenPos.x > Screen.width * 0.4f : screenPos.x < Screen.width * 0.6f;
    }

    private void ProcessTouches(bool overlay)
    {
        int count = Input.touchCount;
        if (count == 0) { ResetTouchState(); return; }

        BestieSettings st = BestieSettings.Instance;
        float sens = st != null ? Mathf.Max(0.4f, st.StickSensitivity) : 1f;
        float radius = Screen.height * 0.10f / sens;      // sensibilita' alta = raggio piccolo = risposta piu' pronta
        for (int i = 0; i < count; i++)
        {
            Touch t = Input.GetTouch(i);
            int id = t.fingerId;
            if (t.phase == TouchPhase.Began)
            {
                Vector2 g = ToGui(t.position);
                if (overlay)
                {
                    int o = HitOverlay(g);
                    if (o >= 0) OverlayPressed = o;
                    continue;
                }
                int b = HitButton(g);
                if (b >= 0)
                {
                    Press(b);
                    buttonFinger[b] = id;
                    Held[b] = true;
                }
                else if (moveFinger < 0 && InStickZone(t.position))
                {
                    moveFinger = id;
                    moveOrigin = t.position;
                    touchMove = Vector2.zero;
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                ReleaseFinger(id);
            }
            else if (id == moveFinger)
            {
                // Joystick flottante: l'origine segue il dito se si allontana oltre il raggio.
                Vector2 delta = t.position - moveOrigin;
                float len = delta.magnitude;
                if (len > radius)
                {
                    moveOrigin = t.position - delta / len * radius;
                    delta = t.position - moveOrigin;
                    len = radius;
                }
                touchMove = len < radius * 0.12f ? Vector2.zero : delta / radius;
            }
        }

        StickActive = moveFinger >= 0 && !overlay;
        if (StickActive)
        {
            StickBaseGui = ToGui(moveOrigin);
            StickThumbGui = ToGui(moveOrigin + touchMove * radius);
        }
    }

    private void ReleaseFinger(int id)
    {
        if (id == moveFinger) { moveFinger = -1; touchMove = Vector2.zero; StickActive = false; }
        for (int b = 0; b < ButtonCount; b++)
        {
            if (buttonFinger[b] == id) { buttonFinger[b] = -1; Held[b] = false; }
        }
    }

    private void ResetTouchState()
    {
        moveFinger = -1;
        touchMove = Vector2.zero;
        StickActive = false;
        for (int b = 0; b < ButtonCount; b++) { buttonFinger[b] = -1; Held[b] = false; }
    }

    private void ProcessMouse(bool overlay)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        Vector2 g = ToGui(Input.mousePosition);
        if (overlay)
        {
            int o = HitOverlay(g);
            if (o >= 0) OverlayPressed = o;
            return;
        }
        int b = HitButton(g);
        if (b >= 0) Press(b); else AttackPressed = true;
    }

    private void ProcessKeyboard(bool overlay, BestieMatch m)
    {
        if (Input.GetKeyDown(Key(BestieSettings.KeyPause)) && m != null && !m.Over) PausePressed = true;
        if (overlay)
        {
            if (m != null && m.Over)
            {
                if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return)) OverlayPressed = 0;
                else if (Input.GetKeyDown(KeyCode.Escape)) OverlayPressed = 1;
            }
            return;
        }
        if (Input.GetKeyDown(Key(BestieSettings.KeyDodge))) DodgePressed = true;
        if (Input.GetKeyDown(Key(BestieSettings.KeyAttack))) AttackPressed = true;
        if (Input.GetKeyDown(Key(BestieSettings.KeyAbility1))) Ability1Pressed = true;
        if (Input.GetKeyDown(Key(BestieSettings.KeyAbility2))) Ability2Pressed = true;
        if (Input.GetKeyDown(Key(BestieSettings.KeyAbility3))) Ability3Pressed = true;
    }

    // Movimento da tastiera: tasti diretti, indipendenti dalla configurazione dell'Input Manager.
    private static Vector2 ReadKeyboardMove()
    {
        float x = 0f, y = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) x -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) x += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) y -= 1f;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) y += 1f;
        Vector2 v = new Vector2(x, y);
        return v.sqrMagnitude > 1f ? v.normalized : v;
    }
}
