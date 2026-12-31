using UnityEngine;

// GameModeManager: modalita' scelta (salvata) usata dal pulsante GIOCA.
public class BestieGameModeManager
{
    public BestieModeId Selected(BestieGameManager gm) { return gm.Session.Mode; }

    public void Select(BestieGameManager gm, BestieModeId id)
    {
        gm.Session.Mode = id;
        gm.SaveSession();
    }
}

public class BestieModeScreen : BestieMenuScreen
{
    public BestieModeScreen() { TitleKey = "menu_modes"; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        float cw = (a.width - 32f) / 3f;
        for (int i = 0; i < 3; i++)
        {
            BestieMode mode = BestieDatabase.Modes[i];
            Rect c = new Rect(a.x + i * (cw + 16f), a.y, cw, a.height);
            BestieUiKit.Panel(c);
            float x = c.x + 14f, w = c.width - 28f, y = c.y + 8f;
            GUI.Label(new Rect(x, y, w, 62f), BestieLoc.T(mode.NameKey), BestieUiKit.H1Wrap); y += 62f;
            GUI.Label(new Rect(x, y, w, 22f), BestieLoc.T("lbl_status") + ": " + BestieLoc.T(mode.Complete ? "status_complete" : "status_beta"), BestieUiKit.H2); y += 28f;
            GUI.Label(new Rect(x, y, w, 118f), BestieLoc.T(mode.DescKey), BestieUiKit.Label); y += 122f;
            GUI.Label(new Rect(x, y, w, 20f), BestieLoc.T("lbl_missing"), BestieUiKit.H2); y += 22f;
            GUI.Label(new Rect(x, y, w, 90f), BestieLoc.T(mode.MissingKey), BestieUiKit.Small);

            bool sel = gm.Session.Mode == mode.Id;
            Rect b1 = new Rect(x, c.yMax - 114f, w, 48f);
            if (sel) GUI.Label(b1, BestieLoc.T("selected"), BestieUiKit.Center);
            else if (BestieUiKit.Button(b1, BestieLoc.T("select"), BestieUiKit.Btn)) { m.Modes.Select(gm, mode.Id); m.ShowToast(BestieLoc.T("selected") + ": " + BestieLoc.T(mode.NameKey)); }
            if (BestieUiKit.Button(new Rect(x, c.yMax - 58f, w, 50f), BestieLoc.T("play"), BestieUiKit.BtnGold))
            {
                m.Modes.Select(gm, mode.Id);
                gm.StartMatch(mode.Id, false);
            }
        }
    }
}

public class BestieTrainingScreen : BestieMenuScreen
{
    public BestieTrainingScreen() { TitleKey = "menu_train"; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        Rect p = new Rect(a.x + a.width * 0.5f - 340f, a.y + 10f, 680f, 390f);
        BestieUiKit.Panel(p);
        float x = p.x + 20f, w = p.width - 40f, y = p.y + 12f;
        GUI.Label(new Rect(x, y, w, 36f), BestieLoc.T("mode_train_n"), BestieUiKit.H1); y += 44f;
        GUI.Label(new Rect(x, y, w, 70f), BestieLoc.T("train_text"), BestieUiKit.Label); y += 78f;
        BestieCharacter ch = BestieDatabase.GetCharacter(gm.Session.CharacterId);
        BestieMap map = BestieDatabase.GetMap(gm.Session.MapId);
        GUI.Label(new Rect(x, y, w, 26f), BestieLoc.T("main_char") + ": " + BestieLoc.T(ch.NameKey), BestieUiKit.H2); y += 28f;
        GUI.Label(new Rect(x, y, w, 26f), BestieLoc.T("main_map") + ": " + BestieLoc.T(map.NameKey), BestieUiKit.H2); y += 34f;
        GUI.Label(new Rect(x, y, w, 60f), BestieLoc.T("train_info"), BestieUiKit.Small);
        if (BestieUiKit.Button(new Rect(x, p.yMax - 74f, w, 60f), BestieLoc.T("train_start"), BestieUiKit.BtnGold))
            gm.StartMatch(BestieModeId.Training, true);
    }
}
