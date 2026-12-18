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

    public static void BuildAndroid()
    {
        try
        {
            EnsureScene();
            EnsureStandardShaderIncluded();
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

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log("[BestieBuild] Risultato: " + report.summary.result + " - " + apkPath);
            if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            EditorApplication.Exit(1);
        }
    }

    // Il progetto non contiene una scena salvata: ne crea una vuota (il gioco si avvia da BestieV27Bootstrap).
    private static void EnsureScene()
    {
        if (EditorBuildSettings.scenes.Any(s => s.enabled)) return;
        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("[BestieBuild] Scena creata e aggiunta alla build: " + ScenePath);
    }

    // Il codice usa Shader.Find("Standard"): senza questo lo shader puo' essere escluso dall'APK.
    private static void EnsureStandardShaderIncluded()
    {
        try
        {
            var gs = AssetDatabase.LoadAssetAtPath<GraphicsSettings>("ProjectSettings/GraphicsSettings.asset");
            Shader shader = Shader.Find("Standard");
            if (gs == null || shader == null) { Debug.LogWarning("[BestieBuild] Impossibile aggiungere lo shader Standard."); return; }
            var so = new SerializedObject(gs);
            SerializedProperty list = so.FindProperty("m_AlwaysIncludedShaders");
            if (list == null) return;
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == shader) return;
            list.arraySize++;
            list.GetArrayElementAtIndex(list.arraySize - 1).objectReferenceValue = shader;
            so.ApplyModifiedProperties();
            AssetDatabase.SaveAssets();
            Debug.Log("[BestieBuild] Shader Standard aggiunto agli Always Included Shaders.");
        }
        catch (Exception e) { Debug.LogWarning("[BestieBuild] Shader: " + e.Message); }
    }

    // Impostazioni Android esplicite: il file ProjectSettings.asset del pacchetto e' minimale
    // e Unity non ne legge tutti i valori, quindi li fissiamo qui.
    private static void ConfigureAndroid()
    {
        PlayerSettings.companyName = "Bestie D'Arme Studio";
        PlayerSettings.productName = "Bestie D'Arme - Offline Arena";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.bestiedarme.offlinearena");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.bundleVersionCode = 1;
        EditorUserBuildSettings.buildAppBundle = false;
        AssetDatabase.SaveAssets();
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
