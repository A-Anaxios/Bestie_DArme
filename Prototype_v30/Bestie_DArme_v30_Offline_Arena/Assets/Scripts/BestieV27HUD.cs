using UnityEngine;

// v29 - HUD: vita, bot rimasti, indicatore combo, pulsanti con cooldown, joystick virtuale, fine partita.
// I pulsanti sono solo disegnati qui: la pressione e' letta da BestieV29Input con i tocchi grezzi, cosi'
// movimento, attacco, schivata e abilita' funzionano insieme (IMGUI gestisce un solo tocco alla volta).
public class BestieV27HUD : MonoBehaviour
{
    private static readonly string[] ButtonText = { "ATTACCO", "SCHIVATA", "1\nCARICA", "2\nMARTELLO", "3\nFORTEZZA" };
    private static readonly Color Gold = new Color(1f, 0.78f, 0.25f);
    private static readonly Color Orange = new Color(1f, 0.5f, 0.1f);
    private static readonly Color Panel = new Color(0.05f, 0.06f, 0.09f, 0.82f);
    private static readonly Color ButtonBase = new Color(0.16f, 0.2f, 0.28f, 0.92f);
    private static readonly Color ButtonHeld = new Color(0.4f, 0.5f, 0.7f, 0.95f);
    private static readonly Color Shade = new Color(0f, 0f, 0f, 0.62f);

    private GUIStyle title, label, small, buttonLabel, bigNumber, resultLabel, darkLabel, comboLabel;
    private BestiePlayerController player;
    private BestieV29Input controls;
    private string[] tenths, healthText, botsText;
    private bool stylesReady;

    private void Start()
    {
        BestieV27Game game = BestieV27Game.Instance;
        player = game.Player.GetComponent<BestiePlayerController>();
        controls = game.Controls;

        tenths = new string[301];
        for (int i = 0; i < tenths.Length; i++) tenths[i] = (i / 10).ToString() + "." + (i % 10).ToString();
        healthText = new string[101];
        for (int i = 0; i < healthText.Length; i++) healthText[i] = "VITA: " + i + "/100";
        botsText = new string[11];
        for (int i = 0; i < botsText.Length; i++) botsText[i] = "BOT RIMASTI: " + i;
    }

    private string Tenths(float seconds)
    {
        int i = Mathf.Clamp(Mathf.CeilToInt(seconds * 10f), 0, tenths.Length - 1);
        return tenths[i];
    }

    private static void Fill(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        BestieV27Game game = BestieV27Game.Instance;
        if (game == null || game.Player == null || controls == null || player == null) return;
        if (!stylesReady) SetupStyles();

        float scale = controls.GuiScale;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1f));
        float w = controls.GuiWidth, h = controls.GuiHeight;

        // Stato in alto a sinistra.
        GUI.Label(new Rect(20f, 8f, 560f, 32f), "BESTIE D'ARME  |  FORTEZZA DEL RE", title);
        GUI.Label(new Rect(20f, 40f, 300f, 26f), botsText[Mathf.Clamp(game.BotsRemaining, 0, 10)], label);
        float hp = Mathf.Clamp01(game.Player.Health / Mathf.Max(1f, game.Player.MaxHealth));
        Fill(new Rect(20f, 72f, 260f, 22f), Panel);
        Fill(new Rect(23f, 75f, 254f * hp, 16f), new Color(0.78f, 0.17f, 0.15f));
        GUI.Label(new Rect(20f, 96f, 260f, 24f), healthText[Mathf.Clamp(Mathf.CeilToInt(game.Player.Health), 0, 100)], small);

        if (!game.GameOver)
        {
            DrawJoystick();
            DrawCombo(w, h);
            DrawButtons();
            if (!Application.isMobilePlatform)
                GUI.Label(new Rect(20f, h - 40f, 640f, 28f), "WASD/frecce: muovi  |  J o click: attacco (combo x3)  |  Spazio: schivata  |  1-3: abilita'", small);
        }
        else
        {
            Fill(new Rect(w * 0.5f - 250f, h * 0.5f - 110f, 500f, 230f), Panel);
            GUI.Label(new Rect(w * 0.5f - 240f, h * 0.5f - 90f, 480f, 70f), game.Result, resultLabel);
            Fill(controls.RestartRect, Gold);
            GUI.Label(controls.RestartRect, "RIPROVA", darkLabel);
        }
    }

    private void DrawJoystick()
    {
        if (!controls.StickActive) return;
        Vector2 b = controls.StickBaseGui, t = controls.StickThumbGui;
        Fill(new Rect(b.x - 56f, b.y - 56f, 112f, 112f), new Color(1f, 1f, 1f, 0.14f));
        Fill(new Rect(t.x - 26f, t.y - 26f, 52f, 52f), new Color(1f, 1f, 1f, 0.4f));
    }

    // Indicatore combo: tre quadrati che si accendono a ogni colpo + barra della finestra rimasta.
    private void DrawCombo(float w, float h)
    {
        Rect a1 = controls.ButtonRects[BestieV29Input.ButtonAbility1];
        float cx = a1.x, cy = a1.y - 56f;
        bool finisher = player.FinisherFlash;
        int lit = finisher ? 3 : player.ComboCount;

        GUI.Label(new Rect(cx, cy - 22f, 140f, 20f), "COMBO", small);
        for (int i = 0; i < 3; i++)
        {
            Color c = Panel;
            if (i < lit) c = (i == 2 || finisher) ? Orange : Gold;
            Fill(new Rect(cx + i * 34f, cy, 28f, 28f), c);
        }
        Fill(new Rect(cx, cy + 33f, 96f, 5f), Panel);
        Fill(new Rect(cx, cy + 33f, 96f * player.ComboWindow01, 5f), Gold);

        if (finisher) GUI.Label(new Rect(w * 0.5f - 160f, h * 0.14f, 320f, 56f), "FINALE!", comboLabel);
    }

    private void DrawButtons()
    {
        for (int i = 0; i < BestieV29Input.ButtonCount; i++)
        {
            Rect r = controls.ButtonRects[i];
            float remain = player.CooldownRemaining(i);
            bool ready = remain <= 0.001f;
            bool showCooldown = !ready && i != BestieV29Input.ButtonAttack;

            // Bordo dorato = pronto; grigio = in ricarica.
            Fill(new Rect(r.x - 3f, r.y - 3f, r.width + 6f, r.height + 6f), showCooldown ? new Color(0.3f, 0.3f, 0.34f, 0.9f) : Gold);
            Fill(r, controls.Held[i] ? ButtonHeld : ButtonBase);
            GUI.Label(r, ButtonText[i], buttonLabel);

            if (showCooldown)
            {
                float f = Mathf.Clamp01(remain / Mathf.Max(0.1f, player.CooldownDuration(i)));
                Fill(new Rect(r.x, r.y, r.width, r.height * f), Shade);
                GUI.Label(r, Tenths(remain), bigNumber);
            }
        }
    }

    private void SetupStyles()
    {
        stylesReady = true;
        title = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.95f, 0.78f, 0.42f) } };
        label = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        small = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.88f, 0.9f, 0.94f) } };
        buttonLabel = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
        bigNumber = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
        resultLabel = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.95f, 0.78f, 0.42f) } };
        darkLabel = new GUIStyle(GUI.skin.label) { fontSize = 26, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.1f, 0.08f, 0.03f) } };
        comboLabel = new GUIStyle(GUI.skin.label) { fontSize = 44, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(1f, 0.6f, 0.15f) } };
    }
}
