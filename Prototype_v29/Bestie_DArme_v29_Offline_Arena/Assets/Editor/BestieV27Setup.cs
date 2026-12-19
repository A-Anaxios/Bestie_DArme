#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public static class BestieV27Setup
{
    [MenuItem("Bestie D'Arme/v27 - Crea scena Arena Offline")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        string path = "Assets/BestieV27_OfflineArena.unity";
        EditorSceneManager.SaveScene(scene, path);
        var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(s => s.path == path)) list.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = list.ToArray();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Bestie D'Arme v27", "Scena creata. Premi Play per avviare l'arena offline.", "OK");
    }
}
#endif
