using UnityEngine;

// Regole delle modalita': ognuna prepara la partita (chi nasce dove) e decide vittoria/sconfitta.
public abstract class BestieModeRules
{
    protected BestieMatch m;
    public string Banner = "";
    public float BannerUntil;

    public abstract void Setup(BestieMatch match);
    public virtual void Tick() { }
    public virtual void OnActorDied(BestieActor actor, BestieActor killer) { }
    public virtual string StatusLine() { return ""; }

    public static BestieModeRules Create(BestieModeId id)
    {
        switch (id)
        {
            case BestieModeId.ThreeVsThree: return new ThreeVsThreeRules();
            case BestieModeId.DefendKing: return new DefendKingRules();
            case BestieModeId.FreeArena: return new FreeArenaRules();
            default: return new TrainingRules();
        }
    }

    protected static BestieCharacter RandomDef()
    {
        return BestieDatabase.Characters[Random.Range(0, BestieDatabase.Characters.Length)];
    }

    // n-esimo personaggio diverso da quello del giocatore (per i compagni di squadra).
    protected static BestieCharacter AllyDef(BestieCharacter player, int n)
    {
        int found = 0;
        for (int i = 0; i < BestieDatabase.Characters.Length; i++)
        {
            BestieCharacter c = BestieDatabase.Characters[i];
            if (c.Id == player.Id) continue;
            if (found == n) return c;
            found++;
        }
        return BestieDatabase.Characters[0];
    }

    // Armi dei bot: solo estetica (i bot usano sempre l'attacco ravvicinato di base).
    protected static string RandomWeapon(BestieCharacter d)
    {
        BestieWeapon[] ws = BestieWeaponDatabase.ForCharacter(d.Id);
        return ws.Length > 0 ? ws[Random.Range(0, ws.Length)].Id : null;
    }

    protected BestieActor SpawnPlayer(Vector3 pos)
    {
        BestieGameManager gm = BestieGameManager.Instance;
        int skin = gm != null ? gm.SelectedSkin(BestieDatabase.CharacterIndex(m.PlayerDef.Id)) : 0;
        string name = gm != null ? gm.Profile.name : "Player";
        return m.SpawnFighter(m.PlayerDef, 0, pos, true, skin, 1f, 1f, false, name, BestieWeaponSelection.Get(m.PlayerDef.Id));
    }

    protected BestieActor SpawnAlly(int n, Vector3 pos)
    {
        BestieCharacter d = AllyDef(m.PlayerDef, n);
        return m.SpawnFighter(d, 0, pos, false, 0, 1f, 1f, false, BestieLoc.T(d.NameKey), RandomWeapon(d));
    }

    protected BestieActor SpawnEnemy(Vector3 pos, float hpMult, float dmgMult)
    {
        BestieCharacter d = RandomDef();
        return m.SpawnFighter(d, 1, pos, false, Random.Range(0, 3), hpMult, dmgMult, false, BestieLoc.T(d.NameKey), RandomWeapon(d));
    }

    protected static int CountFighters(System.Collections.Generic.List<BestieActor> list)
    {
        int n = 0;
        for (int i = 0; i < list.Count; i++) if (list[i] != null && !list[i].IsKing && !list[i].IsDead) n++;
        return n;
    }
}

// 3 contro 3 offline: il giocatore e due compagni contro tre bot. Vince chi elimina l'altra squadra.
public class ThreeVsThreeRules : BestieModeRules
{
    private int cA = -1, cB = -1;
    private string cached = "";

    public override void Setup(BestieMatch match)
    {
        m = match;
        SpawnPlayer(m.AllyPoint(0));
        SpawnAlly(0, m.AllyPoint(1));
        SpawnAlly(1, m.AllyPoint(2));
        for (int i = 0; i < 3; i++) SpawnEnemy(m.EnemyPoint(i), 1f, 1f);
    }

    public override void OnActorDied(BestieActor actor, BestieActor killer)
    {
        if (CountFighters(m.Enemies) == 0) m.Finish(true);
        else if (CountFighters(m.Allies) == 0) m.Finish(false);
    }

    public override string StatusLine()
    {
        int a = CountFighters(m.Allies), e = CountFighters(m.Enemies);
        if (a != cA || e != cB) { cA = a; cB = e; cached = BestieLoc.Tf("hud_teams", a, e); }
        return cached;
    }
}

// Arena libera: il combattimento della v29 (il giocatore contro 5 bot).
public class FreeArenaRules : BestieModeRules
{
    private int cE = -1;
    private string cached = "";

    public override void Setup(BestieMatch match)
    {
        m = match;
        SpawnPlayer(m.AllyPoint(0));
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            Vector3 p = new Vector3(Mathf.Cos(a) * m.Map.HalfX * 0.65f, 0.8f, Mathf.Sin(a) * m.Map.HalfZ * 0.7f + 1f);
            SpawnEnemy(p, 1f, 1f);
        }
    }

    public override void OnActorDied(BestieActor actor, BestieActor killer)
    {
        if (actor.IsPlayer) m.Finish(false);
        else if (CountFighters(m.Enemies) == 0) m.Finish(true);
    }

    public override string StatusLine()
    {
        int e = CountFighters(m.Enemies);
        if (e != cE) { cE = e; cached = BestieLoc.Tf("hud_enemies", e); }
        return cached;
    }
}

