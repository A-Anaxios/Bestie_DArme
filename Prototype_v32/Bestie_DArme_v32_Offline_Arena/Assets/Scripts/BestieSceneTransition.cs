using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// SceneTransitionManager: dissolvenza, schermata di caricamento (barra + suggerimenti) e caricamento asincrono delle scene.
public class BestieSceneTransition : MonoBehaviour
{
    public const string MenuScene = "BestieMenu";
    public const string ArenaScene = "BestieArena";
    public static BestieSceneTransition Instance;

    private float fade;
    private float progress;
    private bool loading;
    private string tip = "";

    public bool Busy { get { return loading; } }

    private void Awake() { Instance = this; }

    public void Go(string sceneName)
    {
        if (loading) return;
        StartCoroutine(Run(sceneName));
    }

    private IEnumerator Run(string sceneName)
    {
        loading = true;
        Time.timeScale = 1f;
        progress = 0f;
        tip = BestieLoc.T("tip_" + Random.Range(1, 6));

        float t = 0f;
        while (t < 0.3f) { t += Time.unscaledDeltaTime; fade = Mathf.Clamp01(t / 0.3f); yield return null; }
        fade = 1f;

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = false;
        float shown = 0f;
        while (op.progress < 0.9f || shown < 0.8f)
        {
            shown += Time.unscaledDeltaTime;
            progress = Mathf.Clamp01(op.progress / 0.9f);
            yield return null;
        }
        progress = 1f;
        op.allowSceneActivation = true;
        while (!op.isDone) yield return null;
        yield return null;

        t = 0f;
        while (t < 0.35f) { t += Time.unscaledDeltaTime; fade = 1f - Mathf.Clamp01(t / 0.35f); yield return null; }
        fade = 0f;
        loading = false;
    }

    private void OnGUI()
    {
        if (fade <= 0.001f) return;
        GUI.depth = -1000;
        BestieUiKit.Begin();
        float w = BestieUiKit.W, h = BestieUiKit.H;
        BestieUiKit.Fill(new Rect(0f, 0f, w, h), new Color(0.03f, 0.03f, 0.05f, fade));
        if (!loading || fade < 0.99f) return;

        GUI.Label(new Rect(0f, h * 0.30f, w, 70f), "BESTIE D'ARME", BestieUiKit.Title);
        GUI.Label(new Rect(0f, h * 0.30f + 70f, w, 30f), BestieLoc.T("loading"), BestieUiKit.Center);
        float bw = Mathf.Min(520f, w * 0.6f);
        Rect bar = new Rect((w - bw) * 0.5f, h * 0.62f, bw, 16f);
        BestieUiKit.Fill(bar, new Color(0.12f, 0.1f, 0.1f, 1f));
        BestieUiKit.Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * progress, bar.height - 4f), BestieUiKit.Gold);
        GUI.Label(new Rect(w * 0.1f, h * 0.70f, w * 0.8f, 60f), tip, BestieUiKit.Center);
    }
}
