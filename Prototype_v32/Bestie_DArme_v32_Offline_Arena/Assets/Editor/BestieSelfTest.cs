#if UNITY_EDITOR
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using UnityEngine;

// Controlli automatici eseguiti all'inizio di ogni build (BestieBuild.BuildAndroid): se uno fallisce la build si ferma.
// Verificano dati, traduzioni, salvataggi (PlayerPrefs) e logica di base. NON sostituiscono una prova sul telefono:
// non provano disegno dei menu, tocco, scene a runtime.
public static class BestieSelfTest
{
    private static int passed, failed;

    private static void Check(string name, bool ok, string detail = "")
    {
        if (ok) { passed++; Debug.Log("[BestieSelfTest] PASS " + name); }
        else { failed++; Debug.LogError("[BestieSelfTest] FAIL " + name + " " + detail); }
    }

    public static bool RunAll()
    {
        passed = 0; failed = 0;
        Run("dati", TestDatabase);
        Run("traduzioni", TestLocalization);
        Run("salvataggi", TestPersistence);
        Run("logica", TestLogic);
        Run("combo", TestCombo);
        Run("armi e abilita'", TestWeapons);
        Run("cast", TestCast);
        Run("puntamento", TestTargeting);
        Debug.Log("[BestieSelfTest] RISULTATO: " + passed + " superati, " + failed + " falliti");
        return failed == 0;
    }

    private static void Run(string name, Action test)
    {
        try { test(); }
        catch (Exception e) { Check(name + " (eccezione)", false, e.GetType().Name + ": " + e.Message + " | " + e.StackTrace.Replace("\n", " <- ")); }
    }

    // ------------------------------------------------------------------ dati
    private static bool Free(BestieMap map, Vector3 p)
    {
        for (int i = 0; i < map.Obstacles.Length; i++)
        {
            float dx = p.x - map.Obstacles[i].x, dz = p.z - map.Obstacles[i].y;
            if (Mathf.Sqrt(dx * dx + dz * dz) < map.Obstacles[i].z + 0.55f + 0.2f) return false;
        }
        return Mathf.Abs(p.x) <= map.HalfX && Mathf.Abs(p.z) <= map.HalfZ;
    }

