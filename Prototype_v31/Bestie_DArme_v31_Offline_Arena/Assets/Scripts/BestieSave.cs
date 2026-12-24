using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BestieScoreEntry
{
    public string name;
    public int score;
    public int mode;
}

// Profilo del giocatore: salvato come JSON in PlayerPrefs (dati locali, pronti per un futuro account online).
[Serializable]
public class BestieProfile
{
    public string name = "";
    public int xp;
    public int matches, wins, losses, kills, finishers, deaths;
    public float playSeconds;
    public int[] winsPerMode = new int[4];
    public string dailyDate = "";
    public int[] dailyProgress = new int[3];
    public bool[] dailyDone = new bool[3];
    public int[] skinSelected = new int[5];
    public bool tutorialDone;
    public List<BestieScoreEntry> scores = new List<BestieScoreEntry>();
}

public static class BestieSave
{
    private const string Prefix = "bd_";

    public static int GetInt(string key, int def) { return PlayerPrefs.GetInt(Prefix + key, def); }
    public static void SetInt(string key, int v) { PlayerPrefs.SetInt(Prefix + key, v); }
    public static float GetFloat(string key, float def) { return PlayerPrefs.GetFloat(Prefix + key, def); }
    public static void SetFloat(string key, float v) { PlayerPrefs.SetFloat(Prefix + key, v); }
    public static bool GetBool(string key, bool def) { return PlayerPrefs.GetInt(Prefix + key, def ? 1 : 0) != 0; }
    public static void SetBool(string key, bool v) { PlayerPrefs.SetInt(Prefix + key, v ? 1 : 0); }
    public static string GetString(string key, string def) { return PlayerPrefs.GetString(Prefix + key, def); }
    public static void SetString(string key, string v) { PlayerPrefs.SetString(Prefix + key, v); }
    public static void Flush() { PlayerPrefs.Save(); }

    public static BestieProfile LoadProfile()
    {
        BestieProfile p = null;
        string json = PlayerPrefs.GetString(Prefix + "profile", "");
        if (json.Length > 0)
        {
            try { p = JsonUtility.FromJson<BestieProfile>(json); }
            catch (Exception) { p = null; }
        }
        if (p == null) p = new BestieProfile();
        if (p.winsPerMode == null || p.winsPerMode.Length != 4) p.winsPerMode = new int[4];
        if (p.dailyProgress == null || p.dailyProgress.Length != 3) p.dailyProgress = new int[3];
        if (p.dailyDone == null || p.dailyDone.Length != 3) p.dailyDone = new bool[3];
        if (p.skinSelected == null || p.skinSelected.Length != 5) p.skinSelected = new int[5];
        if (p.scores == null) p.scores = new List<BestieScoreEntry>();
        if (p.dailyDate == null) p.dailyDate = "";
        return p;
    }

    public static void SaveProfile(BestieProfile p)
    {
        PlayerPrefs.SetString(Prefix + "profile", JsonUtility.ToJson(p));
        PlayerPrefs.Save();
    }
}
