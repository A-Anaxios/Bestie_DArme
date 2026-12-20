using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BestieV27Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartPrototype()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Spawn();
    }

    // v29: "RIPROVA" ricarica la scena, ma l'avvio automatico (AfterSceneLoad) scatta una volta sola:
    // senza questo gancio dopo il riavvio la scena restava vuota.
    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Spawn();
    }

    private static void Spawn()
    {
        if (BestieV27Game.Instance != null) return;
        GameObject root = new GameObject("BESTIE D'ARME - v29 OFFLINE ARENA");
        root.AddComponent<BestieV27Game>();
    }
}

public class BestieV27Game : MonoBehaviour
{
    public const float ArenaHalfX = 10.5f;
    public const float ArenaHalfZ = 8.5f;
    public const int MaxAttackers = 2;     // al massimo 2 bot preparano/eseguono un attacco insieme

    public static BestieV27Game Instance;

    public BestieActor Player { get; private set; }
    public BestieV29Input Controls { get; private set; }
    public readonly List<BestieActor> Bots = new List<BestieActor>();
    public int BotsRemaining { get; private set; }
    public bool GameOver { get; private set; }
    public string Result { get; private set; } = "";
    public int ActiveAttackers;

    private bool restarting;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        Controls = gameObject.AddComponent<BestieV29Input>();
        gameObject.AddComponent<BestieV29Effects>();
        BuildArena();

        var playerObj = BestieV27Factory.CreateHero("Orso Guardia del Re", new Vector3(0, 0.8f, -5), new Color(0.55f, 0.29f, 0.16f), true);
        Player = playerObj.GetComponent<BestieActor>();
        Player.HitGrace = 0.3f;
        playerObj.AddComponent<BestiePlayerController>();

        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 7f, 0.8f, Mathf.Sin(a) * 6f + 1f);
            var bot = BestieV27Factory.CreateHero("Bot " + (i + 1), p, new Color(0.23f, 0.38f, 0.52f), false);
            bot.AddComponent<BestieBotAI>();
            Bots.Add(bot.GetComponent<BestieActor>());
            BotsRemaining++;
        }

        var cam = new GameObject("Arena Camera").AddComponent<BestieCameraFollow>();
        cam.Target = playerObj.transform;
        new GameObject("Game HUD").AddComponent<BestieV27HUD>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (!GameOver || restarting || Controls == null) return;
        if (Controls.RestartPressed)
        {
            Controls.RestartPressed = false;
            Restart();
        }
    }

    private void BuildArena()
    {
        RenderSettings.ambientLight = new Color(0.42f, 0.44f, 0.52f);
        RenderSettings.fog = true; RenderSettings.fogColor = new Color(0.12f, 0.15f, 0.2f); RenderSettings.fogDensity = 0.012f;
        var light = new GameObject("Moonlight").AddComponent<Light>();
        light.type = LightType.Directional; light.intensity = 0.85f; light.color = new Color(0.68f, 0.74f, 1f); light.transform.rotation = Quaternion.Euler(48, -35, 0);
        BestieV27Factory.Cube("Courtyard", new Vector3(0, -0.5f, 0), new Vector3(24, 1, 20), new Color(0.19f, 0.21f, 0.25f));
        var wall = new Color(0.12f, 0.14f, 0.19f);
        BestieV27Factory.Cube("North battlement", new Vector3(0, 1.2f, 10), new Vector3(24, 3.4f, 0.8f), wall);
        BestieV27Factory.Cube("South battlement", new Vector3(0, 1.2f, -10), new Vector3(24, 3.4f, 0.8f), wall);
        BestieV27Factory.Cube("East battlement", new Vector3(12, 1.2f, 0), new Vector3(0.8f, 3.4f, 20), wall);
        BestieV27Factory.Cube("West battlement", new Vector3(-12, 1.2f, 0), new Vector3(0.8f, 3.4f, 20), wall);
        for (int i = -1; i <= 1; i++)
        {
            BestieV27Factory.Cube("Ruined cover", new Vector3(i * 5, 0.35f, 1.8f), new Vector3(2.2f, 1.7f, 1.2f), new Color(0.28f, 0.27f, 0.25f));
        }
        for (int i = 0; i < 4; i++)
        {
            Vector3 pos = new Vector3(i % 2 == 0 ? -10 : 10, 0, i < 2 ? -8 : 8);
            BestieV27Factory.Cube("Torch brazier", pos + Vector3.up * 1.3f, new Vector3(0.45f, 2.6f, 0.45f), new Color(0.32f, 0.2f, 0.12f));
            var flame = GameObject.CreatePrimitive(PrimitiveType.Sphere); flame.name = "Warm torchlight"; flame.transform.position = pos + Vector3.up * 2.8f; flame.transform.localScale = Vector3.one * 0.45f;
            var m = new Material(BestieV27Factory.FindLitShader()); m.color = new Color(1f, 0.43f, 0.08f); if (m.HasProperty("_EmissionColor")) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", new Color(1f, 0.22f, 0.03f) * 2f); } flame.GetComponent<Renderer>().material = m;
            var point = flame.AddComponent<Light>(); point.type = LightType.Point; point.range = 7; point.intensity = 2.1f; point.color = new Color(1f, 0.38f, 0.1f);
        }
    }

    public static Vector3 ClampToArena(Vector3 p)
    {
        p.x = Mathf.Clamp(p.x, -ArenaHalfX, ArenaHalfX);
        p.z = Mathf.Clamp(p.z, -ArenaHalfZ, ArenaHalfZ);
        return p;
    }

    public void ActorDied(BestieActor actor)
    {
        if (actor == Player)
        {
            if (!GameOver) { GameOver = true; Result = "SEI STATO SCONFITTO"; }
            return;
        }
        Bots.Remove(actor);
        BotsRemaining = Mathf.Max(0, BotsRemaining - 1);
        if (BotsRemaining == 0 && !GameOver) { GameOver = true; Result = "VITTORIA! ARENA CONQUISTATA"; }
    }

    // Nuova partita: ricarica la scena; il gancio sceneLoaded del Bootstrap ricrea arena, giocatore e bot.
    public void Restart()
    {
        if (restarting) return;
        restarting = true;
        Scene s = SceneManager.GetActiveScene();
        if (s.buildIndex >= 0) SceneManager.LoadScene(s.buildIndex); else SceneManager.LoadScene(s.path);
    }
}