    private static void TestDatabase()
    {
        BestieCharacter[] cs = BestieDatabase.Characters;
        Check("5 personaggi", cs.Length == 5);
        HashSet<string> ids = new HashSet<string>();
        bool shape = true, abil = true, stats = true;
        foreach (BestieCharacter c in cs)
        {
            ids.Add(c.Id);
            shape &= c.Range.Length == 3 && c.Lockout.Length == 3 && c.MinDot.Length == 3 && c.SkinColors.Length == 3;
            stats &= c.MaxHealth > 0f && c.Speed > 0f && c.BaseDamage > 0f;
            abil &= c.Abilities.Length == 3;
            foreach (BestieAbility a in c.Abilities)
                abil &= a.Cooldown > 0f && a.Ticks >= 1 && (a.Kind != BestieAbilityKind.Zone || a.Range > 0f) && (a.Kind != BestieAbilityKind.Dash || a.Range > 0f);
        }
        Check("id personaggi unici", ids.Count == 5);
        Check("parametri combo e skin completi", shape);
        Check("vita, velocita' e danno positivi", stats);
        Check("3 abilita' valide per personaggio", abil);

        BestieCharacter orso = BestieDatabase.GetCharacter("orso");
        Check("combo Orso piatta 20/20/20", Mathf.Approximately(orso.ComboDamage(0), 20f) && Mathf.Approximately(orso.ComboDamage(1), 20f) && Mathf.Approximately(orso.ComboDamage(2), 20f));
        Check("i tre colpi hanno la stessa portata", Mathf.Approximately(orso.Range[2], orso.Range[0]) && Mathf.Approximately(orso.Range[1], orso.Range[0]));

        Check("4 mappe", BestieDatabase.Maps.Length == 4);
        Check("prima mappa completa", BestieDatabase.Maps[0].Complete);
        Check("4 modalita'", BestieDatabase.Modes.Length == 4);
        foreach (BestieMap m in BestieDatabase.Maps)
        {
            float hz = m.HalfZ, hx = m.HalfX;
            List<Vector3> pts = new List<Vector3>();
            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? 0f : (i == 1 ? -3f : 3f);
                pts.Add(new Vector3(x, 0f, -(hz - 3.5f)));
                pts.Add(new Vector3(x, 0f, hz - 3.5f));
            }
            pts.Add(new Vector3(0f, 0f, -(hz - 2.5f)));
            pts.Add(new Vector3(0f, 0f, -(hz - 6f)));
            pts.Add(new Vector3(-3.5f, 0f, -(hz - 5.5f)));
            pts.Add(new Vector3(3.5f, 0f, -(hz - 5.5f)));
            pts.Add(new Vector3(-(hx - 1.5f), 0f, hz - 1.5f));
            pts.Add(new Vector3(hx - 1.5f, 0f, hz - 1.5f));
            pts.Add(new Vector3(0f, 0f, hz - 1.5f));
            pts.Add(new Vector3(-(hx - 1.5f), 0f, 1f));
            pts.Add(new Vector3(hx - 1.5f, 0f, 1f));
            bool ok = true;
            foreach (Vector3 p in pts) ok &= Free(m, p);
            Check("punti di nascita liberi: " + m.Id, ok);
        }
    }

    // ------------------------------------------------------------------ traduzioni
    private static readonly string[] KeyPrefixes =
    {
        "menu", "tab", "set", "key", "ts", "cb", "q", "sub", "ab", "ch", "map", "mode", "skin", "hud", "pause", "res", "tip", "tut",
        "stat", "mis", "lead", "lbl", "status", "btn", "obs", "train", "coll", "prof", "cred", "main", "hint", "profile", "wp", "wa", "desc", "cast", "type"
    };

    // Esclude falsi positivi: "btn_scale" (chiave PlayerPrefs), "tip_" (chiave costruita a runtime) e le basi dei nomi
    // delle abilita' ("ab_orso1" diventa ab_orso1_n e ab_orso1_i, controllate dal database).
    private static void AddKey(HashSet<string> keys, string k)
    {
        if (k == "btn_scale" || k.EndsWith("_") || Regex.IsMatch(k, "^ab_[a-z]+[0-9]$")) return;
        keys.Add(k);
    }

    private static void TestLocalization()
    {
        HashSet<string> keys = new HashSet<string>();
        keys.Add("back"); keys.Add("select"); keys.Add("selected"); keys.Add("play"); keys.Add("loading"); keys.Add("on"); keys.Add("off");
        for (int i = 1; i <= 5; i++) keys.Add("tip_" + i);
        for (int i = 0; i <= 5; i++) keys.Add("tut_" + i);
        foreach (BestieCharacter c in BestieDatabase.Characters)
        {
            keys.Add(c.NameKey); keys.Add(c.DescKey); keys.Add(c.RoleKey); keys.Add(c.StrengthKey); keys.Add(c.WeaknessKey);
            foreach (BestieAbility a in c.Abilities) keys.Add(a.NameKey);
        }
        foreach (BestieWeapon w in BestieWeaponDatabase.All)
        {
            keys.Add(w.NameKey); keys.Add(w.DescKey);
            foreach (BestieAbility a in w.Abilities) keys.Add(a.NameKey);
        }
        foreach (BestieMap m in BestieDatabase.Maps) { keys.Add(m.NameKey); keys.Add(m.DescKey); keys.Add(m.HazardKey); }
        foreach (BestieMode m in BestieDatabase.Modes) { keys.Add(m.NameKey); keys.Add(m.DescKey); keys.Add(m.MissingKey); }
        foreach (string k in BestieDatabase.SkinKeys) keys.Add(k);
        foreach (string k in BestieGameManager.MissionKeys) keys.Add(k);

        // Chiavi usate nel codice: T("..."), Tf("...") e letterali con prefisso noto (array di chiavi).
        Regex call = new Regex("Tf?\\(\"([a-z0-9_]+)\"");
        Regex lit = new Regex("\"((" + string.Join("|", KeyPrefixes) + ")_[a-z0-9_]+)\"");
        foreach (string file in Directory.GetFiles("Assets/Scripts", "*.cs"))
        {
            if (file.EndsWith("BestieLoc.cs")) continue;
            string text = File.ReadAllText(file);
            foreach (Match mt in call.Matches(text)) AddKey(keys, mt.Groups[1].Value);
            foreach (Match mt in lit.Matches(text)) AddKey(keys, mt.Groups[1].Value);
        }

        BestieLang saved = BestieLoc.Current;
        List<string> missing = new List<string>();
        List<string> badFormat = new List<string>();
        foreach (string k in keys)
        {
            string[] texts = new string[4];
            bool miss = false;
            for (int l = 0; l < 4; l++)
            {
                BestieLoc.Current = (BestieLang)l;
                texts[l] = BestieLoc.T(k);
                if (texts[l].Length == 0 || texts[l] == "[" + k + "]") { missing.Add(k + "@" + l); miss = true; break; }
            }
            if (miss) continue;
            int ph = texts[0].Split('{').Length;
            for (int l = 1; l < 4; l++) if (texts[l].Split('{').Length != ph) { badFormat.Add(k); break; }
        }
        BestieLoc.Current = saved;
        Check("tutte le chiavi presenti in 4 lingue (" + keys.Count + " chiavi)", missing.Count == 0, string.Join(", ", missing.ToArray()));
        Check("segnaposto coerenti tra le lingue", badFormat.Count == 0, string.Join(", ", badFormat.ToArray()));
        Check("quattro lingue distinte", BestieLoc.LanguageNames.Length == 4);
    }

    // ------------------------------------------------------------------ salvataggi
    private static void TestPersistence()
    {
        PlayerPrefs.DeleteAll();
        GameObject go = new GameObject("SelfTest");
        try
        {
            BestieSettings s = go.AddComponent<BestieSettings>();
            s.VolMusic = 0.33f; s.VolVoice = 0.12f; s.Quality = 2; s.Shadows = true; s.FpsIndex = 3; s.PowerSaver = true;
            s.LeftHanded = true; s.ButtonScale = 1.25f; s.OffsetX = 30f; s.TextSize = 3; s.HighContrast = true;
            s.Colorblind = BestieColorblind.Tritanopia; s.Keys[BestieSettings.KeyAttack] = KeyCode.K; s.EnemyBars = false;
            BestieLoc.Current = BestieLang.De;
            s.Save();

            s.VolMusic = 0f; s.VolVoice = 0f; s.Quality = 0; s.Shadows = false; s.FpsIndex = 0; s.PowerSaver = false;
            s.LeftHanded = false; s.ButtonScale = 1f; s.OffsetX = 0f; s.TextSize = 1; s.HighContrast = false;
            s.Colorblind = BestieColorblind.Off; s.Keys[BestieSettings.KeyAttack] = KeyCode.J; s.EnemyBars = true;
            BestieLoc.Current = BestieLang.It;
            s.Load();
            BestieLoc.Current = (BestieLang)BestieSave.GetInt("lang", 0);

            Check("impostazioni audio salvate e ricaricate", Mathf.Approximately(s.VolMusic, 0.33f) && Mathf.Approximately(s.VolVoice, 0.12f));
            Check("impostazioni grafica e prestazioni salvate", s.Quality == 2 && s.Shadows && s.FpsIndex == 3 && s.PowerSaver);
            Check("impostazioni controlli salvate", s.LeftHanded && Mathf.Approximately(s.ButtonScale, 1.25f) && Mathf.Approximately(s.OffsetX, 30f) && s.Keys[BestieSettings.KeyAttack] == KeyCode.K);
            Check("impostazioni accessibilita' e gameplay salvate", s.TextSize == 3 && s.HighContrast && s.Colorblind == BestieColorblind.Tritanopia && !s.EnemyBars);
            Check("lingua salvata", BestieLoc.Current == BestieLang.De);
            BestieLoc.Current = BestieLang.It;

            BestieWeaponSelection.Set("gufo", "gufo_tome");
            Check("arma selezionata salvata", BestieWeaponSelection.Get("gufo") == "gufo_tome" && BestieSave.GetString("weapon_gufo", "") == "gufo_tome");
            BestieWeaponSelection.Set("orso", "gufo_tome");
            Check("arma di un altro personaggio rifiutata", BestieWeaponSelection.Get("orso") == "orso_hammer");
            Check("arma predefinita senza scelta salvata", BestieWeaponSelection.Get("cervo") == "cervo_sword");

            BestieGameManager gm = go.AddComponent<BestieGameManager>();
            go.SendMessage("Awake");
            Check("GameManager inizializzato", BestieGameManager.Instance == gm && gm.Profile != null);
            gm.Session.CharacterId = "gufo"; gm.Session.Mode = BestieModeId.DefendKing; gm.Session.MapId = "ghiaccio";
            gm.SaveSession();
            Check("scelta personaggio/modalita'/mappa salvata",
                BestieSave.GetString("sel_char", "") == "gufo" && BestieSave.GetInt("sel_mode", -1) == (int)BestieModeId.DefendKing && BestieSave.GetString("sel_map", "") == "ghiaccio");

            BestieMatchResult r = new BestieMatchResult { Won = true, Duration = 100f, Kills = 10, Finishers = 3, Deaths = 0, Mode = BestieModeId.ThreeVsThree, Wave = 0 };
            gm.RecordMatch(r);
            BestieProfile p = BestieSave.LoadProfile();
            Check("statistiche salvate (partite, vittorie, nemici)", p.matches == 1 && p.wins == 1 && p.kills == 10 && p.finishers == 3);
            Check("missioni giornaliere completate", p.dailyDone[0] && p.dailyDone[1] && p.dailyDone[2] && gm.LastMissionsCompleted == 3);
            Check("XP e livello (300 XP = livello 2)", p.xp == 300 && gm.Level == 2 && gm.LastLevelUp);
            Check("classifica locale registrata", gm.Leaderboard.Top(BestieModeId.ThreeVsThree, 5).Count == 1 && gm.Leaderboard.Top(BestieModeId.ThreeVsThree, 5)[0].score == 1000 + 500 + 200);   // 10 nemici x100 + vittoria 500 + bonus tempo (300 - 100 s)
        }
        finally
        {
            BestieGameManager.Instance = null;
            UnityEngine.Object.DestroyImmediate(go);
            PlayerPrefs.DeleteAll();
            BestieLoc.Current = BestieLang.It;
        }
    }


    // ------------------------------------------------------------------ armi e abilita'
    private static void TestWeapons()
    {
        Check("15 armi", BestieWeaponDatabase.All.Length == 15);
        HashSet<string> wids = new HashSet<string>(), aids = new HashSet<string>();
        bool per = true, okParams = true;
        foreach (BestieCharacter c in BestieDatabase.Characters)
        {
            BestieWeapon[] ws = BestieWeaponDatabase.ForCharacter(c.Id);
            per &= ws.Length == 3;
            foreach (BestieWeapon w in ws)
            {
                wids.Add(w.Id);
                per &= w.Abilities.Length == 3 && w.DamageMult > 0f && w.LockoutMult > 0f;
                foreach (BestieAbility a in w.Abilities)
                {
                    aids.Add(a.Id);
                    okParams &= a.Cooldown > 0f && a.CastTime >= 0f && a.Ticks >= 1;
                    okParams &= a.Targeting == BestieTargeting.Self || a.Range > 0f;
                    okParams &= a.Targeting != BestieTargeting.Cone || a.ConeAngle > 0f;
                    okParams &= a.Targeting != BestieTargeting.Ground || (a.Radius > 0f && a.MinRange < a.Range);
                    okParams &= a.Kind != BestieAbilityKind.Line || a.Radius > 0f;
                    okParams &= a.Kind != BestieAbilityKind.Cone || a.ConeAngle > 0f;
                    okParams &= a.Ticks == 1 || a.Duration > 0f;
                }
            }
        }
        Check("3 armi per personaggio, 3 abilita' per arma", per);
        Check("id stabili e unici (15 armi, 45 abilita')", wids.Count == 15 && aids.Count == 45);
        Check("parametri delle abilita' coerenti (portata, area, cono, canale)", okParams);
        BestieAbility[] h = BestieLoadout.For("orso", "orso_hammer"), ax = BestieLoadout.For("orso", "orso_axe"), mu = BestieLoadout.For("orso", "orso_maul");
        Check("cambio arma aggiorna tutte e 3 le abilita'", h[0].Id != ax[0].Id && h[1].Id != ax[1].Id && h[2].Id != ax[2].Id && ax[0].Id != mu[0].Id);
        Check("abilita' di base del personaggio = prima arma", BestieDatabase.GetCharacter("orso").Abilities[0].Id == "orso_hammer_1");
        Check("testi di anteprima abilita' non vuoti", BestieAbilityPreview.Description(ax[1]).Length > 10 && BestieAbilityPreview.StatsLine(ax[1]).Length > 10 && BestieAbilityPreview.WeaponStats(BestieWeaponDatabase.Get("orso_maul")).Length > 5);
    }

    // ------------------------------------------------------------------ cast: rosso fino al completamento, poi verde
    private static BestieAbility TestAb(float cast, bool cancel, bool interrupt, BestieReleaseMode rel)
    {
        return new BestieAbility { Id = "t", CastTime = cast, CanCancel = cancel, Interruptible = interrupt, ReleaseMode = rel, Targeting = BestieTargeting.Ground, Range = 6f, MinRange = 1f, Radius = 2f, Cooldown = 1f };
    }

    private static void TestCast()
    {
        Color red = BestieAbilityIndicator.ColorFor(false, true), green = BestieAbilityIndicator.ColorFor(true, true), bad = BestieAbilityIndicator.ColorFor(true, false);
        Check("colori: rosso se non pronta, verde se pronta, rosso se bersaglio non valido", red.r > 0.9f && red.g < 0.3f && green.g > 0.9f && green.r < 0.3f && bad.r > 0.9f && bad.g < 0.3f);

        BestieCastState s = new BestieCastState();
        s.Begin(TestAb(1.5f, true, true, BestieReleaseMode.OnRelease));
        Check("cast 1,5 s: a 0,0 s rosso, avanzamento 0", !s.Ready && s.Progress01 == 0f && Mathf.Approximately(s.Remaining, 1.5f));
        s.Tick(0.5f);
        Check("cast: a 0,5 s ancora rosso (33%)", !s.Ready && Mathf.Abs(s.Progress01 - 0.3333f) < 0.01f);
        s.Tick(0.5f);
        Check("cast: a 1,0 s quasi completato, ancora rosso", !s.Ready && s.Remaining > 0.4f);
        Check("rilascio a 1,0 s annulla senza eseguire", s.Release(false) == BestieCastResult.Cancel);
        s.Begin(TestAb(1.5f, true, true, BestieReleaseMode.OnRelease));
        s.Tick(0.5f); s.Tick(0.5f); s.Tick(0.5f);
        Check("cast: a 1,5 s verde, pronta", s.Ready && Mathf.Approximately(s.Progress01, 1f));
        Check("rilascio da verde esegue", s.Release(false) == BestieCastResult.Execute);
        s.Begin(TestAb(1.5f, true, true, BestieReleaseMode.OnRelease));
        s.Tick(1.5f);
        Check("annullamento (dito riportato sul pulsante) anche da verde", s.Release(true) == BestieCastResult.Cancel);

        s.Begin(TestAb(0f, true, true, BestieReleaseMode.OnRelease));
        Check("abilita' senza cast time: subito pronta, rilascio esegue", s.Ready && s.Release(false) == BestieCastResult.Execute);

        s.Begin(TestAb(1f, false, true, BestieReleaseMode.OnRelease));
        Check("non annullabile: rilascio anticipato continua il cast", s.Release(false) == BestieCastResult.ContinueCasting && s.ReleasedEarly);
        Check("... ed esegue da sola al completamento", !s.Tick(0.5f) && s.Tick(0.6f));

        s.Begin(TestAb(1f, true, true, BestieReleaseMode.OnReady));
        Check("modalita' OnReady: esegue da sola al completamento", !s.Tick(0.5f) && s.Tick(0.6f));
        s.Begin(TestAb(0f, true, true, BestieReleaseMode.OnReady));
        Check("OnReady senza cast time: esegue al primo aggiornamento", s.Tick(0.01f));

        s.Begin(TestAb(1.5f, true, true, BestieReleaseMode.OnRelease));
        s.Tick(0.4f);
        Check("interruzione di un'abilita' interrompibile in preparazione", s.Interrupt() && !s.Active);
        s.Begin(TestAb(1.5f, true, false, BestieReleaseMode.OnRelease));
        s.Tick(0.4f);
        Check("abilita' non interrompibile: l'interruzione non ha effetto", !s.Interrupt() && s.Active);
        s.Begin(TestAb(1.5f, true, true, BestieReleaseMode.OnRelease));
        s.Tick(1.6f);
        Check("da verde il cast non si interrompe piu'", !s.Interrupt() && s.Ready);
    }

    // ------------------------------------------------------------------ puntamento: portata, aree, coni
    private static void TestTargeting()
    {
        Vector3 o = Vector3.zero, fwd = Vector3.forward;
        BestieAbility g = TestAb(1f, true, true, BestieReleaseMode.OnRelease);
        BestieAim a = BestieAbilityTargeting.FromDrag(g, o, fwd, new Vector2(0f, 3f), true, false, Vector3.zero, true);
        Check("area: trascinamento oltre il raggio limitato alla portata massima", Mathf.Approximately(a.Distance, 6f) && a.InRange && Mathf.Abs(a.Point.z - 6f) < 0.01f);
        a = BestieAbilityTargeting.FromDrag(g, o, fwd, new Vector2(0.01f, 0.01f), true, false, Vector3.zero, true);
        Check("area: mira minima rispetta la distanza minima", a.Distance >= 1f && a.Distance < 1.3f);
        a = BestieAbilityTargeting.FromPoint(g, o, fwd, new Vector3(0f, 0f, 20f));
        Check("mouse: punto oltre la portata -> fuori portata (non eseguibile), mira ferma al limite", !a.InRange && Mathf.Approximately(a.Distance, 6f));
        a = BestieAbilityTargeting.FromPoint(g, o, fwd, new Vector3(0f, 0f, 4f));
        Check("mouse: punto entro la portata valido", a.InRange && Mathf.Approximately(a.Distance, 4f));
        a = BestieAbilityTargeting.FromDrag(g, o, fwd, Vector2.zero, false, true, new Vector3(3f, 0f, 0f), true);
        Check("mira assistita: senza trascinamento punta al nemico vicino", a.Direction.x > 0.99f && Mathf.Approximately(a.Distance, 3f));

        BestieAbility d = new BestieAbility { Id = "d", Targeting = BestieTargeting.Direction, Range = 9f, Radius = 1f };
        a = BestieAbilityTargeting.FromDrag(d, o, fwd, new Vector2(1f, 0f), true, false, Vector3.zero, true);
        Check("direzionale: direzione dal trascinamento, lunghezza = portata massima", a.Direction.x > 0.99f && Mathf.Approximately(a.Distance, 9f) && a.HasDirection);
        BestieAbility sf = new BestieAbility { Id = "s", Targeting = BestieTargeting.Self, Radius = 3f };
        a = BestieAbilityTargeting.FromDrag(sf, o, fwd, new Vector2(1f, 1f), true, false, Vector3.zero, true);
        Check("senza puntamento: nessuna direzione richiesta, centro sul personaggio", !a.HasDirection && a.Point == o);
        Check("cono: dentro l'angolo e la portata", BestieAbilityTargeting.InCone(o, fwd, 4f, 90f, new Vector3(0f, 0f, 3f)));
        Check("cono: fuori dall'angolo", !BestieAbilityTargeting.InCone(o, fwd, 4f, 90f, new Vector3(3f, 0f, 0.5f)));
        Check("cono: oltre la portata", !BestieAbilityTargeting.InCone(o, fwd, 4f, 90f, new Vector3(0f, 0f, 5f)));
    }

    // ------------------------------------------------------------------ combo: tre colpi identici, terzo colpo solo estetico
    private static void TestCombo()
    {
        bool flat = true, same = true;
        foreach (BestieCharacter c in BestieDatabase.Characters)
        {
            flat &= Mathf.Approximately(c.ComboDamage(0), c.BaseDamage) && Mathf.Approximately(c.ComboDamage(1), c.BaseDamage) && Mathf.Approximately(c.ComboDamage(2), c.BaseDamage);
            same &= Mathf.Approximately(c.Range[0], c.Range[1]) && Mathf.Approximately(c.Range[1], c.Range[2])
                 && Mathf.Approximately(c.Lockout[0], c.Lockout[1]) && Mathf.Approximately(c.Lockout[1], c.Lockout[2])
                 && Mathf.Approximately(c.MinDot[0], c.MinDot[1]) && Mathf.Approximately(c.MinDot[1], c.MinDot[2]);
        }
        Check("combo: i tre colpi infliggono lo stesso danno (nessun moltiplicatore), per tutti i personaggi", flat);
        Check("combo: stessa portata, angolo e recupero nei tre colpi (terzo colpo solo estetico)", same);
        Check("combo: nessun campo ComboMult in BestieCharacter", typeof(BestieCharacter).GetField("ComboMult") == null);
        bool noRef = true;
        foreach (string file in Directory.GetFiles("Assets/Scripts", "*.cs"))
            if (File.ReadAllText(file).Contains("ComboMult")) noRef = false;
        Check("combo: nessun riferimento a ComboMult nel codice di gioco", noRef);
    }

    // ------------------------------------------------------------------ logica
    private static void TestLogic()
    {
        Check("livelli: 0 XP = 1, 100 = 2, 400 = 3", BestieGameManager.LevelFromXp(0) == 1 && BestieGameManager.LevelFromXp(100) == 2 && BestieGameManager.LevelFromXp(400) == 3);
        Check("limiti arena senza partita", BestieMatch.ClampToArena(new Vector3(99f, 0.8f, -99f)).x <= 10.5f);

        GameObject ag = new GameObject("SelfTestActor");
        try
        {
            BestieActor a = ag.AddComponent<BestieActor>();
            a.IsPlayer = true; a.MaxHealth = 100f; a.Health = 100f;
            Check("danno applicato", a.Damage(30f) && Mathf.Approximately(a.Health, 70f));
            a.Heal(50f);
            Check("cura limitata alla vita massima", Mathf.Approximately(a.Health, 100f));
            Check("morte a vita zero", a.Damage(500f) && a.IsDead);
            a.Heal(50f);
            Check("niente cura da morti", a.IsDead);
        }
        finally { UnityEngine.Object.DestroyImmediate(ag); }

        Check("texture procedurale della pietra", BestieProcTex.Stone() != null);
    }
}
#endif
