using UnityEngine;

// CharacterSelectionManager: personaggio mostrato nell'anteprima e personaggio confermato (salvato e usato in partita).
public class BestieCharacterSelection
{
    public int ViewIndex;
    public BestieCharacter View { get { return BestieDatabase.Characters[ViewIndex]; } }

    public void Load(BestieGameManager gm)
    {
        ViewIndex = gm != null ? BestieDatabase.CharacterIndex(gm.Session.CharacterId) : 0;
    }

    public bool IsSelected(BestieGameManager gm, int index)
    {
        return gm != null && gm.Session.CharacterId == BestieDatabase.Characters[index].Id;
    }

    // Conferma: la scelta viene salvata e BestieMatch la legge per creare il personaggio del giocatore.
    public void Confirm(BestieGameManager gm)
    {
        gm.Session.CharacterId = View.Id;
        gm.SaveSession();
    }
}

public class BestieCharacterScreen : BestieMenuScreen
{
    public BestieCharacterScreen() { TitleKey = "menu_chars"; ShowsPreview = true; PreviewAnchor = 0.40f; }

    public override void OnEnter(BestieMainMenu m) { m.RefreshPreview(); }

    private static void StatBar(float x, float y, float w, string label, float v01, string text)
    {
        GUI.Label(new Rect(x, y, 100f, 20f), label, BestieUiKit.Small);
        Rect bar = new Rect(x + 104f, y + 3f, w - 104f - 74f, 14f);
        BestieUiKit.Fill(bar, new Color(0.14f, 0.1f, 0.1f));
        BestieUiKit.Fill(new Rect(bar.x + 1f, bar.y + 1f, (bar.width - 2f) * Mathf.Clamp01(v01), bar.height - 2f), BestieUiKit.Gold);
        GUI.Label(new Rect(bar.xMax + 6f, y, 70f, 20f), text, BestieUiKit.Small);
    }

    public static string AbilityLine(BestieAbility ab)
    {
        string dmg = ab.Damage > 0f ? (ab.Ticks > 1 ? ab.Damage.ToString("0") + " x" + ab.Ticks : ab.Damage.ToString("0")) : "-";
        string s = BestieLoc.T("lbl_damage") + ": " + dmg;
        if (ab.Heal > 0f) s += "   " + BestieLoc.T("lbl_heal") + ": +" + ab.Heal.ToString("0");
        float dur = ab.Duration > 0f ? ab.Duration : ab.Invulnerable;
        if (dur > 0f) s += "   " + BestieLoc.T("lbl_duration") + ": " + dur.ToString("0.#") + BestieLoc.T("lbl_secs");
        s += "   " + BestieLoc.T("lbl_cooldown") + ": " + ab.Cooldown.ToString("0.#") + BestieLoc.T("lbl_secs");
        return s;
    }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        BestieCharacterSelection cs = m.Characters;
        float listW = 200f;
        for (int i = 0; i < BestieDatabase.Characters.Length; i++)
        {
            Rect r = new Rect(a.x, a.y + i * 84f, listW, 78f);
            string label = BestieLoc.T(BestieDatabase.Characters[i].NameKey) + (cs.IsSelected(gm, i) ? "  *" : "");
            if (BestieUiKit.Button(r, label, cs.ViewIndex == i ? BestieUiKit.BtnSel : BestieUiKit.Btn)) { cs.ViewIndex = i; m.RefreshPreview(); }
        }

        Rect pv = new Rect(a.x + listW + 10f, a.y, Mathf.Max(10f, a.width - listW - 470f), a.height);
        Event e = Event.current;
        if (e.type == EventType.MouseDrag && pv.Contains(e.mousePosition)) m.Backdrop.AddYaw(e.delta.x * 0.8f);
        GUI.Label(new Rect(pv.x, pv.yMax - 30f, pv.width, 26f), BestieLoc.T("hint_rotate"), BestieUiKit.Center);

