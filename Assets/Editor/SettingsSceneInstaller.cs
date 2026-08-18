#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SettingsSceneInstaller
{
    private const string SourceScenePath = "Assets/00Scenes/00First.unity";
    private const string PrefabPath = "Assets/03Prefab/Settings.prefab";

    private static readonly string[] TargetScenePaths =
    {
        "Assets/00Scenes/01Tutorial.unity",
        "Assets/00Scenes/02Chapter.unity",
        "Assets/00Scenes/03Store.unity",
        "Assets/00Scenes/04GoBoss.unity",
        "Assets/00Scenes/05Boss.unity"
    };


    [MenuItem("Tools/Audio/Install Settings In Gameplay Scenes")]
    public static void Install()
    {
        if (Application.isPlaying || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        Scene sourceScene = SceneManager.GetSceneByPath(SourceScenePath);
        bool openedSource = !sourceScene.isLoaded;
        if (openedSource)
            sourceScene = EditorSceneManager.OpenScene(SourceScenePath, OpenSceneMode.Additive);

        GameObject sourceSettings = FindNamedObject(sourceScene, "Settings");
        if (sourceSettings == null)
        {
            if (openedSource) EditorSceneManager.CloseScene(sourceScene, true);
            return;
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(sourceSettings, PrefabPath);
        if (openedSource)
            EditorSceneManager.CloseScene(sourceScene, true);

        if (prefab == null)
        {
            return;
        }

        int installedCount = 0;
        foreach (string scenePath in TargetScenePaths)
        {
            Scene loadedScene = SceneManager.GetSceneByPath(scenePath);
            bool openedTarget = !loadedScene.isLoaded;
            Scene targetScene = openedTarget
                ? EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive)
                : loadedScene;
            if (FindNamedObject(targetScene, "Settings") != null)
            {
                if (openedTarget) EditorSceneManager.CloseScene(targetScene, true);
                continue;
            }

            Canvas canvas = FindCanvas(targetScene);
            if (canvas == null)
            {
                if (openedTarget) EditorSceneManager.CloseScene(targetScene, true);
                continue;
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, targetScene);
            instance.transform.SetParent(canvas.transform, false);
            instance.name = "Settings";
            EditorSceneManager.MarkSceneDirty(targetScene);
            EditorSceneManager.SaveScene(targetScene);
            if (openedTarget) EditorSceneManager.CloseScene(targetScene, true);
            installedCount++;
        }

        AssetDatabase.SaveAssets();
    }

    private static GameObject FindNamedObject(Scene scene, string objectName)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform item in transforms)
            {
                if (item.name == objectName)
                    return item.gameObject;
            }
        }

        return null;
    }

    private static Canvas FindCanvas(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Canvas canvas = root.GetComponentInChildren<Canvas>(true);
            if (canvas != null)
                return canvas;
        }

        return null;
    }
}
#endif
