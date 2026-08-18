#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class GameAudioAutoSetup
{
    private const string AudioFolder = "Assets/Assetss/Undead Survivor/Audio";


    [MenuItem("Tools/Audio/Auto Assign Game Audio")]
    public static void AssignLoadedGameAudio()
    {
        GameAudio gameAudio = Object.FindFirstObjectByType<GameAudio>(FindObjectsInactive.Include);
        if (gameAudio == null)
            return;

        SerializedObject serializedAudio = new SerializedObject(gameAudio);
        bool changed = false;

        changed |= AssignExact(serializedAudio, "bgmClip", "Assets/Audio/Dungeon_music_3.wav");
        changed |= AssignExact(serializedAudio, "jumpClip", "Assets/Resources/Audio/JumpWhoosh.mp3");
        changed |= Assign(serializedAudio, "dashClip", "Range");
        changed |= Assign(serializedAudio, "maceHitClip", "Melee0");
        changed |= Assign(serializedAudio, "playerHitClip", "Hit0");
        changed |= Assign(serializedAudio, "playerDeathClip", "Dead");
        changed |= Assign(serializedAudio, "potionClip", "LevelUp");
        changed |= Assign(serializedAudio, "checkpointClip", "Win");

        if (!changed)
            return;

        serializedAudio.ApplyModifiedProperties();
        EditorUtility.SetDirty(gameAudio);
        if (gameAudio.gameObject.scene.IsValid())
            EditorSceneManager.MarkSceneDirty(gameAudio.gameObject.scene);
    }

    private static bool AssignExact(SerializedObject target, string propertyName, string assetPath)
    {
        SerializedProperty property = target.FindProperty(propertyName);
        AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        if (property == null || clip == null || property.objectReferenceValue == clip)
            return false;

        property.objectReferenceValue = clip;
        return true;
    }
    private static bool Assign(SerializedObject target, string propertyName, string clipName)
    {
        SerializedProperty property = target.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue != null)
            return false;

        string[] guids = AssetDatabase.FindAssets(clipName + " t:AudioClip", new[] { AudioFolder });
        if (guids.Length == 0)
            return false;

        string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
        property.objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
        return property.objectReferenceValue != null;
    }
}
#endif

