using System.Collections.Generic;
using UnityEngine;

// La partita: legge le scelte del menu (personaggio, modalita', mappa), costruisce arena e squadre, gestisce pausa,
// fine partita e risultati. Le regole specifiche stanno in BestieModeRules.
public class BestieMatch : MonoBehaviour
{
    public const int MaxAttackersPerTeam = 2;     // al massimo 2 bot per squadra preparano/eseguono un attacco insieme
    public static BestieMatch Instance;

    public BestieMap Map { get; private set; }
    public BestieModeId Mode { get; private set; }
    public BestieCharacter PlayerDef { get; private set; }
    public BestieActor Player { get; private set; }
    public BestieActor King;
    public BestieV29Input Controls { get; private set; }
    public BestieModeRules Rules { get; private set; }
    public Transform ArenaRoot { get; private set; }
    public readonly List<BestieActor> Allies = new List<BestieActor>();     // squadra 0 (giocatore, compagni, Re)
    public readonly List<BestieActor> Enemies = new List<BestieActor>();    // squadra 1
    public readonly int[] AttackSlots = new int[2];

    public bool Paused { get; private set; }
    public bool Over { get; private set; }
    public bool Won { get; private set; }
    public bool TutorialRun { get; private set; }
    public float Elapsed { get; private set; }
    public int Kills, Finishers, Deaths, WaveReached;
    public int TutAttacks, TutDodges, TutAbilities;
    public float TutMoved;
    public int XpGained, MissionsDone;
    public bool LevelUp;

    private void Awake()
    {
        Instance = this;
        BestieGameManager gm = BestieGameManager.Instance;
        BestieSession s = gm != null ? gm.Session : new BestieSession();
        Mode = s.ActiveMode;
        TutorialRun = s.TutorialRun || s.ActiveMode == BestieModeId.Training;
        Map = BestieDatabase.GetMap(s.MapId);
        PlayerDef = BestieDatabase.GetCharacter(s.CharacterId);
        Time.timeScale = 1f;

        Controls = gameObject.AddComponent<BestieV29Input>();
        gameObject.AddComponent<BestieV29Effects>();
        gameObject.AddComponent<BestieDamageNumbers>();
        ArenaRoot = BestieArenaBuilder.Build(Map);

        Rules = BestieModeRules.Create(Mode);
        Rules.Setup(this);

        BestieCameraFollow cam = new GameObject("Arena Camera").AddComponent<BestieCameraFollow>();
        cam.Target = Player.transform;
        cam.Zoom = Map.Zoom;
        new GameObject("Match HUD").AddComponent<BestieMatchHUD>();

        BestieAudio audio = BestieAudio.Instance;
        if (audio != null) audio.PlayMusic(true);
        if (gm != null) gm.State = BestieState.Playing;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        Time.timeScale = 1f;
    }

    // ------------------------------------------------------------------ arena
    public static Vector3 ClampToArena(Vector3 p)
    {
        BestieMatch m = Instance;
        float hx = (m != null && m.Map != null) ? m.Map.HalfX : 10.5f;
        float hz = (m != null && m.Map != null) ? m.Map.HalfZ : 8.5f;
        p.x = Mathf.Clamp(p.x, -hx, hx);
        p.z = Mathf.Clamp(p.z, -hz, hz);
        if (m != null && m.Map != null)
        {
            Vector4[] obs = m.Map.Obstacles;
            for (int i = 0; i < obs.Length; i++)
            {
                float dx = p.x - obs[i].x, dz = p.z - obs[i].y;
                float r = obs[i].z + 0.55f;
                float sq = dx * dx + dz * dz;
                if (sq >= r * r) continue;
                float d = Mathf.Sqrt(sq);
                if (d < 0.001f) { dx = 1f; dz = 0f; d = 1f; }
                p.x = obs[i].x + dx / d * r;
                p.z = obs[i].y + dz / d * r;
            }
            p.x = Mathf.Clamp(p.x, -hx, hx);
            p.z = Mathf.Clamp(p.z, -hz, hz);
        }
        return p;
    }

