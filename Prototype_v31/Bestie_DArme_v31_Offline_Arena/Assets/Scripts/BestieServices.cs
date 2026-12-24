using System;
using System.Collections.Generic;

// Interfacce per i servizi online futuri (account, classifiche, matchmaking). Oggi esistono solo le versioni locali:
// nessuna funzione online e' attiva; l'architettura permette di sostituirle senza toccare menu e partita.
public interface IBestieAccountService
{
    string DisplayName { get; }
    bool IsOnline { get; }
}

public interface IBestieLeaderboardService
{
    List<BestieScoreEntry> Top(BestieModeId mode, int count);
    void Submit(BestieScoreEntry entry);
    bool IsOnline { get; }
}

public interface IBestieMatchmakingService
{
    bool Available { get; }
    void FindMatch(BestieModeId mode, Action<bool> onResult);
}

public class BestieLocalServices : IBestieAccountService, IBestieLeaderboardService, IBestieMatchmakingService
{
    private readonly BestieGameManager gm;
    public BestieLocalServices(BestieGameManager manager) { gm = manager; }

    public string DisplayName { get { return gm.Profile.name; } }
    public bool IsOnline { get { return false; } }
    public bool Available { get { return false; } }

    public List<BestieScoreEntry> Top(BestieModeId mode, int count)
    {
        List<BestieScoreEntry> list = new List<BestieScoreEntry>();
        for (int i = 0; i < gm.Profile.scores.Count; i++) if (gm.Profile.scores[i].mode == (int)mode) list.Add(gm.Profile.scores[i]);
        list.Sort((a, b) => b.score.CompareTo(a.score));
        if (list.Count > count) list.RemoveRange(count, list.Count - count);
        return list;
    }

    public void Submit(BestieScoreEntry entry)
    {
        gm.Profile.scores.Add(entry);
        // Conserva solo i 10 migliori risultati per modalita'.
        for (int m = 0; m < 4; m++)
        {
            List<BestieScoreEntry> top = Top((BestieModeId)m, 10);
            gm.Profile.scores.RemoveAll(s => s.mode == m && !top.Contains(s));
        }
    }

    public void FindMatch(BestieModeId mode, Action<bool> onResult)
    {
        if (onResult != null) onResult(false);
    }
}
