using UnityEngine;

// MapSelectionManager: mappa mostrata nell'anteprima e mappa confermata (salvata e usata in partita).
public class BestieMapSelection
{
    public int ViewIndex;
    public BestieMap View { get { return BestieDatabase.Maps[ViewIndex]; } }

    public void Load(BestieGameManager gm)
    {
        ViewIndex = 0;
        if (gm == null) return;
        for (int i = 0; i < BestieDatabase.Maps.Length; i++) if (BestieDatabase.Maps[i].Id == gm.Session.MapId) ViewIndex = i;
    }

    public bool IsSelected(BestieGameManager gm, int index) { return gm != null && gm.Session.MapId == BestieDatabase.Maps[index].Id; }

    public void Confirm(BestieGameManager gm)
    {
        gm.Session.MapId = View.Id;
        gm.SaveSession();
    }
}

public class BestieMapScreen : BestieMenuScreen
{
    public BestieMapScreen() { TitleKey = "menu_maps"; }

    private static Color ObstacleColor(int kind)
    {
        switch (kind)
        {
            case 1: return new Color(0.15f, 0.45f, 0.18f);
            case 2: return new Color(0.55f, 0.55f, 0.6f);
            case 3: return new Color(0.5f, 0.85f, 1f);
            default: return new Color(0.5f, 0.48f, 0.44f);
        }
    }

    private static void DrawMiniMap(Rect r, BestieMap map)
    {
        BestieUiKit.Fill(r, map.Wall * 1.8f);
        Rect inner = new Rect(r.x + 8f, r.y + 8f, r.width - 16f, r.height - 16f);
        BestieUiKit.Fill(inner, map.Floor * 1.9f);
        float sx = inner.width / (2f * map.HalfX), sz = inner.height / (2f * map.HalfZ);
        for (int i = 0; i < map.Obstacles.Length; i++)
        {
            Vector4 o = map.Obstacles[i];
            float cx = inner.center.x + o.x * sx, cy = inner.center.y - o.y * sz, rr = o.z * sx * 1.2f;
            BestieUiKit.Fill(new Rect(cx - rr, cy - rr, rr * 2f, rr * 2f), ObstacleColor(Mathf.RoundToInt(o.w)));
        }
        for (int i = 0; i < 3; i++)
        {
            float x = i == 0 ? 0f : (i == 1 ? -3f : 3f);
            BestieUiKit.Fill(new Rect(inner.center.x + x * sx - 5f, inner.center.y + (map.HalfZ - 3.5f) * sz - 5f, 10f, 10f), BestieSettings.FriendColor);
            BestieUiKit.Fill(new Rect(inner.center.x + x * sx - 5f, inner.center.y - (map.HalfZ - 3.5f) * sz - 5f, 10f, 10f), BestieSettings.EnemyColor);
        }
    }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        BestieMapSelection ms = m.Maps;
        float listW = 260f;
        for (int i = 0; i < BestieDatabase.Maps.Length; i++)
        {
            BestieMap mp = BestieDatabase.Maps[i];
            Rect r = new Rect(a.x, a.y + i * 104f, listW, 96f);
            string label = BestieLoc.T(mp.NameKey) + "\n" + BestieLoc.T(mp.Complete ? "status_complete" : "status_beta") + (ms.IsSelected(gm, i) ? "  *" : "");
            if (BestieUiKit.Button(r, label, ms.ViewIndex == i ? BestieUiKit.BtnSel : BestieUiKit.Btn)) ms.ViewIndex = i;
        }

        BestieMap map = ms.View;
        Rect p = new Rect(a.x + listW + 16f, a.y, a.width - listW - 16f, a.height);
        BestieUiKit.Panel(p);
        Rect mm = new Rect(p.x + 14f, p.y + 12f, 300f, 220f);
        DrawMiniMap(mm, map);
        GUI.Label(new Rect(mm.x, mm.yMax + 2f, mm.width, 20f), BestieLoc.T("lbl_preview"), BestieUiKit.Small);

        float x = mm.xMax + 16f, w = p.xMax - x - 14f, y = p.y + 8f;
        GUI.Label(new Rect(x, y, w, 36f), BestieLoc.T(map.NameKey), BestieUiKit.H1); y += 38f;
        GUI.Label(new Rect(x, y, w, 70f), BestieLoc.T(map.DescKey), BestieUiKit.Label); y += 74f;
        GUI.Label(new Rect(x, y, w, 22f), BestieLoc.T("lbl_status") + ": " + BestieLoc.T(map.Complete ? "status_complete" : "status_beta"), BestieUiKit.H2); y += 26f;
        GUI.Label(new Rect(x, y, w, 22f), BestieLoc.T("lbl_size") + ": " + (map.HalfX * 2f).ToString("0") + " x " + (map.HalfZ * 2f).ToString("0"), BestieUiKit.H2); y += 26f;
        GUI.Label(new Rect(x, y, w, 40f), BestieLoc.T("lbl_obstacles") + ": " + map.Obstacles.Length.ToString() + " (" + BestieLoc.T(ObstacleKey(map)) + ")", BestieUiKit.H2);

        float by = p.y + 12f + 224f + 22f;
        GUI.Label(new Rect(p.x + 14f, by, p.width - 28f, 22f), BestieLoc.T("lbl_hazards") + ": " + BestieLoc.T(map.HazardKey), BestieUiKit.Small);
        GUI.Label(new Rect(p.x + 14f, by + 22f, p.width - 28f, 56f), BestieLoc.T(map.Complete ? "map_note_complete" : "map_note_beta"), BestieUiKit.Small);

        Rect b1 = new Rect(p.x + 14f, p.yMax - 66f, (p.width - 40f) * 0.5f, 54f);
        Rect b2 = new Rect(b1.xMax + 12f, b1.y, b1.width, 54f);
        if (ms.IsSelected(gm, ms.ViewIndex)) GUI.Label(b1, BestieLoc.T("selected"), BestieUiKit.Center);
        else if (BestieUiKit.Button(b1, BestieLoc.T("select"), BestieUiKit.Btn)) { ms.Confirm(gm); m.ShowToast(BestieLoc.T("selected") + ": " + BestieLoc.T(map.NameKey)); }
        if (BestieUiKit.Button(b2, BestieLoc.T("play"), BestieUiKit.BtnGold)) { ms.Confirm(gm); gm.StartMatch(gm.Session.Mode, false); }
    }

    private static string ObstacleKey(BestieMap map)
    {
        int kind = map.Obstacles.Length > 0 ? Mathf.RoundToInt(map.Obstacles[0].w) : 0;
        return kind == 1 ? "obs_tree" : (kind == 2 ? "obs_pillar" : (kind == 3 ? "obs_crystal" : "obs_cover"));
    }
}
