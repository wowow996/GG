using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class UITextColorFixer : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureRunner();
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureRunner();
    }

    private static void EnsureRunner()
    {
        if (Object.FindAnyObjectByType<UITextColorFixer>() != null)
            return;

        GameObject runner = new GameObject("UITextColorFixer");
        runner.hideFlags = HideFlags.HideAndDontSave;
        runner.AddComponent<UITextColorFixer>();
    }

    private IEnumerator Start()
    {
        while (true)
        {
            ApplyAllDarkText();
            yield return new WaitForSecondsRealtime(0.5f);
        }
    }

    private void OnEnable()
    {
        ApplyAllDarkText();
    }

    private static void ApplyAllDarkText()
    {
        TMP_Text[] texts = Resources.FindObjectsOfTypeAll<TMP_Text>();
        foreach (TMP_Text text in texts)
        {
            if (text == null || !text.gameObject.scene.IsValid())
                continue;

            UIReadability.ApplyIfDark(text);
        }
    }
}
