#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BestieV27Setup
{
    [MenuItem("Bestie D'Arme/v30 - Crea scene Menu e Arena")]
    public static void CreateScenes()
    {
        string[] paths = { "Assets/BestieMenu.unity", "Assets/BestieArena.unity" };
        foreach (string path in paths)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, path);
        }
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(paths[0], true),
            new EditorBuildSettingsScene(paths[1], true)
        };
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Bestie D'Arme v30", "Scene create. Apri BestieMenu e premi Play per avviare il gioco dal menu.", "OK");
    }
}
#endif
