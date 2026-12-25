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
    public BestieCharacterScreen() { TitleKey = "menu_chars"; ShowsPreview = true; PreviewAnchor = 0.17f; }

    public override void OnEnter(BestieMainMenu m) { m.RefreshPreview(); }

    private static void MiniBar(float x, float y, float w, string label, float v01, string text)
    {
        GUI.Label(new Rect(x, y, w, 18f), label + " " + text, BestieUiKit.Small);
        BestieUiKit.Fill(new Rect(x, y + 19f, w, 7f), new Color(0.14f, 0.1f, 0.1f));
        BestieUiKit.Fill(new Rect(x + 1f, y + 20f, (w - 2f) * Mathf.Clamp01(v01), 5f), BestieUiKit.Gold);
    }

    // Scheda abilita': icona, nome, tipo, descrizione e dati (danno, distanza, area, preparazione, canale, ricarica).
    private static void AbilityCard(Rect r, BestieAbility ab)
    {
        BestieUiKit.Fill(r, new Color(0.10f, 0.08f, 0.09f, 0.9f));
        GUI.color = BestieUiKit.Gold;
        GUI.DrawTexture(new Rect(r.x + 6f, r.y + 8f, 40f, 40f), BestieIcons.Get(ab));
        GUI.color = Color.white;
        float x = r.x + 54f, w = r.width - 60f;
        GUI.Label(new Rect(x, r.y + 2f, w, 18f), BestieLoc.T(ab.NameKey) + "  [" + BestieAbilityPreview.TypeName(ab) + "]", BestieUiKit.SmallBold);
        GUI.Label(new Rect(x, r.y + 19f, w, 18f), BestieAbilityPreview.Description(ab), BestieUiKit.Small);
        GUI.Label(new Rect(x, r.y + 38f, w, 16f), BestieAbilityPreview.StatsLine(ab), BestieUiKit.Tiny);
    }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        BestieGameManager gm = m.Game;
        BestieCharacterSelection cs = m.Characters;
        float tw = (a.width - 24f) / 5f;
        for (int i = 0; i < 5; i++)
        {
            string label = BestieLoc.T(BestieDatabase.Characters[i].NameKey) + (cs.IsSelected(gm, i) ? "  *" : "");
            if (BestieUiKit.Button(new Rect(a.x + i * (tw + 6f), a.y, tw, 46f), label, cs.ViewIndex == i ? BestieUiKit.BtnSel : BestieUiKit.Btn))
            { cs.ViewIndex = i; m.RefreshPreview(); }
        }

        float top = a.y + 54f, hgt = a.height - 54f;
        Rect pv = new Rect(a.x, top, 290f, hgt);
        Event e = Event.current;
        if (e.type == EventType.MouseDrag && pv.Contains(e.mousePosition)) m.Backdrop.AddYaw(e.delta.x * 0.8f);
        GUI.Label(new Rect(pv.x, pv.yMax - 32f, pv.width, 30f), BestieLoc.T("hint_rotate"), BestieUiKit.Small);

        BestieCharacter ch = cs.View;
        BestieWeapon[] ws = BestieWeaponDatabase.ForCharacter(ch.Id);
        BestieWeapon cur = BestieWeaponDatabase.Get(BestieWeaponSelection.Get(ch.Id));
        Rect p = new Rect(a.x + 300f, top, a.width - 300f, hgt);
        BestieUiKit.Panel(p);
        float x = p.x + 12f, w = p.width - 24f, y = p.y + 6f;

        GUI.Label(new Rect(x, y, w * 0.58f, 28f), BestieLoc.T(ch.NameKey), BestieUiKit.H2);
        GUI.Label(new Rect(x + w * 0.58f, y + 4f, w * 0.42f, 24f), BestieLoc.T("lbl_role") + ": " + BestieLoc.T(ch.RoleKey), BestieUiKit.Small);
        y += 28f;
        GUI.Label(new Rect(x, y, w, 32f), BestieLoc.T(ch.DescKey), BestieUiKit.Small); y += 32f;

        // Statistiche del personaggio con le modifiche dell'arma scelta.
        float bw = (w - 16f) / 3f;
        float d1 = ch.ComboDamage(0) * cur.DamageMult;
        MiniBar(x, y, bw, BestieLoc.T("lbl_hp"), ch.MaxHealth / 140f, ch.MaxHealth.ToString("0"));
        MiniBar(x + bw + 8f, y, bw, BestieLoc.T("lbl_speed"), ch.Speed / 5.5f, ch.Speed.ToString("0.0"));
        MiniBar(x + (bw + 8f) * 2f, y, bw, BestieLoc.T("lbl_damage"), d1 / 26f, d1.ToString("0"));
        y += 30f;

        // Le tre armi: la scelta si salva subito e cambia modello, statistiche e abilita'.
        GUI.Label(new Rect(x, y + 8f, 90f, 24f), BestieLoc.T("lbl_weapons"), BestieUiKit.SmallBold);
        float ww = (w - 96f - 12f) / 3f;
        for (int i = 0; i < ws.Length; i++)
        {
            bool sel = ws[i].Id == cur.Id;
            if (BestieUiKit.Button(new Rect(x + 96f + i * (ww + 6f), y, ww, 38f), BestieLoc.T(ws[i].NameKey), sel ? BestieUiKit.BtnSel : BestieUiKit.Btn) && !sel)
            {
                BestieWeaponSelection.Set(ch.Id, ws[i].Id);
                m.RefreshPreview();
            }
        }
        y += 42f;
        GUI.Label(new Rect(x, y, w, 16f), BestieLoc.T(cur.DescKey), BestieUiKit.Small);
        GUI.Label(new Rect(x, y + 16f, w, 16f), BestieAbilityPreview.WeaponStats(cur), BestieUiKit.Tiny);
        y += 36f;

        for (int i = 0; i < cur.Abilities.Length; i++)
            AbilityCard(new Rect(x, y + i * 58f, w, 56f), cur.Abilities[i]);

        Rect btn = new Rect(x, p.yMax - 42f, w, 36f);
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
