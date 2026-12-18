using UnityEngine;

public static class BestieV27Bootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartPrototype()
    {
        if (Object.FindObjectOfType<BestieV27Game>() != null) return;
        var root = new GameObject("BESTIE D'ARME - v27 OFFLINE ARENA");
        root.AddComponent<BestieV27Game>();
    }
}

public class BestieV27Game : MonoBehaviour
{
    public static BestieV27Game Instance;
    public BestieActor Player { get; private set; }
    public int BotsRemaining { get; private set; }
    public bool GameOver { get; private set; }
    public string Result { get; private set; } = "";
    private BestieV27HUD hud;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        BuildArena();
        var playerObj = BestieV27Factory.CreateHero("Orso Guardia del Re", new Vector3(0, 0.8f, -5), new Color(0.55f, 0.29f, 0.16f), true);
        Player = playerObj.GetComponent<BestieActor>();
        playerObj.AddComponent<BestiePlayerController>();
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            Vector3 p = new Vector3(Mathf.Cos(a) * 7f, 0.8f, Mathf.Sin(a) * 6f + 1f);
            var bot = BestieV27Factory.CreateHero("Bot " + (i + 1), p, new Color(0.23f, 0.38f, 0.52f), false);
            bot.AddComponent<BestieBotAI>();
            BotsRemaining++;
        }
        var cam = new GameObject("Arena Camera").AddComponent<BestieCameraFollow>();
        cam.Target = playerObj.transform;
        hud = new GameObject("Game HUD").AddComponent<BestieV27HUD>();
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

    public void ActorDied(BestieActor actor)
    {
        if (actor == Player) { GameOver = true; Result = "SEI STATO SCONFITTO"; }
        else { BotsRemaining = Mathf.Max(0, BotsRemaining - 1); if (BotsRemaining == 0) { GameOver = true; Result = "VITTORIA! ARENA CONQUISTATA"; } }
    }
    public void Restart() { UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex); }
}
