using System.Collections.Generic;
using UnityEngine;

public abstract class BestieMenuScreen
{
    public string TitleKey = "";
    public bool ShowsPreview;
    public float PreviewAnchor = 0.27f;
    public virtual void OnEnter(BestieMainMenu menu) { }
    public abstract void Draw(BestieMainMenu menu, Rect area);
}

// MainMenuManager: gestisce la navigazione fra le schermate (pila), lo sfondo 3D, i messaggi e la richiesta di tutorial.
public class BestieMainMenu : MonoBehaviour
{
    public static BestieMainMenu Instance;

    public BestieMenuBackdrop Backdrop { get; private set; }
    public readonly BestieCharacterSelection Characters = new BestieCharacterSelection();
    public readonly BestieGameModeManager Modes = new BestieGameModeManager();
    public readonly BestieMapSelection Maps = new BestieMapSelection();
    public BestieGameManager Game { get { return BestieGameManager.Instance; } }

    public readonly BestieMenuScreen CharScreen = new BestieCharacterScreen();
    public readonly BestieMenuScreen ModeScreen = new BestieModeScreen();
    public readonly BestieMenuScreen MapScreen = new BestieMapScreen();
    public readonly BestieMenuScreen TrainScreen = new BestieTrainingScreen();
    public readonly BestieMenuScreen CollScreen = new BestieCollectionScreen();
    public readonly BestieMenuScreen ProfScreen = new BestieProfileScreen();
    public readonly BestieMenuScreen LeadScreen = new BestieLeaderboardScreen();
    public readonly BestieMenuScreen OptScreen = new BestieSettingsScreen();
    public readonly BestieMenuScreen CredScreen = new BestieCreditsScreen();

    private readonly List<BestieMenuScreen> stack = new List<BestieMenuScreen>();
    private BestieMenuScreen mainScreen;
    private string toast = "";
    private float toastUntil;
    private bool tutorialPrompt;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        Backdrop = gameObject.AddComponent<BestieMenuBackdrop>();
        BestieGameManager gm = Game;
        Characters.Load(gm);
        Maps.Load(gm);
        mainScreen = new BestieMainScreen();
        Open(mainScreen);
        BestieAudio a = BestieAudio.Instance;
        if (a != null) a.PlayMusic(false);
        if (gm != null) { gm.State = BestieState.Menu; tutorialPrompt = !gm.Profile.tutorialDone; }
        RefreshPreview();
    }

    private void OnDestroy() { if (Instance == this) Instance = null; }

    public void Open(BestieMenuScreen s)
    {
        stack.Add(s);
        s.OnEnter(this);
    }

    public void Back()
    {
        if (stack.Count > 1) stack.RemoveAt(stack.Count - 1);
        stack[stack.Count - 1].OnEnter(this);
        BestieSettings st = BestieSettings.Instance;
        if (st != null) st.Save();
    }

    public void ShowToast(string text)
    {
        toast = text;
        toastUntil = Time.unscaledTime + 2.5f;
    }

    public void RefreshPreview()
    {
        BestieGameManager gm = Game;
        int idx = Characters.ViewIndex;
        Backdrop.SetPreview(Characters.View, gm != null ? gm.SelectedSkin(idx) : 0, BestieWeaponSelection.Get(Characters.View.Id));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && stack.Count > 1) Back();
    }

    private void OnGUI()
    {
        BestieUiKit.Begin();
        float w = BestieUiKit.W, h = BestieUiKit.H;
        BestieMenuScreen s = stack[stack.Count - 1];
        Backdrop.PreviewVisible = s.ShowsPreview;
        Backdrop.PreviewAnchor = s.PreviewAnchor;
        if (Event.current.type == EventType.Repaint) BestieUiKit.DrawVignette();

        bool modal = tutorialPrompt && s == mainScreen;
        GUI.enabled = !modal;
        if (stack.Count > 1)
        {
            if (BestieUiKit.Button(new Rect(24f, 20f, 150f, 52f), BestieLoc.T("back"), BestieUiKit.Btn)) { Back(); GUI.enabled = true; return; }
            GUI.Label(new Rect(190f, 24f, w - 220f, 44f), BestieLoc.T(s.TitleKey), BestieUiKit.H1);
        }
        s.Draw(this, new Rect(30f, 84f, w - 60f, h - 104f));
        GUI.enabled = true;

        if (modal) DrawTutorialPrompt(w, h);
        if (Time.unscaledTime < toastUntil)
        {
            Rect t = new Rect(w * 0.5f - 280f, h - 70f, 560f, 44f);
            BestieUiKit.Panel(t);
            GUI.Label(t, toast, BestieUiKit.Center);
        }
    }

    private void DrawTutorialPrompt(float w, float h)
    {
        BestieUiKit.Fill(new Rect(0f, 0f, w, h), new Color(0f, 0f, 0f, 0.6f));
        Rect p = new Rect(w * 0.5f - 290f, h * 0.5f - 130f, 580f, 260f);
        BestieUiKit.Panel(p);
        GUI.Label(new Rect(p.x + 20f, p.y + 12f, p.width - 40f, 40f), BestieLoc.T("tut_ask_title"), BestieUiKit.H1);
        GUI.Label(new Rect(p.x + 20f, p.y + 56f, p.width - 40f, 90f), BestieLoc.T("tut_ask_text"), BestieUiKit.Label);
        if (BestieUiKit.Button(new Rect(p.x + 20f, p.y + 168f, 260f, 64f), BestieLoc.T("tut_ask_yes"), BestieUiKit.BtnGold))
        {
            tutorialPrompt = false;
            Game.StartMatch(BestieModeId.Training, true);
        }
        if (BestieUiKit.Button(new Rect(p.x + 300f, p.y + 168f, 260f, 64f), BestieLoc.T("tut_ask_no"), BestieUiKit.Btn))
        {
            tutorialPrompt = false;
            Game.Profile.tutorialDone = true;
            Game.SaveProfile();
        }
    }
}

