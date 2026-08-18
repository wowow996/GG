using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    private const string FirstSceneName = "00First";
    private const string GameOverSceneName = "GameOver";
    private const string ClearSceneName = "Clear";
    private const string RestartSceneName = "00First";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != FirstSceneName && scene.name != GameOverSceneName && scene.name != ClearSceneName)
            return;

        Time.timeScale = 1f;

        if (scene.name == FirstSceneName)
            EnsureFirstSceneExitButton();

        BindButtons();
    }

    private static void BindButtons()
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            string buttonText = label == null ? string.Empty : label.text.Trim();

            if (button.name == "Restart" || buttonText == "Restart")
            {
                button.onClick.RemoveListener(Restart);
                button.onClick.AddListener(Restart);
            }
            else if (IsExitButton(button, buttonText))
            {
                button.onClick.RemoveListener(Exit);
                button.onClick.AddListener(Exit);
            }
        }
    }

    private static void EnsureFirstSceneExitButton()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null || HasExitButton())
            return;

        GameObject buttonObject = new GameObject("Exit", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-32f, 32f);
        rect.sizeDelta = new Vector2(160f, 56f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.08f, 0.08f, 0.08f, 0.85f);

        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(Exit);

        GameObject textObject = new GameObject("Text (TMP)", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = "Exit";
        text.fontSize = 28f;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        UIReadability.Apply(text);
    }

    private static bool HasExitButton()
    {
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Button button in buttons)
        {
            TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
            string buttonText = label == null ? string.Empty : label.text.Trim();
            if (IsExitButton(button, buttonText))
                return true;
        }

        return false;
    }

    private static bool IsExitButton(Button button, string buttonText)
    {
        return button.name == "Exit"
               || button.name == "Quit"
               || buttonText == "Exit"
               || buttonText == "Quit";
    }

    public void RestartGame()
    {
        Restart();
    }

    public void ExitGame()
    {
        Exit();
    }

    public static void Restart()
    {
        Time.timeScale = 1f;
        CheckpointData.Clear();
        ShopInventory.Clear();
        SceneManager.LoadScene(RestartSceneName);
    }

    public static void Exit()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

