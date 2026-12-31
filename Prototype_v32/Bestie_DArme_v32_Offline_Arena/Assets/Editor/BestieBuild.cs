#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Script di build usato dalla pipeline GitHub Actions (GameCI).
// Metodo: BestieBuild.BuildAndroid
public static class BestieBuild
{
    private const string ScenePath = "Assets/BestieV27_OfflineArena.unity";
    private const string GeneratedDir = "Assets/BestieGenerated";

    public static void BuildAndroid()
    {
        try
        {
            Log("Preparazione build Android");
            if (!BestieSelfTest.RunAll())
            {
                Debug.LogError("[BestieBuild] Controlli automatici falliti: build interrotta.");
                EditorApplication.Exit(1);
                return;
            }
            EnsureScenes();
            PreloadStandardShader();
            ConfigureAndroid();

            string apkPath = GetArg("-customBuildPath") ?? "build/Android/Bestie_DArme.apk";
            if (!apkPath.EndsWith(".apk", StringComparison.OrdinalIgnoreCase))
            {
                string name = GetArg("-customBuildName") ?? "Bestie_DArme";
                apkPath = Path.Combine(apkPath, name + ".apk");
            }
            Directory.CreateDirectory(Path.GetDirectoryName(apkPath));

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = apkPath,
                target = BuildTarget.Android,
                targetGroup = BuildTargetGroup.Android,
                options = BuildOptions.None
            };

            Log("Avvio BuildPipeline -> " + apkPath);
            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;
            Log("Risultato: " + summary.result + " | durata " + summary.totalTime + " | errori " + summary.totalErrors + " | avvisi " + summary.totalWarnings);
            if (summary.result == BuildResult.Succeeded)
                Log("APK pronto: " + apkPath + " (" + new FileInfo(apkPath).Length + " byte)");
            else
                EditorApplication.Exit(1);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }

    private static readonly string[] ScenePaths = { "Assets/BestieMenu.unity", "Assets/BestieArena.unity" };

    // Il progetto non contiene scene salvate: crea il menu (indice 0) e l'arena (indice 1), entrambe vuote.
    // Il contenuto nasce da codice (BestieBootstrap) in base al nome della scena.
    private static void EnsureScenes()
    {
        foreach (string path in ScenePaths)
        {
            if (File.Exists(path)) continue;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
        }
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePaths[0], true),
            new EditorBuildSettingsScene(ScenePaths[1], true)
        };
        AssetDatabase.SaveAssets();
        Log("Scene create e aggiunte alla build: " + ScenePaths[0] + ", " + ScenePaths[1]);
    }

    // Il codice usa Shader.Find("Standard"). Aggiungerlo agli "Always Included Shaders" faceva compilare
    // ~20.000 varianti (oltre 50 minuti). Qui lo includiamo tramite due materiali precaricati: Unity
    // compila solo le varianti usate da questi materiali (normale e con emissione per le torce).
    private static void PreloadStandardShader()
    {
        try
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null) { Debug.LogWarning("[BestieBuild] Shader Standard non trovato."); return; }
            if (!AssetDatabase.IsValidFolder(GeneratedDir)) AssetDatabase.CreateFolder("Assets", "BestieGenerated");

            Material plain = CreateMaterial("BestiePlain", shader, false);
            Material glow = CreateMaterial("BestieGlow", shader, true);

            var assets = PlayerSettings.GetPreloadedAssets().Where(a => a != null).ToList();
            assets.Add(plain);
            assets.Add(glow);
            // Gli indicatori delle abilita' usano "Sprites/Default" (trasparenza): lo si include esplicitamente nella build.
            Shader sprite = Shader.Find("Sprites/Default");
            if (sprite != null)
            {
                AssetDatabase.CreateAsset(new Material(sprite), GeneratedDir + "/BestieSprite.mat");
                assets.Add(AssetDatabase.LoadAssetAtPath<Material>(GeneratedDir + "/BestieSprite.mat"));
            }
            PlayerSettings.SetPreloadedAssets(assets.ToArray());
            AssetDatabase.SaveAssets();
            Log("Shader Standard incluso tramite materiali precaricati.");
        }
        catch (Exception e) { Debug.LogWarning("[BestieBuild] Shader: " + e.Message); }
    }

    private static Material CreateMaterial(string name, Shader shader, bool emission)
    {
        string path = GeneratedDir + "/" + name + ".mat";
        var m = new Material(shader);
        m.color = new Color(0.5f, 0.5f, 0.5f);
        if (emission)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", new Color(1f, 0.22f, 0.03f));
        }
        AssetDatabase.CreateAsset(m, path);
        return AssetDatabase.LoadAssetAtPath<Material>(path);
    }

    // Impostazioni Android esplicite: il file ProjectSettings.asset del pacchetto e' minimale
    // e Unity non ne legge tutti i valori, quindi li fissiamo qui.
    private static void ConfigureAndroid()
    {
        PlayerSettings.companyName = "Bestie D'Arme Studio";
        PlayerSettings.productName = "Bestie D'Arme";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.bestiedarme.offlinearena");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.bundleVersionCode = 1;
        // Solo OpenGL ES 3: dimezza le varianti di shader da compilare e funziona su tutti i telefoni recenti.
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        EditorUserBuildSettings.buildAppBundle = false;
        AssetDatabase.SaveAssets();
        Log("Android: IL2CPP, ARM64, GLES3, minSdk 23, landscape");
    }

    private static void Log(string message)
    {
        Debug.Log("[BestieBuild] " + message);
    }

    private static string GetArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == name) return args[i + 1];
        return null;
    }
}
#endif
