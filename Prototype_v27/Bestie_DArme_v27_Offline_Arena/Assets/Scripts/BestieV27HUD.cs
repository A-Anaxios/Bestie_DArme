using UnityEngine;

public class BestieV27HUD : MonoBehaviour
{
    private GUIStyle title, label, button, small;
    private BestiePlayerController player;
    private void Start() { player = BestieV27Game.Instance.Player.GetComponent<BestiePlayerController>(); }
    private void OnGUI()
    {
        if (title == null) SetupStyles();
        var game = BestieV27Game.Instance; if (game == null || game.Player == null) return;
        float scale = Mathf.Clamp(Screen.width / 900f, 0.72f, 1.35f);
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(scale, scale, 1));
        float w = Screen.width / scale, h = Screen.height / scale;
        GUI.Label(new Rect(22, 14, 540, 42), "BESTIE D'ARME  |  FORTEZZA DEL RE", title);
        GUI.Label(new Rect(22, 58, 280, 34), "BOT RIMASTI: " + game.BotsRemaining, label);
        GUI.Box(new Rect(22, 96, 240, 24), "");
        GUI.color = new Color(0.72f, 0.15f, 0.13f); GUI.Box(new Rect(26, 100, 232 * game.Player.Health / game.Player.MaxHealth, 16), ""); GUI.color = Color.white;
        GUI.Label(new Rect(22, 124, 250, 28), "VITA: " + Mathf.CeilToInt(game.Player.Health) + "/100", small);
        if (!game.GameOver)
        {
            float bw = 112, bh = 58, margin = 20;
            float x = w - bw - margin, y = h - bh - margin;
            if (GUI.Button(new Rect(x, y, bw, bh), "ATTACCO\nBASE", button)) player.BasicAttack();
            if (GUI.Button(new Rect(x - 126, y - 70, bw, bh), "1  CARICA\n5s", button)) player.Ability1();
            if (GUI.Button(new Rect(x, y - 70, bw, bh), "2  MARTELLO\n8s", button)) player.Ability2();
            if (GUI.Button(new Rect(x - 126, y, bw, bh), "3  FORTEZZA\n12s", button)) player.Ability3();
            if (GUI.Button(new Rect(x - 126, y - 140, bw, 52), "SCHIVATA", button)) player.Dodge();
            GUI.Label(new Rect(24, h - 54, 380, 30), Application.isMobilePlatform ? "Trascina sul lato sinistro per muoverti" : "WASD / frecce: movimento   |   Click: attacco   |   Spazio: schivata   |   1-3: abilità", small);
        }
        else
        {
            GUI.Box(new Rect(w * 0.5f - 230, h * 0.5f - 100, 460, 200), "");
            GUI.Label(new Rect(w * 0.5f - 210, h * 0.5f - 75, 420, 60), game.Result, title);
            if (GUI.Button(new Rect(w * 0.5f - 95, h * 0.5f + 5, 190, 58), "RIPROVA", button)) game.Restart();
        }
    }
    private void SetupStyles()
    {
        title = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.95f, 0.78f, 0.42f) } };
        label = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        small = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.88f, 0.9f, 0.94f) } };
        button = new GUIStyle(GUI.skin.button) { fontSize = 17, fontStyle = FontStyle.Bold, wordWrap = true };
    }
}
