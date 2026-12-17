#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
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

            string outDir = GetArg("-customBuildPath") ?? "build/Android";
            string name = GetArg("-customBuildName") ?? "Bestie_DArme";
            Directory.CreateDirectory(outDir);
            string apkPath = Path.Combine(outDir, name + ".apk");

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

    private static void ConfigureAndroid()
    {
        EditorUserBuildSettings.buildAppBundle = false;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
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
