using System;
using UnityEngine;

public enum BestieState { Menu, Loading, Playing }

// Scelte fatte nel menu e lette dalla partita.
public class BestieSession
{
    public string CharacterId = "orso";
    public BestieModeId Mode = BestieModeId.ThreeVsThree;
    public BestieModeId ActiveMode = BestieModeId.ThreeVsThree;   // modalita' della partita in corso (puo' essere l'addestramento)
    public string MapId = "cortile";
    public bool TutorialRun;
}

public struct BestieMatchResult
{
    public bool Won;
    public float Duration;
    public int Kills, Finishers, Deaths, Wave;
    public BestieModeId Mode;
}

// GameManager: stato globale (sopravvive al cambio scena), sessione, profilo, XP, missioni giornaliere e risultati.
public class BestieGameManager : MonoBehaviour
{
    public static readonly string[] MissionKeys = { "mis_win", "mis_kills", "mis_finish" };
    public static readonly int[] MissionTargets = { 1, 10, 3 };
    public const int MissionRewardXp = 50;

    public static BestieGameManager Instance;

    public readonly BestieSession Session = new BestieSession();
    public BestieProfile Profile { get; private set; }
    public BestieState State = BestieState.Menu;
    public IBestieAccountService Account { get; private set; }
    public IBestieLeaderboardService Leaderboard { get; private set; }
    public IBestieMatchmakingService Matchmaking { get; private set; }
    public int LastXpGained, LastMissionsCompleted;
    public bool LastLevelUp;

    public int Level { get { return LevelFromXp(Profile.xp); } }
    public static int LevelFromXp(int xp) { return 1 + (int)Mathf.Floor(Mathf.Sqrt(Mathf.Max(0, xp) / 100f)); }
    public static int XpForLevel(int level) { return (level - 1) * (level - 1) * 100; }

    private void Awake()
    {
        Instance = this;
        Profile = BestieSave.LoadProfile();
        if (string.IsNullOrEmpty(Profile.name)) Profile.name = BestieLoc.T("profile_default_name");
        BestieLocalServices local = new BestieLocalServices(this);
        Account = local; Leaderboard = local; Matchmaking = local;

        Session.CharacterId = BestieDatabase.GetCharacter(BestieSave.GetString("sel_char", "orso")).Id;
        Session.Mode = (BestieModeId)Mathf.Clamp(BestieSave.GetInt("sel_mode", 0), 0, 2);   // l'addestramento non e' una modalita' "predefinita"
        Session.MapId = BestieDatabase.GetMap(BestieSave.GetString("sel_map", "cortile")).Id;
        EnsureDaily();
    }

    public void SaveSession()
    {
        BestieSave.SetString("sel_char", Session.CharacterId);
        BestieSave.SetInt("sel_mode", (int)Session.Mode);
        BestieSave.SetString("sel_map", Session.MapId);
        BestieSave.Flush();
    }

    public void SaveProfile() { BestieSave.SaveProfile(Profile); }

    public int SelectedSkin(int characterIndex)
    {
        int s = Profile.skinSelected[characterIndex];
        return (s >= 0 && s < 3 && Level >= BestieDatabase.SkinUnlockLevel[s]) ? s : 0;
    }

    public void StartMatch(BestieModeId mode, bool tutorial)
    {
        Session.ActiveMode = mode;
        Session.TutorialRun = tutorial;
        if (mode != BestieModeId.Training) { Session.Mode = mode; SaveSession(); }
        State = BestieState.Loading;
        BestieSceneTransition.Instance.Go(BestieSceneTransition.ArenaScene);
    }

    public void ReturnToMenu()
    {
        Time.timeScale = 1f;
        State = BestieState.Loading;
        BestieSceneTransition.Instance.Go(BestieSceneTransition.MenuScene);
    }

    public void EnsureDaily()
    {
        string today = DateTime.Now.ToString("yyyyMMdd");
        if (Profile.dailyDate == today) return;
        Profile.dailyDate = today;
        for (int i = 0; i < 3; i++) { Profile.dailyProgress[i] = 0; Profile.dailyDone[i] = false; }
        SaveProfile();
    }

    private int AddMission(int i, int amount)
    {
        if (amount <= 0 || Profile.dailyDone[i]) return 0;
        Profile.dailyProgress[i] = Mathf.Min(MissionTargets[i], Profile.dailyProgress[i] + amount);
        if (Profile.dailyProgress[i] >= MissionTargets[i]) { Profile.dailyDone[i] = true; return 1; }
        return 0;
    }

    // Aggiorna statistiche, XP, missioni giornaliere e classifica locale. Non viene chiamata per l'addestramento.
    public void RecordMatch(BestieMatchResult r)
    {
        BestieProfile p = Profile;
        EnsureDaily();
        p.matches++;
        if (r.Won) { p.wins++; p.winsPerMode[(int)r.Mode]++; } else p.losses++;
        p.kills += r.Kills; p.finishers += r.Finishers; p.deaths += r.Deaths; p.playSeconds += r.Duration;

        int done = AddMission(0, r.Won ? 1 : 0) + AddMission(1, r.Kills) + AddMission(2, r.Finishers);
        int xp = (r.Won ? 100 : 40) + r.Kills * 5 + done * MissionRewardXp;
        int oldLevel = Level;
        p.xp += xp;
        LastXpGained = xp; LastMissionsCompleted = done; LastLevelUp = Level > oldLevel;

        int score = r.Kills * 100 + (r.Won ? 500 : 0) + Mathf.Max(0, 300 - (int)r.Duration);
        Leaderboard.Submit(new BestieScoreEntry { name = p.name, score = score, mode = (int)r.Mode });
        SaveProfile();
    }
}
