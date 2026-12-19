using UnityEngine;

// v29 - Input unificato. I tocchi sono letti uno per uno (fingerId), quindi joystick e pulsanti funzionano
// insieme senza conflitti (IMGUI gestisce un solo tocco). Mouse e tastiera restano per i test su PC.
public class BestieV29Input : MonoBehaviour
{
    public const int ButtonAttack = 0;
    public const int ButtonDodge = 1;
    public const int ButtonAbility1 = 2;
    public const int ButtonAbility2 = 3;
    public const int ButtonAbility3 = 4;
    public const int ButtonCount = 5;

    public Vector2 Move;
    public bool AttackPressed, DodgePressed, Ability1Pressed, Ability2Pressed, Ability3Pressed, RestartPressed;
    public readonly bool[] Held = new bool[ButtonCount];
    public readonly Rect[] ButtonRects = new Rect[ButtonCount];
    public Rect RestartRect;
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

        float w = GuiWidth, h = GuiHeight;
        float margin = 24f, attack = 124f, ability = 80f, dodge = 88f, gap = 16f;
        float ax = w - margin - attack;
        float ay = h - margin - attack;
        ButtonRects[ButtonAttack] = new Rect(ax, ay, attack, attack);
        ButtonRects[ButtonDodge] = new Rect(ax - gap - dodge, h - margin - dodge, dodge, dodge);
        float ry = ay - gap - ability;
        float right = ax + attack;
        ButtonRects[ButtonAbility3] = new Rect(right - ability, ry, ability, ability);
        ButtonRects[ButtonAbility2] = new Rect(right - ability * 2f - gap, ry, ability, ability);
        ButtonRects[ButtonAbility1] = new Rect(right - ability * 3f - gap * 2f, ry, ability, ability);
        RestartRect = new Rect(w * 0.5f - 120f, h * 0.5f + 10f, 240f, 70f);
    }

    private Vector2 ToGui(Vector2 screenPos)
    {
        return new Vector2(screenPos.x / GuiScale, (Screen.height - screenPos.y) / GuiScale);
    }

    // Pulsante piu' vicino al tocco, con area di tocco allargata di 12 unita' GUI.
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

    private void Press(int button)
    {
        if (button == ButtonAttack) AttackPressed = true;
        else if (button == ButtonDodge) DodgePressed = true;
        else if (button == ButtonAbility1) Ability1Pressed = true;
        else if (button == ButtonAbility2) Ability2Pressed = true;
        else if (button == ButtonAbility3) Ability3Pressed = true;
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Layout();

        BestieV27Game game = BestieV27Game.Instance;
        bool over = game != null && game.GameOver;

        if (Application.isMobilePlatform) ProcessTouches(over); else ProcessMouse(over);
        ProcessKeyboard(over);

        Vector2 kb = ReadKeyboardMove();
        Move = kb.sqrMagnitude > 0.01f ? kb : touchMove;
    }

    private void ProcessTouches(bool over)
    {
        int count = Input.touchCount;
        if (count == 0) { ResetTouchState(); return; }

        float radius = Screen.height * 0.10f;
        for (int i = 0; i < count; i++)
        {
            Touch t = Input.GetTouch(i);
            int id = t.fingerId;
            if (t.phase == TouchPhase.Began)
            {
                Vector2 g = ToGui(t.position);
                if (over)
                {
                    if (RestartRect.Contains(g)) RestartPressed = true;
                    continue;
                }
                int b = HitButton(g);
                if (b >= 0)
                {
                    Press(b);
                    buttonFinger[b] = id;
                    Held[b] = true;
                }
                else if (moveFinger < 0 && t.position.x < Screen.width * 0.6f)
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

        StickActive = moveFinger >= 0;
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

    private void ProcessMouse(bool over)
    {
        if (!Input.GetMouseButtonDown(0)) return;
        Vector2 g = ToGui(Input.mousePosition);
        if (over)
        {
            if (RestartRect.Contains(g)) RestartPressed = true;
            return;
        }
        int b = HitButton(g);
        if (b >= 0) Press(b); else AttackPressed = true;
    }

    private void ProcessKeyboard(bool over)
    {
        if (Input.GetKeyDown(KeyCode.Space)) DodgePressed = true;
        if (Input.GetKeyDown(KeyCode.J)) AttackPressed = true;
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) Ability1Pressed = true;
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) Ability2Pressed = true;
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) Ability3Pressed = true;
        if (over && (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))) RestartPressed = true;
    }

    // Tasti diretti invece degli assi: non dipende dalla configurazione dell'Input Manager.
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