// Difendi il Re: 5 ondate di nemici con vita e danni crescenti; perde chi fa cadere il Re (o l'intera squadra).
public class DefendKingRules : BestieModeRules
{
    public const int TotalWaves = 5;
    private const int AliveLimit = 8;

    private int wave, toSpawn, lastSecs = -1;
    private float nextSpawnAt, nextWaveAt = 3f;
    private bool waiting = true;
    private float hpMult = 1f, dmgMult = 1f;
    private int cW = -1, cE = -1;
    private string cached = "";

    public override void Setup(BestieMatch match)
    {
        m = match;
        float hz = m.Map.HalfZ;
        Vector3 kp = new Vector3(0f, 0.8f, -(hz - 2.5f));
        BestieArenaBuilder.Throne(m.ArenaRoot, kp);
        m.King = m.SpawnKing(kp);
        SpawnPlayer(new Vector3(0f, 0.8f, -(hz - 6f)));
        SpawnAlly(0, new Vector3(-3.5f, 0.8f, -(hz - 5.5f)));
        SpawnAlly(1, new Vector3(3.5f, 0.8f, -(hz - 5.5f)));
    }

    private Vector3 WaveSpawn()
    {
        float hx = m.Map.HalfX - 1.5f, hz = m.Map.HalfZ - 1.5f;
        switch (Random.Range(0, 5))
        {
            case 0: return new Vector3(-hx, 0.8f, hz);
            case 1: return new Vector3(hx, 0.8f, hz);
            case 2: return new Vector3(0f, 0.8f, hz);
            case 3: return new Vector3(-hx, 0.8f, 1f);
            default: return new Vector3(hx, 0.8f, 1f);
        }
    }

    private void StartWave(int w)
    {
        wave = w;
        m.WaveReached = w;
        waiting = false;
        toSpawn = 3 + 2 * (w - 1);                 // 3, 5, 7, 9, 11 nemici
        hpMult = 1f + 0.18f * (w - 1);
        dmgMult = 1f + 0.12f * (w - 1);
        nextSpawnAt = m.Elapsed + 0.5f;
        Banner = BestieLoc.Tf("hud_wave_banner", w, TotalWaves);
        BannerUntil = m.Elapsed + 3f;
    }

    public override void Tick()
    {
        float t = m.Elapsed;
        if (waiting)
        {
            if (t >= nextWaveAt) StartWave(wave + 1);
            else
            {
                int secs = Mathf.CeilToInt(nextWaveAt - t);
                if (secs != lastSecs) { lastSecs = secs; Banner = BestieLoc.Tf("hud_next_wave", wave + 1, secs); BannerUntil = t + 1.3f; }
            }
            return;
        }
        if (toSpawn > 0 && m.Enemies.Count < AliveLimit && t >= nextSpawnAt)
        {
            SpawnEnemy(WaveSpawn(), hpMult, dmgMult);
            toSpawn--;
            nextSpawnAt = t + 0.9f;
        }
        if (toSpawn == 0 && m.Enemies.Count == 0)
        {
            if (wave >= TotalWaves) m.Finish(true);
            else { waiting = true; nextWaveAt = t + 6f; lastSecs = -1; }
        }
    }

    public override void OnActorDied(BestieActor actor, BestieActor killer)
    {
        if (actor.IsKing) m.Finish(false);
        else if (actor.Team == 0 && CountFighters(m.Allies) == 0) m.Finish(false);
    }

    public override string StatusLine()
    {
        int e = m.Enemies.Count + toSpawn;
        if (wave != cW || e != cE) { cW = wave; cE = e; cached = BestieLoc.Tf("hud_wave_status", Mathf.Max(1, wave), TotalWaves, e); }
        return cached;
    }
}

// Addestramento: tre manichini che non attaccano e rinascono; il tutorial guida i comandi. Non finisce mai da solo.
public class TrainingRules : BestieModeRules
{
    private readonly BestieActor[] dummies = new BestieActor[3];
    private readonly float[] respawnAt = { -1f, -1f, -1f };

    public override void Setup(BestieMatch match)
    {
        m = match;
        SpawnPlayer(m.AllyPoint(0));
        for (int i = 0; i < 3; i++) SpawnDummy(i);
    }

    private void SpawnDummy(int i)
    {
        Vector3 p = m.EnemyPoint(i);
        dummies[i] = m.SpawnFighter(BestieDatabase.Dummy, 1, p, false, 0, 1f, 1f, true, BestieLoc.T("ch_dummy_n"));
        respawnAt[i] = -1f;
    }

    public override void Tick()
    {
        for (int i = 0; i < 3; i++)
        {
            if (dummies[i] != null && !dummies[i].IsDead) continue;
            if (respawnAt[i] < 0f) respawnAt[i] = m.Elapsed + 3f;
            else if (m.Elapsed >= respawnAt[i]) SpawnDummy(i);
        }
    }

    public override string StatusLine() { return BestieLoc.T("hud_training"); }
}
