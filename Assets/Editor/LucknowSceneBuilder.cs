using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LucknowSceneBuilder
{
    [MenuItem("Lucknow City/Create Starter Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("City Bootstrap").AddComponent<CityBootstrap>();
        EditorSceneManager.SaveScene(scene, "Assets/LucknowCity.unity");
        Debug.Log("Starter scene created at Assets/LucknowCity.unity. Press Play to test.");
    }
}
