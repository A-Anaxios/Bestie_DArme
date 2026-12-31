using UnityEngine;

// Opzioni complete: ogni modifica viene applicata subito e salvata (PlayerPrefs) da BestieSettings.Changed().
public class BestieSettingsScreen : BestieMenuScreen
{
    private static readonly string[] TabKeys = { "tab_audio", "tab_graphics", "tab_perf", "tab_controls", "tab_gameplay", "tab_access", "tab_lang" };
    private static readonly string[] KeyNames = { "key_attack", "key_dodge", "key_a1", "key_a2", "key_a3", "key_pause" };

    private int tab, sub, rebind = -1;
    private string perfNote = "";

    public BestieSettingsScreen() { TitleKey = "menu_opt"; }

    public override void OnEnter(BestieMainMenu m) { rebind = -1; }

    private static string Pct(float v) { return Mathf.RoundToInt(v * 100f).ToString() + "%"; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieSettings st = BestieSettings.Instance;
        if (st == null) return;

        string[] tabs = new string[TabKeys.Length];
        for (int i = 0; i < tabs.Length; i++) tabs[i] = BestieLoc.T(TabKeys[i]);
        int nt = BestieUiKit.Options(new Rect(a.x, a.y, a.width, 46f), tabs, tab);
        if (nt != tab) { tab = nt; sub = 0; rebind = -1; }

        Rect c = new Rect(a.x + 10f, a.y + 62f, a.width - 20f, a.height - 62f);
        BestieUiKit.Panel(new Rect(a.x, a.y + 54f, a.width, a.height - 54f));
        bool changed = false;
        float rh = 54f;
        Rect row(int i) { return new Rect(c.x + 12f, c.y + 8f + i * rh, c.width - 24f, rh - 4f); }

        switch (tab)
        {
            case 0:
            {
                float v;
                v = BestieUiKit.SliderRow(row(0), BestieLoc.T("set_master"), st.VolMaster, 0f, 1f, Pct(st.VolMaster)); if (v != st.VolMaster) { st.VolMaster = v; changed = true; }
                v = BestieUiKit.SliderRow(row(1), BestieLoc.T("set_music"), st.VolMusic, 0f, 1f, Pct(st.VolMusic)); if (v != st.VolMusic) { st.VolMusic = v; changed = true; }
                v = BestieUiKit.SliderRow(row(2), BestieLoc.T("set_sfx"), st.VolSfx, 0f, 1f, Pct(st.VolSfx)); if (v != st.VolSfx) { st.VolSfx = v; changed = true; }
                v = BestieUiKit.SliderRow(row(3), BestieLoc.T("set_voice"), st.VolVoice, 0f, 1f, Pct(st.VolVoice)); if (v != st.VolVoice) { st.VolVoice = v; changed = true; }
                GUI.Label(row(4), BestieLoc.T("set_voice_note"), BestieUiKit.Small);
                break;
            }
            case 1:
            {
                GUI.Label(new Rect(row(0).x, row(0).y, row(0).width * 0.3f, row(0).height), BestieLoc.T("set_quality"), BestieUiKit.H2);
                int q = BestieUiKit.Options(new Rect(row(0).x + row(0).width * 0.32f, row(0).y, row(0).width * 0.68f, row(0).height), new[] { BestieLoc.T("q_low"), BestieLoc.T("q_mid"), BestieLoc.T("q_high") }, st.Quality);
                if (q != st.Quality) { st.Quality = q; changed = true; }
                bool b = BestieUiKit.Toggle(row(1), BestieLoc.T("set_shadows"), st.Shadows); if (b != st.Shadows) { st.Shadows = b; changed = true; }
                b = BestieUiKit.Toggle(row(2), BestieLoc.T("set_particles"), st.Particles); if (b != st.Particles) { st.Particles = b; changed = true; }
                float v = BestieUiKit.SliderRow(row(3), BestieLoc.T("set_view"), st.ViewDistance, 0.85f, 1.2f, Pct(st.ViewDistance)); if (!Mathf.Approximately(v, st.ViewDistance)) { st.ViewDistance = v; changed = true; }
                GUI.Label(new Rect(row(4).x, row(4).y, row(4).width * 0.3f, row(4).height), BestieLoc.T("set_resolution"), BestieUiKit.H2);
                int rr = BestieUiKit.Options(new Rect(row(4).x + row(4).width * 0.32f, row(4).y, row(4).width * 0.68f, row(4).height), new[] { "50%", "75%", "100%" }, st.ResolutionIndex);
                if (rr != st.ResolutionIndex) { st.ResolutionIndex = rr; changed = true; }
                GUI.Label(row(5), BestieLoc.T("set_res_note"), BestieUiKit.Small);
                break;
            }
            case 2:
            {
                GUI.Label(new Rect(row(0).x, row(0).y, row(0).width * 0.3f, row(0).height), BestieLoc.T("set_fps"), BestieUiKit.H2);
                int f = BestieUiKit.Options(new Rect(row(0).x + row(0).width * 0.32f, row(0).y, row(0).width * 0.68f, row(0).height), new[] { "30", "60", "90", "120" }, st.FpsIndex);
                if (f != st.FpsIndex)
                {
                    if (st.FpsSupported(f)) { st.FpsIndex = f; changed = true; perfNote = ""; }
                    else perfNote = BestieLoc.T("set_fps_unsupported");
                }
                bool b = BestieUiKit.Toggle(row(1), BestieLoc.T("set_powersaver"), st.PowerSaver); if (b != st.PowerSaver) { st.PowerSaver = b; changed = true; }
                GUI.Label(row(2), BestieLoc.T("set_powersaver_note"), BestieUiKit.Small);
                GUI.Label(row(3), BestieLoc.Tf("set_fps_current", st.EffectiveFps, Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value)), BestieUiKit.H2);
                if (perfNote.Length > 0) GUI.Label(row(4), perfNote, BestieUiKit.Small);
                break;
            }
            case 3:
            {
                sub = BestieUiKit.Options(new Rect(row(0).x, row(0).y, row(0).width, row(0).height), new[] { BestieLoc.T("sub_touch"), BestieLoc.T("sub_keys") }, sub);
                if (sub == 0)
                {
                    float v = BestieUiKit.SliderRow(row(1), BestieLoc.T("set_btn_size"), st.ButtonScale, 0.8f, 1.4f, Pct(st.ButtonScale)); if (!Mathf.Approximately(v, st.ButtonScale)) { st.ButtonScale = v; changed = true; }
                    v = BestieUiKit.SliderRow(row(2), BestieLoc.T("set_offx"), st.OffsetX, -60f, 80f, Mathf.RoundToInt(st.OffsetX).ToString()); if (!Mathf.Approximately(v, st.OffsetX)) { st.OffsetX = v; changed = true; }
                    v = BestieUiKit.SliderRow(row(3), BestieLoc.T("set_offy"), st.OffsetY, -40f, 80f, Mathf.RoundToInt(st.OffsetY).ToString()); if (!Mathf.Approximately(v, st.OffsetY)) { st.OffsetY = v; changed = true; }
                    v = BestieUiKit.SliderRow(row(4), BestieLoc.T("set_stick"), st.StickSensitivity, 0.6f, 1.6f, Pct(st.StickSensitivity)); if (!Mathf.Approximately(v, st.StickSensitivity)) { st.StickSensitivity = v; changed = true; }
                    bool b = BestieUiKit.Toggle(row(5), BestieLoc.T("set_lefthand"), st.LeftHanded); if (b != st.LeftHanded) { st.LeftHanded = b; changed = true; }
                }
                else DrawKeys(st, row, ref changed);
                break;
            }
            case 4:
            {
                Rect r0 = row(0), r1 = row(1), r2 = row(2);
                float half = (c.width - 36f) * 0.5f;
                bool b;
                b = BestieUiKit.Toggle(new Rect(r0.x, r0.y, half, r0.height), BestieLoc.T("set_vibration"), st.Vibration); if (b != st.Vibration) { st.Vibration = b; changed = true; }
                b = BestieUiKit.Toggle(new Rect(r0.x + half + 12f, r0.y, half, r0.height), BestieLoc.T("set_aim"), st.AimAssist); if (b != st.AimAssist) { st.AimAssist = b; changed = true; }
                b = BestieUiKit.Toggle(new Rect(r1.x, r1.y, half, r1.height), BestieLoc.T("set_dmgnum"), st.DamageNumbers); if (b != st.DamageNumbers) { st.DamageNumbers = b; changed = true; }
                b = BestieUiKit.Toggle(new Rect(r1.x + half + 12f, r1.y, half, r1.height), BestieLoc.T("set_bars"), st.EnemyBars); if (b != st.EnemyBars) { st.EnemyBars = b; changed = true; }
                b = BestieUiKit.Toggle(new Rect(r2.x, r2.y, half, r2.height), BestieLoc.T("set_cooldowns"), st.ShowCooldowns); if (b != st.ShowCooldowns) { st.ShowCooldowns = b; changed = true; }
                b = BestieUiKit.Toggle(new Rect(r2.x + half + 12f, r2.y, half, r2.height), BestieLoc.T("set_hints"), st.Hints); if (b != st.Hints) { st.Hints = b; changed = true; }
                GUI.Label(row(3), BestieLoc.T("set_gameplay_note"), BestieUiKit.Small);
                break;
            }
            case 5:
            {
                GUI.Label(new Rect(row(0).x, row(0).y, row(0).width * 0.3f, row(0).height), BestieLoc.T("set_textsize"), BestieUiKit.H2);
                int ts = BestieUiKit.Options(new Rect(row(0).x + row(0).width * 0.32f, row(0).y, row(0).width * 0.68f, row(0).height),
                    new[] { BestieLoc.T("ts_small"), BestieLoc.T("ts_normal"), BestieLoc.T("ts_large"), BestieLoc.T("ts_xl") }, st.TextSize);
                if (ts != st.TextSize) { st.TextSize = ts; changed = true; }
                bool b = BestieUiKit.Toggle(row(1), BestieLoc.T("set_contrast"), st.HighContrast); if (b != st.HighContrast) { st.HighContrast = b; changed = true; }
                GUI.Label(new Rect(row(2).x, row(2).y, row(2).width * 0.3f, row(2).height), BestieLoc.T("set_colorblind"), BestieUiKit.H2);
                int cb = BestieUiKit.Options(new Rect(row(2).x + row(2).width * 0.32f, row(2).y, row(2).width * 0.68f, row(2).height),
                    new[] { BestieLoc.T("cb_off"), BestieLoc.T("cb_prot"), BestieLoc.T("cb_deut"), BestieLoc.T("cb_trit") }, (int)st.Colorblind);
                if (cb != (int)st.Colorblind) { st.Colorblind = (BestieColorblind)cb; changed = true; }
                GUI.Label(new Rect(row(3).x, row(3).y, row(3).width * 0.3f, row(3).height), BestieLoc.T("cb_sample"), BestieUiKit.H2);
                BestieUiKit.Fill(new Rect(row(3).x + row(3).width * 0.32f, row(3).y + 8f, 90f, 34f), BestieSettings.FriendColor);
                BestieUiKit.Fill(new Rect(row(3).x + row(3).width * 0.32f + 100f, row(3).y + 8f, 90f, 34f), BestieSettings.EnemyColor);
                break;
            }
            default:
            {
                GUI.Label(row(0), BestieLoc.T("set_language"), BestieUiKit.H2);
                int cur = (int)BestieLoc.Current;
                int sel = BestieUiKit.Options(new Rect(row(1).x, row(1).y, row(1).width, 64f), BestieLoc.LanguageNames, cur);
                if (sel != cur) { BestieLoc.Current = (BestieLang)sel; changed = true; }
                break;
            }
        }
        if (changed) st.Changed();
    }

    private void DrawKeys(BestieSettings st, System.Func<int, Rect> row, ref bool changed)
    {
        Event e = Event.current;
        if (rebind >= 0 && e.type == EventType.KeyDown && e.keyCode != KeyCode.None)
        {
            if (e.keyCode != KeyCode.Escape) { st.Keys[rebind] = e.keyCode; changed = true; }
            rebind = -1;
            e.Use();
        }
        for (int i = 0; i < BestieSettings.KeyCount; i++)
        {
            int col = i % 2, rw = 1 + i / 2;
            Rect r = row(rw);
            float half = (r.width - 12f) * 0.5f;
            Rect cell = new Rect(r.x + col * (half + 12f), r.y, half, r.height);
            GUI.Label(new Rect(cell.x, cell.y, cell.width * 0.5f, cell.height), BestieLoc.T(KeyNames[i]), BestieUiKit.H2);
            string txt = rebind == i ? BestieLoc.T("key_press") : st.Keys[i].ToString();
            if (BestieUiKit.Button(new Rect(cell.x + cell.width * 0.5f, cell.y + 2f, cell.width * 0.5f, cell.height - 4f), txt, rebind == i ? BestieUiKit.BtnSel : BestieUiKit.Btn)) rebind = i;
        }
        Rect rr = row(4);
        if (BestieUiKit.Button(new Rect(rr.x, rr.y, rr.width * 0.4f, rr.height), BestieLoc.T("key_reset"), BestieUiKit.Btn)) { st.ResetKeys(); rebind = -1; }
        GUI.Label(new Rect(rr.x + rr.width * 0.42f, rr.y, rr.width * 0.58f, rr.height), BestieLoc.T("key_note"), BestieUiKit.Small);
    }
}
