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
        Check("combo Orso 20/25/35", Mathf.Approximately(orso.ComboDamage(0), 20f) && Mathf.Approximately(orso.ComboDamage(1), 25f) && Mathf.Approximately(orso.ComboDamage(2), 35f));
        Check("terzo colpo con portata maggiore", orso.Range[2] > orso.Range[0]);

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
        "stat", "mis", "lead", "lbl", "status", "btn", "obs", "train", "coll", "prof", "cred", "main", "hint", "profile"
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
            foreach (BestieAbility a in c.Abilities) { keys.Add(a.NameKey); keys.Add(a.InfoKey); }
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
