using UnityEngine;

// HUD della partita: vita, stato della modalita', barra del Re, ondate, combo, pulsanti con cooldown, joystick,
// suggerimenti/tutorial, pausa e risultati. I pulsanti sono solo disegnati: la pressione e' letta da BestieV29Input.
public class BestieMatchHUD : MonoBehaviour
{
    private static readonly string[] TipKeys = { "tip_1", "tip_1", "tip_2", "tip_3", "tip_4", "tip_5" };
    private static readonly string[] TutKeys = { "tut_0", "tut_1", "tut_2", "tut_3", "tut_4", "tut_5" };
    private static readonly string[] Digits = { "1", "2", "3" };
    private static readonly string[] PauseKeys = { "pause_resume", "pause_restart", "pause_menu" };
    private static readonly string[] ResultKeys = { "res_retry", "res_menu" };
    private static readonly Color Gold = new Color(1f, 0.78f, 0.25f);
    private static readonly Color Orange = new Color(1f, 0.5f, 0.1f);
    private static readonly Color ButtonBase = new Color(0.16f, 0.2f, 0.28f, 0.92f);
    private static readonly Color ButtonHeld = new Color(0.4f, 0.5f, 0.7f, 0.95f);
    private static readonly Color Shade = new Color(0f, 0f, 0f, 0.62f);

    private GUIStyle title, label, small, tiny, buttonLabel, abilityLabel, bigNumber, resultLabel, darkLabel, comboLabel, hintLabel;
    private BestieMatch match;
    private BestiePlayerController player;
    private BestieV29Input controls;
    private string[] tenths, numText;
    private int styleVersion = -1;
    private int tutStep;
    private bool tutSaved;

    private void Start()
    {
        match = BestieMatch.Instance;
        controls = match.Controls;
        player = match.Player.GetComponent<BestiePlayerController>();
        tenths = new string[301];
        for (int i = 0; i < tenths.Length; i++) tenths[i] = (i / 10).ToString() + "." + (i % 10).ToString();
        numText = new string[601];
        for (int i = 0; i < numText.Length; i++) numText[i] = i.ToString();
    }

    private string Tenths(float seconds) { return tenths[Mathf.Clamp(Mathf.CeilToInt(seconds * 10f), 0, tenths.Length - 1)]; }
    private string Num(float v) { return numText[Mathf.Clamp(Mathf.CeilToInt(v), 0, numText.Length - 1)]; }