public class BestieMainScreen : BestieMenuScreen
{
    public BestieMainScreen() { ShowsPreview = true; PreviewAnchor = 0.27f; }

    public override void Draw(BestieMainMenu m, Rect a)
    {
        float w = BestieUiKit.W, h = BestieUiKit.H;
        BestieGameManager gm = m.Game;

        GUI.Label(new Rect(0f, 22f, w * 0.58f, 80f), "BESTIE D'ARME", BestieUiKit.Title);
        GUI.Label(new Rect(0f, 100f, w * 0.58f, 30f), BestieLoc.T("main_sub"), BestieUiKit.Center);

        // Riepilogo della scelta corrente e profilo.
        Rect info = new Rect(30f, h - 150f, w * 0.5f, 126f);
        BestieUiKit.Panel(info);
        BestieCharacter ch = BestieDatabase.GetCharacter(gm.Session.CharacterId);
        BestieMode mode = BestieDatabase.GetMode(gm.Session.Mode);
        BestieMap map = BestieDatabase.GetMap(gm.Session.MapId);
        GUI.Label(new Rect(info.x + 12f, info.y + 8f, info.width - 24f, 24f), BestieLoc.T("main_char") + ": " + BestieLoc.T(ch.NameKey), BestieUiKit.H2);
        GUI.Label(new Rect(info.x + 12f, info.y + 34f, info.width - 24f, 24f), BestieLoc.T("main_mode") + ": " + BestieLoc.T(mode.NameKey), BestieUiKit.H2);
        GUI.Label(new Rect(info.x + 12f, info.y + 60f, info.width - 24f, 24f), BestieLoc.T("main_map") + ": " + BestieLoc.T(map.NameKey), BestieUiKit.H2);
        GUI.Label(new Rect(info.x + 12f, info.y + 92f, info.width - 24f, 24f), gm.Profile.name + "  -  " + BestieLoc.Tf("main_level", gm.Level), BestieUiKit.H2);

        // Pulsanti.
        float px = w - 450f, py = (h - 404f) * 0.5f + 10f;
        if (BestieUiKit.Button(new Rect(px, py, 420f, 80f), BestieLoc.T("play"), BestieUiKit.BtnGold))
            gm.StartMatch(gm.Session.Mode, false);

        string[] keys = { "menu_chars", "menu_modes", "menu_maps", "menu_train", "menu_coll", "menu_prof", "menu_lead", "menu_opt" };
        BestieMenuScreen[] targets = { m.CharScreen, m.ModeScreen, m.MapScreen, m.TrainScreen, m.CollScreen, m.ProfScreen, m.LeadScreen, m.OptScreen };
        for (int i = 0; i < keys.Length; i++)
        {
            Rect r = new Rect(px + (i % 2) * 215f, py + 90f + (i / 2) * 66f, 205f, 56f);
            if (BestieUiKit.Button(r, BestieLoc.T(keys[i]), BestieUiKit.Btn)) m.Open(targets[i]);
        }
        if (BestieUiKit.Button(new Rect(px, py + 90f + 4 * 66f, 420f, 48f), BestieLoc.T("menu_cred"), BestieUiKit.Btn)) m.Open(m.CredScreen);
    }
}