        BestieCharacter ch = cs.View;
        Rect p = new Rect(a.xMax - 440f, a.y, 440f, a.height);
        BestieUiKit.Panel(p);
        float x = p.x + 14f, w = p.width - 28f, y = p.y + 8f;
        GUI.Label(new Rect(x, y, w, 34f), BestieLoc.T(ch.NameKey), BestieUiKit.H1); y += 34f;
        GUI.Label(new Rect(x, y, w, 24f), BestieLoc.T("lbl_role") + ": " + BestieLoc.T(ch.RoleKey), BestieUiKit.H2); y += 26f;
        GUI.Label(new Rect(x, y, w, 44f), BestieLoc.T(ch.DescKey), BestieUiKit.Small); y += 44f;
        string combo = Mathf.Round(ch.ComboDamage(0)).ToString("0") + "/" + Mathf.Round(ch.ComboDamage(1)).ToString("0") + "/" + Mathf.Round(ch.ComboDamage(2)).ToString("0");
        StatBar(x, y, w, BestieLoc.T("lbl_hp"), ch.MaxHealth / 140f, ch.MaxHealth.ToString("0")); y += 22f;
        StatBar(x, y, w, BestieLoc.T("lbl_speed"), ch.Speed / 5.5f, ch.Speed.ToString("0.0")); y += 22f;
        StatBar(x, y, w, BestieLoc.T("lbl_damage"), ch.BaseDamage / 22f, combo); y += 26f;
        GUI.Label(new Rect(x, y, w, 22f), BestieLoc.T("lbl_abilities"), BestieUiKit.H2); y += 22f;
        for (int i = 0; i < ch.Abilities.Length; i++)
        {
            BestieAbility ab = ch.Abilities[i];
            GUI.Label(new Rect(x, y, w, 18f), (i + 1).ToString() + ". " + BestieLoc.T(ab.NameKey) + " - " + BestieLoc.T(ab.InfoKey), BestieUiKit.Small);
            GUI.Label(new Rect(x + 12f, y + 17f, w - 12f, 18f), AbilityLine(ab), BestieUiKit.Small);
            y += 36f;
        }
        GUI.Label(new Rect(x, y, w, 30f), BestieLoc.T("lbl_strengths") + ": " + BestieLoc.T(ch.StrengthKey), BestieUiKit.Small); y += 30f;
        GUI.Label(new Rect(x, y, w, 30f), BestieLoc.T("lbl_weak") + ": " + BestieLoc.T(ch.WeaknessKey), BestieUiKit.Small);

        Rect btn = new Rect(p.x + 14f, p.yMax - 58f, w, 48f);
        if (cs.IsSelected(gm, cs.ViewIndex)) GUI.Label(btn, BestieLoc.T("selected"), BestieUiKit.Center);
        else if (BestieUiKit.Button(btn, BestieLoc.T("select"), BestieUiKit.BtnGold)) { cs.Confirm(gm); m.ShowToast(BestieLoc.T("selected") + ": " + BestieLoc.T(ch.NameKey)); }
    }
}

// Collezione e skin: ogni personaggio ha 3 skin (solo colori) che si sbloccano salendo di livello. Nessun acquisto.
public class BestieCollectionScreen : BestieMenuScreen
{
    public BestieCollectionScreen() { TitleKey = "menu_coll"; ShowsPreview = true; PreviewAnchor = 0.33f; }

    public override void OnEnter(BestieMainMenu m) { m.RefreshPreview(); }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        BestieCharacterSelection cs = m.Characters;
        float tw = (a.width - 4f * 6f) / 5f;
        for (int i = 0; i < 5; i++)
        {
            Rect r = new Rect(a.x + i * (tw + 6f), a.y, tw, 52f);
            if (BestieUiKit.Button(r, BestieLoc.T(BestieDatabase.Characters[i].NameKey), cs.ViewIndex == i ? BestieUiKit.BtnSel : BestieUiKit.Btn)) { cs.ViewIndex = i; m.RefreshPreview(); }
        }

        Rect pv = new Rect(a.x, a.y + 60f, a.width - 450f, a.height - 60f);
        Event e = Event.current;
        if (e.type == EventType.MouseDrag && pv.Contains(e.mousePosition)) m.Backdrop.AddYaw(e.delta.x * 0.8f);
        GUI.Label(new Rect(pv.x, pv.yMax - 30f, pv.width, 26f), BestieLoc.T("hint_rotate"), BestieUiKit.Center);

        Rect p = new Rect(a.xMax - 440f, a.y + 60f, 440f, a.height - 60f);
        BestieUiKit.Panel(p);
        GUI.Label(new Rect(p.x + 14f, p.y + 8f, p.width - 28f, 34f), BestieLoc.T(cs.View.NameKey), BestieUiKit.H1);
        GUI.Label(new Rect(p.x + 14f, p.y + 44f, p.width - 28f, 24f), BestieLoc.Tf("main_level", gm.Level), BestieUiKit.H2);
        for (int s = 0; s < 3; s++)
        {
            Rect r = new Rect(p.x + 14f, p.y + 80f + s * 84f, p.width - 28f, 76f);
            bool unlocked = gm.Level >= BestieDatabase.SkinUnlockLevel[s];
            bool chosen = gm.SelectedSkin(cs.ViewIndex) == s;
            BestieUiKit.Fill(new Rect(r.x, r.y, 30f, r.height), cs.View.SkinColors[s]);
            string text = BestieLoc.T(BestieDatabase.SkinKeys[s]) + "\n" +
                (unlocked ? (chosen ? BestieLoc.T("selected") : BestieLoc.T("lbl_unlocked")) : BestieLoc.Tf("lbl_unlock_level", BestieDatabase.SkinUnlockLevel[s]));
            GUIStyle style = !unlocked ? BestieUiKit.BtnOff : (chosen ? BestieUiKit.BtnSel : BestieUiKit.Btn);
            if (BestieUiKit.Button(new Rect(r.x + 36f, r.y, r.width - 36f, r.height), text, style) && unlocked)
            {
                gm.Profile.skinSelected[cs.ViewIndex] = s;
                gm.SaveProfile();
                m.RefreshPreview();
            }
        }
        GUI.Label(new Rect(p.x + 14f, p.yMax - 64f, p.width - 28f, 56f), BestieLoc.T("coll_note"), BestieUiKit.Small);
    }
}
