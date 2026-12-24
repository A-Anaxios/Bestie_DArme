using UnityEngine;

// Input unificato. I tocchi sono letti uno per uno (fingerId): joystick, pulsanti e puntamento delle abilita' funzionano
// insieme (multitouch). Abilita': tieni premuto = indicatore, trascina = mira, rilascia = esegue; tornare sul pulsante
// prima di rilasciare annulla. Mouse/tastiera: tieni premuto il pulsante o il tasto, il puntatore mira, rilascia.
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
    public bool AttackPressed, DodgePressed, PausePressed;
    // Stato delle 3 abilita' (indici 0..2): premuta/rilasciata (eventi), tenuta, trascinamento e annullamento.
    public readonly bool[] AbilityPressed = new bool[3];
    public readonly bool[] AbilityReleased = new bool[3];
    public readonly bool[] AbilityHeld = new bool[3];
    public readonly bool[] AbilityDragged = new bool[3];
    public readonly bool[] AbilityReleaseOnButton = new bool[3];
    public readonly bool[] AbilityMouseAim = new bool[3];
    public readonly Vector2[] AbilityDrag = new Vector2[3];       // frazione del raggio di mira; y verso l'alto
    public int OverlayCount;                  // 0 = nessun pannello, 2 = risultati, 3 = pausa
    public int OverlayPressed = -1;           // indice del pulsante del pannello toccato
    public readonly bool[] Held = new bool[ButtonCount];
    public readonly Rect[] ButtonRects = new Rect[ButtonCount];
    public readonly Rect[] OverlayRects = new Rect[3];
    public float GuiScale = 1f, GuiWidth = 800f, GuiHeight = 480f;
    public bool StickActive;
    public Vector2 StickBaseGui, StickThumbGui;

    private readonly int[] buttonFinger = new int[ButtonCount];
    private readonly Vector2[] abilityOrigin = new Vector2[3];
    private readonly bool[] everDragged = new bool[3];
    private int moveFinger = -1;
    private int mouseAbility = -1;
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

    private KeyCode Key(int action)
    {
        BestieSettings st = BestieSettings.Instance;
        return st != null ? st.Keys[action] : BestieSettings.DefaultKeys[action];
    }

    // ------------------------------------------------------------------ abilita': premuta / trascinata / rilasciata
    private void BeginAbility(int ai, bool mouseAim)
    {
        AbilityPressed[ai] = true;
        AbilityHeld[ai] = true;
        AbilityReleased[ai] = false;
        AbilityDragged[ai] = false;
        AbilityReleaseOnButton[ai] = false;
        AbilityMouseAim[ai] = mouseAim;
        AbilityDrag[ai] = Vector2.zero;
        everDragged[ai] = false;
    }

    private void EndAbility(int ai, bool cancel)
    {
        if (!AbilityHeld[ai]) return;
        AbilityHeld[ai] = false;
        AbilityReleased[ai] = true;
        // Annullamento: gesto esplicito, oppure dito riportato sul pulsante dopo aver trascinato.
        AbilityReleaseOnButton[ai] = cancel || (!AbilityMouseAim[ai] && everDragged[ai] && AbilityDrag[ai].magnitude < 0.3f);
    }

    private void UpdateDrag(int ai, Vector2 screenPos)
    {
        float radius = Screen.height * 0.22f;
        Vector2 d = (screenPos - abilityOrigin[ai]) / radius;
        AbilityDrag[ai] = d;
        if (d.magnitude > 0.2f) { AbilityDragged[ai] = true; everDragged[ai] = true; }
    }

    private void Press(int button)
    {
        if (button == ButtonAttack) AttackPressed = true;
        else if (button == ButtonDodge) DodgePressed = true;
        else if (button == ButtonPause) PausePressed = true;
    }

    private int FingerButton(int id)
    {
        for (int b = 0; b < ButtonCount; b++) if (buttonFinger[b] == id) return b;
        return -1;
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
        float radius = Screen.height * 0.10f / sens;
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
                    buttonFinger[b] = id;
                    Held[b] = true;
                    if (b >= ButtonAbility1 && b <= ButtonAbility3)
                    {
                        int ai = b - ButtonAbility1;
                        Rect r = ButtonRects[b];
                        abilityOrigin[ai] = new Vector2(r.center.x * GuiScale, Screen.height - r.center.y * GuiScale);
                        BeginAbility(ai, false);
                    }
                    else Press(b);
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
                ReleaseFinger(id, t.phase == TouchPhase.Canceled);
            }
            else
            {
                int fb = FingerButton(id);
                if (fb >= ButtonAbility1 && fb <= ButtonAbility3)
                {
                    UpdateDrag(fb - ButtonAbility1, t.position);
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
        }

        StickActive = moveFinger >= 0 && !overlay;
        if (StickActive)
        {
            StickBaseGui = ToGui(moveOrigin);
            StickThumbGui = ToGui(moveOrigin + touchMove * radius);
        }
    }

    private void ReleaseFinger(int id, bool canceled)
    {
        if (id == moveFinger) { moveFinger = -1; touchMove = Vector2.zero; StickActive = false; }
        for (int b = 0; b < ButtonCount; b++)
        {
            if (buttonFinger[b] != id) continue;
            buttonFinger[b] = -1;
            Held[b] = false;
            if (b >= ButtonAbility1 && b <= ButtonAbility3) EndAbility(b - ButtonAbility1, canceled);
        }
    }

    private void ResetTouchState()
    {
        moveFinger = -1;
        touchMove = Vector2.zero;
        StickActive = false;
        for (int b = 0; b < ButtonCount; b++)
        {
            if (buttonFinger[b] >= 0 && b >= ButtonAbility1 && b <= ButtonAbility3) EndAbility(b - ButtonAbility1, true);
            buttonFinger[b] = -1;
            Held[b] = false;
        }
    }

    private void ProcessMouse(bool overlay)
    {
        Vector2 g = ToGui(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
            if (overlay)
            {
                int o = HitOverlay(g);
                if (o >= 0) OverlayPressed = o;
                return;
            }
            int b = HitButton(g);
            if (b >= ButtonAbility1 && b <= ButtonAbility3)
            {
                mouseAbility = b - ButtonAbility1;
                BeginAbility(mouseAbility, true);
            }
            else if (b >= 0) Press(b);
            else AttackPressed = true;
        }
        if (mouseAbility >= 0)
        {
            bool over = ButtonRects[ButtonAbility1 + mouseAbility].Contains(g);
            if (!over) everDragged[mouseAbility] = true;
            if (Input.GetMouseButtonUp(0))
            {
                EndAbility(mouseAbility, over && everDragged[mouseAbility]);
                mouseAbility = -1;
            }
        }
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
        for (int i = 0; i < 3; i++)
        {
            KeyCode k = Key(BestieSettings.KeyAbility1 + i);
            if (Input.GetKeyDown(k) && !AbilityHeld[i]) BeginAbility(i, true);
            if (Input.GetKeyUp(k) && AbilityHeld[i] && mouseAbility != i) EndAbility(i, false);
        }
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