    private static void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void SetupStyles(BestieSettings st)
    {
        float ts = st != null ? st.TextScale : 1f;
        bool hc = st != null && st.HighContrast;
        Color white = Color.white;
        Color gold = hc ? new Color(1f, 0.9f, 0.3f) : new Color(0.95f, 0.78f, 0.42f);
        title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(22 * ts), fontStyle = FontStyle.Bold, normal = { textColor = gold } };
        label = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(18 * ts), fontStyle = FontStyle.Bold, normal = { textColor = white } };
        small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(14 * ts), normal = { textColor = white } };
        tiny = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12 * ts), fontStyle = FontStyle.Bold, normal = { textColor = gold } };
        buttonLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(16 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = white } };
        abilityLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(12 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = white } };
        bigNumber = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(26 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = white } };
        resultLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(30 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = gold } };
        darkLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.1f, 0.08f, 0.03f) } };
        comboLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(40 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.6f, 0.15f) } };
        hintLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(15 * ts), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = true, normal = { textColor = white } };
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        if (match == null || controls == null || player == null || match.Player == null) return;
        BestieSettings st = BestieSettings.Instance;
        int ver = st != null ? st.Version : 0;
        if (styleVersion != ver) { SetupStyles(st); styleVersion = ver; }

        float scale = controls.GuiScale;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        float w = controls.GuiWidth, h = controls.GuiHeight;
        bool hc = st != null && st.HighContrast;
        Color panel = hc ? new Color(0f, 0f, 0f, 0.96f) : new Color(0.05f, 0.06f, 0.09f, 0.84f);

        DrawStatus(w, h, panel);
        if (!match.Over && !match.Paused)
        {
            DrawJoystick();
            DrawCombo(w, h, panel);
            DrawButtons(st);
            DrawCastWorld();
            DrawCastMessage(w, h);
            DrawPauseButton(panel);
            DrawHint(w, panel, st);
        }
        else if (!match.Over) DrawPauseButton(panel);

        if (match.Paused) DrawPause(w, h, panel);
        else if (match.Over) DrawResult(w, h, panel);
    }

    private void DrawStatus(float w, float h, Color panel)
    {
        BestieActor p = match.Player;
        GUI.Label(new Rect(20f, 8f, 520f, 30f), BestieLoc.T(player.Def.NameKey), title);
        float hp = Mathf.Clamp01(p.Health / Mathf.Max(1f, p.MaxHealth));
        Fill(new Rect(20f, 40f, 260f, 22f), panel);
        Fill(new Rect(23f, 43f, 254f * hp, 16f), new Color(0.78f, 0.17f, 0.15f));
        GUI.Label(new Rect(20f, 64f, 260f, 22f), Num(p.Health) + " / " + Num(p.MaxHealth), small);
        GUI.Label(new Rect(20f, 88f, 420f, 26f), match.Rules.StatusLine(), label);

        BestieActor king = match.King;
        if (king != null && !king.IsDead)
        {
            float kw = Mathf.Min(360f, w * 0.34f);
            float kx = (w - kw) * 0.5f;
            GUI.Label(new Rect(kx, 4f, kw, 22f), BestieLoc.T("hud_king"), tiny);
            Fill(new Rect(kx, 24f, kw, 20f), panel);
            Fill(new Rect(kx + 3f, 27f, (kw - 6f) * Mathf.Clamp01(king.Health / king.MaxHealth), 14f), new Color(0.9f, 0.7f, 0.2f));
            GUI.Label(new Rect(kx, 44f, kw, 20f), Num(king.Health) + " / " + Num(king.MaxHealth), small);
        }
        BestieModeRules rules = match.Rules;
        if (!match.Over && rules.Banner.Length > 0 && match.Elapsed < rules.BannerUntil)
            GUI.Label(new Rect(w * 0.5f - 320f, h * 0.2f, 640f, 60f), rules.Banner, comboLabel);
    }

    private void DrawJoystick()
    {
        if (!controls.StickActive) return;
        Vector2 b = controls.StickBaseGui, t = controls.StickThumbGui;
        Fill(new Rect(b.x - 56f, b.y - 56f, 112f, 112f), new Color(1f, 1f, 1f, 0.14f));
        Fill(new Rect(t.x - 26f, t.y - 26f, 52f, 52f), new Color(1f, 1f, 1f, 0.4f));
    }

    // Indicatore combo: tre quadrati che si accendono a ogni colpo, barra della finestra rimasta, scritta FINALE.
    private void DrawCombo(float w, float h, Color panel)
    {
        Rect a1 = controls.ButtonRects[BestieV29Input.ButtonAbility1];
        Rect a3 = controls.ButtonRects[BestieV29Input.ButtonAbility3];
        float cx = Mathf.Min(a1.x, a3.x), cy = a1.y - 56f;
        bool finisher = player.FinisherFlash;
        int lit = finisher ? 3 : player.ComboCount;

        GUI.Label(new Rect(cx, cy - 22f, 140f, 20f), BestieLoc.T("hud_combo"), tiny);
        for (int i = 0; i < 3; i++)
        {
            Color c = panel;
            if (i < lit) c = (i == 2 || finisher) ? Orange : Gold;
            Fill(new Rect(cx + i * 34f, cy, 28f, 28f), c);
        }
        Fill(new Rect(cx, cy + 33f, 96f, 5f), panel);
        Fill(new Rect(cx, cy + 33f, 96f * player.ComboWindow01, 5f), Gold);
        if (finisher) GUI.Label(new Rect(w * 0.5f - 160f, h * 0.30f, 320f, 56f), BestieLoc.T("hud_finale"), comboLabel);
    }

    private void DrawButtons(BestieSettings st)
    {
        bool showCd = st == null || st.ShowCooldowns;
        for (int i = 0; i <= BestieV29Input.ButtonAbility3; i++)
        {
            Rect r = controls.ButtonRects[i];
            float remain = player.CooldownRemaining(i);
            bool ready = remain <= 0.001f;
            bool cooling = !ready && i != BestieV29Input.ButtonAttack;

            bool casting = i >= BestieV29Input.ButtonAbility1 && player.CastIndex == i - BestieV29Input.ButtonAbility1;
            float b = casting ? 6f : 3f;
            Color border = casting ? BestieAbilityIndicator.ColorFor(player.CastReady, player.CastValid) : (cooling ? new Color(0.3f, 0.3f, 0.34f, 0.9f) : Gold);
            Fill(new Rect(r.x - b, r.y - b, r.width + b * 2f, r.height + b * 2f), border);
            Fill(r, controls.Held[i] ? ButtonHeld : ButtonBase);

            if (i == BestieV29Input.ButtonAttack) GUI.Label(r, BestieLoc.T("btn_attack"), buttonLabel);
            else if (i == BestieV29Input.ButtonDodge) GUI.Label(r, BestieLoc.T("btn_dodge"), buttonLabel);
            else
            {
                int ai = i - BestieV29Input.ButtonAbility1;
                GUI.Label(r, BestieLoc.T(player.Abilities[ai].NameKey), abilityLabel);
                GUI.Label(new Rect(r.x + 5f, r.y + 2f, 24f, 20f), Digits[ai], tiny);
            }

            if (casting) DrawCastOnButton(r);
            if (cooling)
            {
                if (showCd)
                {
                    float f = Mathf.Clamp01(remain / Mathf.Max(0.1f, player.CooldownDuration(i)));
                    Fill(new Rect(r.x, r.y, r.width, r.height * f), Shade);
                    GUI.Label(r, Tenths(remain), bigNumber);
                }
                else Fill(r, new Color(0f, 0f, 0f, 0.45f));
            }
        }
    }

    // Cast in corso: il pulsante si riempie dal basso; ROSSO finche' prepara, VERDE quando si puo' rilasciare.
    private void DrawCastOnButton(Rect r)
    {
        Color c = BestieAbilityIndicator.ColorFor(player.CastReady, player.CastValid);
        float p = player.CastProgress01;
        Fill(new Rect(r.x, r.yMax - r.height * p, r.width, r.height * p), new Color(c.r, c.g, c.b, 0.5f));
        if (player.CastReady) GUI.Label(r, BestieLoc.T("cast_release"), buttonLabel);
        else GUI.Label(r, Tenths(player.CastRemaining), bigNumber);
    }

    // Conto alla rovescia sul terreno, accanto al punto di mira (rosso -> verde).
    private void DrawCastWorld()
    {
        if (player.CastIndex < 0) return;
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 sp = cam.WorldToScreenPoint(player.Aim.Point + Vector3.up * 0.3f);
        if (sp.z < 0f) return;
        float s = controls.GuiScale;
        Color c = BestieAbilityIndicator.ColorFor(player.CastReady, player.CastValid);
        Rect r = new Rect(sp.x / s - 80f, (Screen.height - sp.y) / s - 56f, 160f, 40f);
        Fill(new Rect(r.x + 14f, r.y + 6f, 132f, 28f), new Color(0f, 0f, 0f, 0.55f));
        Color keep = bigNumber.normal.textColor;
        bigNumber.normal.textColor = c;
        GUI.Label(r, player.CastReady ? BestieLoc.T("cast_release") : Tenths(player.CastRemaining), bigNumber);
        bigNumber.normal.textColor = keep;
    }

    private void DrawCastMessage(float w, float h)
    {
        string key = player.CastMessageKey;
        if (key.Length == 0) return;
        GUI.Label(new Rect(w * 0.5f - 260f, h * 0.42f, 520f, 44f), BestieLoc.T(key), resultLabel);
    }

    private void DrawPauseButton(Color panel)
    {
        Rect r = controls.ButtonRects[BestieV29Input.ButtonPause];
        Fill(r, panel);
        Fill(new Rect(r.x + 16f, r.y + 14f, 8f, 28f), Gold);
        Fill(new Rect(r.x + 32f, r.y + 14f, 8f, 28f), Gold);
    }

    private string TutorialKey()
    {
        if (tutStep == 0 && match.TutMoved > 8f) tutStep = 1;
        if (tutStep == 1 && match.TutAttacks >= 1) tutStep = 2;
        if (tutStep == 2 && match.Finishers >= 1) tutStep = 3;
        if (tutStep == 3 && match.TutDodges >= 1) tutStep = 4;
        if (tutStep == 4 && match.TutAbilities >= 1) tutStep = 5;
        if (tutStep == 5 && !tutSaved)
        {
            tutSaved = true;
            BestieGameManager gm = BestieGameManager.Instance;
            if (gm != null) { gm.Profile.tutorialDone = true; gm.SaveProfile(); }
        }
        return TutKeys[tutStep];
    }

    private void DrawHint(float w, Color panel, BestieSettings st)
    {
        if (st != null && !st.Hints) return;
        string text;
        if (match.TutorialRun) text = BestieLoc.T(TutorialKey());
        else
        {
            if (match.Elapsed > 40f) return;
            text = BestieLoc.T(TipKeys[Mathf.Min(TipKeys.Length - 1, (int)(match.Elapsed / 8f))]);
        }
        Rect r = new Rect(w * 0.5f - 330f, 66f, 660f, 38f);
        Fill(r, panel);
        GUI.Label(r, text, hintLabel);
    }

    private void DrawOverlayButtons(string[] keys)
    {
        for (int i = 0; i < keys.Length; i++)
        {
            Rect r = controls.OverlayRects[i];
            Fill(r, i == 0 ? Gold : ButtonBase);
            GUI.Label(r, BestieLoc.T(keys[i]), i == 0 ? darkLabel : buttonLabel);
        }
    }

    private void DrawPause(float w, float h, Color panel)
    {
        Fill(new Rect(0f, 0f, w, h), new Color(0f, 0f, 0f, 0.45f));
        Fill(new Rect(w * 0.5f - 200f, h * 0.5f - 120f, 400f, 320f), panel);
        GUI.Label(new Rect(w * 0.5f - 200f, h * 0.5f - 105f, 400f, 60f), BestieLoc.T("pause_title"), resultLabel);
        DrawOverlayButtons(PauseKeys);
    }

    private void DrawResult(float w, float h, Color panel)
    {
        Fill(new Rect(0f, 0f, w, h), new Color(0f, 0f, 0f, 0.45f));
        Fill(new Rect(w * 0.5f - 250f, h * 0.5f - 200f, 500f, 340f), panel);
        GUI.Label(new Rect(w * 0.5f - 250f, h * 0.5f - 195f, 500f, 60f), BestieLoc.T(match.Won ? "res_victory" : "res_defeat"), resultLabel);
        int secs = Mathf.FloorToInt(match.Elapsed);
        float y = h * 0.5f - 130f;
        GUI.Label(new Rect(w * 0.5f - 200f, y, 400f, 24f), BestieLoc.T("res_time") + ": " + (secs / 60).ToString() + ":" + (secs % 60).ToString("00"), small);
        GUI.Label(new Rect(w * 0.5f - 200f, y + 24f, 400f, 24f), BestieLoc.T("res_kills") + ": " + match.Kills.ToString(), small);
        GUI.Label(new Rect(w * 0.5f - 200f, y + 48f, 400f, 24f), BestieLoc.T("res_xp") + ": +" + match.XpGained.ToString(), small);
        if (match.MissionsDone > 0) GUI.Label(new Rect(w * 0.5f - 200f, y + 72f, 400f, 24f), BestieLoc.T("res_mission"), tiny);
        if (match.LevelUp) GUI.Label(new Rect(w * 0.5f - 200f, y + 90f, 400f, 24f), BestieLoc.T("res_levelup"), tiny);
        DrawOverlayButtons(ResultKeys);
    }
}
