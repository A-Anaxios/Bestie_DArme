using UnityEngine;
using UnityEngine.SceneManagement;

// Avvio: crea una volta sola l'oggetto "core" (impostazioni, audio, transizioni, gestione di gioco) e, a ogni
// caricamento di scena, il menu oppure la partita. Le scene sono vuote: tutto nasce da codice.
public static class BestieBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        EnsureCore();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Populate(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Populate(scene);
    }

    private static void EnsureCore()
    {
        if (BestieGameManager.Instance != null) return;
        GameObject core = new GameObject("BESTIE CORE");
        Object.DontDestroyOnLoad(core);
        core.AddComponent<BestieSettings>();
        core.AddComponent<BestieAudio>();
        core.AddComponent<BestieSceneTransition>();
        core.AddComponent<BestieGameManager>();
    }

    private static void Populate(Scene scene)
    {
        if (scene.name == BestieSceneTransition.ArenaScene)
        {
            if (BestieMatch.Instance == null) new GameObject("BESTIE MATCH").AddComponent<BestieMatch>();
        }
        else
        {
            if (BestieMainMenu.Instance == null) new GameObject("BESTIE MENU").AddComponent<BestieMainMenu>();
        }
    }
}
