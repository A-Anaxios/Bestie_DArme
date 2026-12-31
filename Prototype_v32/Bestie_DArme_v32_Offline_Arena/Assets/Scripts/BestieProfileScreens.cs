using UnityEngine;

public class BestieProfileScreen : BestieMenuScreen
{
    private int tab;
    public BestieProfileScreen() { TitleKey = "menu_prof"; }

    private static void Line(Rect r, string label, string value)
    {
        GUI.Label(new Rect(r.x, r.y, r.width * 0.6f, r.height), label, BestieUiKit.H2);
        GUI.Label(new Rect(r.x + r.width * 0.6f, r.y, r.width * 0.4f, r.height), value, BestieUiKit.H2);
    }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        BestieProfile p = gm.Profile;
        tab = BestieUiKit.Options(new Rect(a.x, a.y, a.width, 46f), new[] { BestieLoc.T("tab_profile"), BestieLoc.T("tab_stats"), BestieLoc.T("tab_missions") }, tab);
        Rect panel = new Rect(a.x, a.y + 54f, a.width, a.height - 54f);
        BestieUiKit.Panel(panel);
        float x = panel.x + 20f, w = panel.width - 40f, y = panel.y + 14f;

        if (tab == 0)
        {
            GUI.Label(new Rect(x, y, 160f, 44f), BestieLoc.T("lbl_name"), BestieUiKit.H2);
            string n = GUI.TextField(new Rect(x + 170f, y, 340f, 44f), p.name, 14, BestieUiKit.Field);
            if (n != p.name) { p.name = n; gm.SaveProfile(); }
            y += 62f;
            int level = gm.Level;
            int lo = BestieGameManager.XpForLevel(level), hi = BestieGameManager.XpForLevel(level + 1);
            GUI.Label(new Rect(x, y, w, 30f), BestieLoc.T("lbl_level") + " " + level.ToString(), BestieUiKit.H1); y += 40f;
            Rect bar = new Rect(x, y, Mathf.Min(w, 520f), 22f);
            BestieUiKit.Fill(bar, new Color(0.14f, 0.1f, 0.1f));
            BestieUiKit.Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * Mathf.Clamp01((p.xp - lo) / (float)Mathf.Max(1, hi - lo)), bar.height - 4f), BestieUiKit.Gold);
            y += 28f;
            GUI.Label(new Rect(x, y, w, 26f), BestieLoc.T("lbl_xp") + ": " + p.xp.ToString() + " / " + hi.ToString(), BestieUiKit.H2); y += 44f;
            GUI.Label(new Rect(x, y, w, 80f), BestieLoc.T("prof_note"), BestieUiKit.Small);
        }
        else if (tab == 1)
        {
            int secs = Mathf.FloorToInt(p.playSeconds);
            string time = (secs / 3600).ToString() + "h " + ((secs % 3600) / 60).ToString() + "m";
            float rh = 34f;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_matches"), p.matches.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_wins"), p.wins.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_losses"), p.losses.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_kills"), p.kills.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_finishers"), p.finishers.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_deaths"), p.deaths.ToString()); y += rh;
            Line(new Rect(x, y, w, rh), BestieLoc.T("stat_time"), time); y += rh;
            for (int i = 0; i < 3; i++)
            {
                Line(new Rect(x, y, w, rh), BestieLoc.T("stat_mode_wins") + " - " + BestieLoc.T(BestieDatabase.Modes[i].NameKey), p.winsPerMode[i].ToString());
                y += rh;
            }
        }
        else
        {
            gm.EnsureDaily();
            GUI.Label(new Rect(x, y, w, 40f), BestieLoc.T("mis_note"), BestieUiKit.Small); y += 44f;
            for (int i = 0; i < 3; i++)
            {
                int target = BestieGameManager.MissionTargets[i];
                int prog = p.dailyProgress[i];
                GUI.Label(new Rect(x, y, w * 0.55f, 30f), BestieLoc.T(BestieGameManager.MissionKeys[i]) + " (" + prog.ToString() + "/" + target.ToString() + ")", BestieUiKit.H2);
                Rect bar = new Rect(x + w * 0.58f, y + 6f, w * 0.25f, 18f);
                BestieUiKit.Fill(bar, new Color(0.14f, 0.1f, 0.1f));
                BestieUiKit.Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * Mathf.Clamp01(prog / (float)target), bar.height - 4f), p.dailyDone[i] ? new Color(0.3f, 0.8f, 0.35f) : BestieUiKit.Gold);
                GUI.Label(new Rect(x + w * 0.85f, y, w * 0.15f, 30f), p.dailyDone[i] ? BestieLoc.T("mis_done") : "+" + BestieGameManager.MissionRewardXp.ToString() + " XP", BestieUiKit.H2);
                y += 50f;
            }
        }
    }
}

public class BestieLeaderboardScreen : BestieMenuScreen
{
    private int tab;
    public BestieLeaderboardScreen() { TitleKey = "menu_lead"; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        string[] tabs = { BestieLoc.T(BestieDatabase.Modes[0].NameKey), BestieLoc.T(BestieDatabase.Modes[1].NameKey), BestieLoc.T(BestieDatabase.Modes[2].NameKey) };
        tab = BestieUiKit.Options(new Rect(a.x, a.y, a.width, 46f), tabs, tab);
        Rect panel = new Rect(a.x, a.y + 54f, a.width, a.height - 54f);
        BestieUiKit.Panel(panel);
        float x = panel.x + 24f, w = panel.width - 48f, y = panel.y + 14f;
        var top = gm.Leaderboard.Top((BestieModeId)tab, 5);
        if (top.Count == 0) GUI.Label(new Rect(x, y, w, 40f), BestieLoc.T("lead_empty"), BestieUiKit.Label);
        for (int i = 0; i < top.Count; i++)
        {
            GUI.Label(new Rect(x, y, 60f, 40f), "#" + (i + 1).ToString(), BestieUiKit.H1);
            GUI.Label(new Rect(x + 70f, y + 4f, w * 0.5f, 36f), top[i].name, BestieUiKit.H2);
            GUI.Label(new Rect(x + w * 0.6f, y + 4f, w * 0.3f, 36f), top[i].score.ToString(), BestieUiKit.H2);
            y += 46f;
        }
        GUI.Label(new Rect(x, panel.yMax - 70f, w, 56f), BestieLoc.T("lead_online_note"), BestieUiKit.Small);
    }
}

public class BestieCreditsScreen : BestieMenuScreen
{
    public BestieCreditsScreen() { TitleKey = "menu_cred"; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieUiKit.Panel(a);
        GUI.Label(new Rect(a.x + 30f, a.y + 18f, a.width - 60f, a.height - 36f), BestieLoc.T("cred_text"), BestieUiKit.Label);
    }
}
