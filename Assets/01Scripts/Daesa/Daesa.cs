using TMPro;
using UnityEngine;
using System.Collections;

public class Daesa : MonoBehaviour
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private float textSpeed = 0.03f;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerJump playerJump;
    [SerializeField] private GameObject showObject;
    [SerializeField] private string showObjectName = "Show";

    [TextArea]
    [SerializeField]
    private string[] dialogues;

    private int _currentIndex;

    private Coroutine _typingCoroutine;
    private bool _isTyping;
    private string _currentSentence;
    private CanvasGroup _dialogueCanvasGroup;
    private bool _isDialogueOpen;
    public bool IsOpen => _isDialogueOpen;

    private void Start()
    {
        FindPlayerControls();
        FindShowObject();
        SetNamedTextWhite("PushX");
        SetDialogueVisible(false);
    }

    public void StartDialogue()
    {
        if (dialogues == null || dialogues.Length == 0)
        {
            return;
        }

        dialoguePanel.SetActive(true);
        SetDialogueVisible(true);

        if (dialogueText == null)
            dialogueText = dialoguePanel.GetComponentInChildren<TMP_Text>(true);

        if (dialogueText == null)
        {
            return;
        }

        dialogueText.enabled = true;
        SetDialogueTextWhite();
        SetPlayerControlLocked(true);

        _currentIndex = 0;

        ShowSentence(dialogues[_currentIndex]);
    }

    private void ShowSentence(string sentence)
    {
        _currentSentence = sentence;

        if (_typingCoroutine != null) 
            StopCoroutine(_typingCoroutine);

        _typingCoroutine = StartCoroutine(TypeText(sentence));
    }

    private IEnumerator TypeText(string sentence)
    {
        _isTyping = true;

        dialogueText.text = "";

        foreach (char c in sentence)
        {
            dialogueText.text += c;
            yield return new WaitForSecondsRealtime(textSpeed);
        }
        _isTyping = false;
    }

    private void Update()
    {
        if (showObject != null && showObject.activeSelf && Input.GetKeyDown(KeyCode.X))
            showObject.SetActive(false);

        if (!_isDialogueOpen)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (_isTyping)
            {
                StopCoroutine(_typingCoroutine);
                dialogueText.text = _currentSentence;
                _isTyping = false;
            }
            else
            {
                NextDialogue();
            }
        }
    }
    private void NextDialogue()
    {
        _currentIndex++;

        if (_currentIndex >= dialogues.Length)
        {
            EndDialogue();
            return;
        }
        ShowSentence(dialogues[_currentIndex]);
    }

    private void EndDialogue()
    {
        SetDialogueVisible(false);
        SetPlayerControlLocked(false);
        ActivateShowObject();
    }

    private void SetDialogueVisible(bool isVisible)
    {
        if (dialoguePanel == null)
            return;

        if (!dialoguePanel.activeSelf)
            dialoguePanel.SetActive(true);

        if (_dialogueCanvasGroup == null)
        {
            _dialogueCanvasGroup = dialoguePanel.GetComponent<CanvasGroup>();
            if (_dialogueCanvasGroup == null)
                _dialogueCanvasGroup = dialoguePanel.AddComponent<CanvasGroup>();
        }

        _isDialogueOpen = isVisible;
        _dialogueCanvasGroup.alpha = isVisible ? 1f : 0f;
        _dialogueCanvasGroup.interactable = isVisible;
        _dialogueCanvasGroup.blocksRaycasts = isVisible;

        if (isVisible)
            SetDialogueTextWhite();
    }

    private void SetDialogueTextWhite()
    {
        TMP_Text[] texts = dialoguePanel.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
        {
            text.color = Color.white;
            text.faceColor = Color.white;
            text.overrideColorTags = true;

            Material dialogueMaterial = text.fontMaterial;
            if (dialogueMaterial != null && dialogueMaterial.HasProperty(ShaderUtilities.ID_FaceColor))
            {
                dialogueMaterial.SetColor(ShaderUtilities.ID_FaceColor, Color.white);
                text.fontMaterial = dialogueMaterial;
            }

            UIReadability.Apply(text);
        }
    }

    private void SetNamedTextWhite(string objectName)
    {
        foreach (TMP_Text text in Resources.FindObjectsOfTypeAll<TMP_Text>())
        {
            if (text.gameObject.scene != gameObject.scene || text.gameObject.name != objectName)
                continue;

            text.color = Color.white;
            text.faceColor = Color.white;
            text.overrideColorTags = true;

            Material promptMaterial = text.fontMaterial;
            if (promptMaterial != null && promptMaterial.HasProperty(ShaderUtilities.ID_FaceColor))
            {
                promptMaterial.SetColor(ShaderUtilities.ID_FaceColor, Color.white);
                text.fontMaterial = promptMaterial;
            }

            UIReadability.Apply(text);
        }
    }

    private void SetPlayerControlLocked(bool isLocked)
    {
        FindPlayerControls();

        if (playerMovement != null)
            playerMovement.SetMovementLocked(isLocked);

        if (playerJump != null)
            playerJump.SetJumpLocked(isLocked);
    }

    private void FindPlayerControls()
    {
        if (playerMovement != null && playerJump != null)
            return;

        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
            return;

        if (playerMovement == null)
            playerMovement = player.GetComponent<PlayerMovement>();

        if (playerJump == null)
            playerJump = player.GetComponent<PlayerJump>();
    }

    private void ActivateShowObject()
    {
        FindShowObject();

        if (showObject != null)
            showObject.SetActive(true);
    }

    private void FindShowObject()
    {
        if (showObject != null)
            return;

        foreach (Transform target in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (target.name == showObjectName && target.gameObject.scene == gameObject.scene)
            {
                showObject = target.gameObject;
                return;
            }
        }
    }
}