    public Vector3 AllyPoint(int i)
    {
        float x = i == 0 ? 0f : (i == 1 ? -3f : 3f);
        return new Vector3(x, 0.8f, -(Map.HalfZ - 3.5f));
    }

    public Vector3 EnemyPoint(int i)
    {
        float x = i == 0 ? 0f : (i == 1 ? -3f : 3f);
        return new Vector3(x, 0.8f, Map.HalfZ - 3.5f);
    }

    // ------------------------------------------------------------------ squadre
    public BestieActor SpawnFighter(BestieCharacter def, int team, Vector3 pos, bool isPlayer, int skin,
        float hpMult, float dmgMult, bool passive, string displayName, string weaponId = null)
    {
        GameObject go = BestieCharacterFactory.CreateHero(def, displayName, pos, team, skin, isPlayer, weaponId);
        BestieActor a = go.GetComponent<BestieActor>();
        a.MaxHealth = def.MaxHealth * hpMult;
        a.Health = a.MaxHealth;
        a.AttackDamage = Mathf.Max(5f, Mathf.Round(def.BaseDamage * 0.5f * dmgMult));
        if (isPlayer)
        {
            a.HitGrace = 0.3f;
            Player = a;
            go.AddComponent<BestiePlayerController>();
        }
        else
        {
            BestieBotAI ai = go.AddComponent<BestieBotAI>();
            ai.Passive = passive;
        }
        (team == 0 ? Allies : Enemies).Add(a);
        return a;
    }

    public BestieActor SpawnKing(Vector3 pos)
    {
        BestieCharacter def = BestieDatabase.King;
        GameObject go = BestieCharacterFactory.CreateHero(def, BestieLoc.T("ch_re_n"), pos, 0, 0, false);
        BestieActor a = go.GetComponent<BestieActor>();
        Allies.Add(a);
        return a;
    }

    // ------------------------------------------------------------------ andamento
    private void Update()
    {
        BestieV29Input c = Controls;
        if (c == null) return;
        if (c.PausePressed)
        {
            c.PausePressed = false;
            if (!Over) SetPaused(!Paused);
        }
        HandleOverlay(c);
        if (!Paused && !Over)
        {
            Elapsed += Time.deltaTime;
            Rules.Tick();
        }
    }

    private void HandleOverlay(BestieV29Input c)
    {
        int p = c.OverlayPressed;
        if (p < 0) return;
        c.OverlayPressed = -1;
        if (Over)
        {
            if (p == 0) Retry(); else if (p == 1) ToMenu();
        }
        else if (Paused)
        {
            if (p == 0) SetPaused(false); else if (p == 1) Retry(); else if (p == 2) ToMenu();
        }
    }

    public void SetPaused(bool paused)
    {
        Paused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    private void Retry()
    {
        Time.timeScale = 1f;
        BestieGameManager gm = BestieGameManager.Instance;
        if (gm != null) gm.StartMatch(Mode, TutorialRun && Mode != BestieModeId.Training);
    }

    private void ToMenu()
    {
        BestieGameManager gm = BestieGameManager.Instance;
        if (gm != null) gm.ReturnToMenu();
    }

    public void ActorDied(BestieActor actor, BestieActor killer)
    {
        if (actor.Team == 0) Allies.Remove(actor); else Enemies.Remove(actor);
        if (killer != null && killer == Player && actor.Team == 1) Kills++;
        if (actor == Player) Deaths++;
        if (Rules != null) Rules.OnActorDied(actor, killer);
    }

    public void Finish(bool won)
    {
        if (Over || Mode == BestieModeId.Training) return;
        Over = true;
        Won = won;
        BestieGameManager gm = BestieGameManager.Instance;
        if (gm != null)
        {
            BestieMatchResult r = new BestieMatchResult
            {
                Won = won, Duration = Elapsed, Kills = Kills, Finishers = Finishers, Deaths = Deaths, Mode = Mode, Wave = WaveReached
            };
            gm.RecordMatch(r);
            XpGained = gm.LastXpGained; MissionsDone = gm.LastMissionsCompleted; LevelUp = gm.LastLevelUp;
        }
        BestieAudio.Sfx(won ? BestieSfx.Victory : BestieSfx.Defeat);
    }
}
