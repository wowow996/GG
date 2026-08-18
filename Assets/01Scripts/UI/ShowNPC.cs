using UnityEngine;
using TMPro;

public class ShowNPC : MonoBehaviour
{
    [SerializeField] private GameObject interactUI;
    [SerializeField] private string interactUIName = "PushE";
    [SerializeField] private Daesa dialogueUI;
    [SerializeField] private Vector3 uiWorldOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private GameObject closeTargetUI;
    [SerializeField] private string closeTargetUIName = "Show";

    private bool _canInteract;
    private bool _isTalking;
    private RectTransform _interactRect;

    private void Awake()
    {
        if (interactUI == null)
            interactUI = FindInteractUI();

        if (dialogueUI == null)
            dialogueUI = FindObjectOfType<Daesa>();

        if (closeTargetUI == null)
            closeTargetUI = FindSceneObject(closeTargetUIName);
    }

    private void Start()
    {
        SetInteractUI(false);
    }

    private void Update()
    {
        if (closeTargetUI == null)
            closeTargetUI = FindSceneObject(closeTargetUIName);

        bool isCloseTargetOpen = closeTargetUI != null && closeTargetUI.activeSelf;

        if (isCloseTargetOpen)
        {
            SetInteractUI(false);

            if (Input.GetKeyDown(KeyCode.X))
                closeTargetUI.SetActive(false);

            return;
        }

        if (_isTalking && dialogueUI != null && !dialogueUI.IsOpen)
        {
            _isTalking = false;
            SetInteractUI(_canInteract);
        }

        if (_canInteract && !_isTalking && Input.GetKeyDown(KeyCode.E))
        {
            if (dialogueUI == null)
            {
                return;
            }

            _isTalking = true;
            SetInteractUI(false);
            dialogueUI.StartDialogue();
        }
    }

    private void LateUpdate()
    {
        if (interactUI == null || !interactUI.activeSelf || _interactRect == null || Camera.main == null)
            return;

        _interactRect.position = Camera.main.WorldToScreenPoint(transform.position + uiWorldOffset);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        _canInteract = true;
        SetInteractUI(!_isTalking);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        _canInteract = false;
        _isTalking = false;
        SetInteractUI(false);
    }

    private void SetInteractUI(bool isActive)
    {
        if (interactUI == null)
            interactUI = FindInteractUI();

        if (interactUI != null)
        {
            if (_interactRect == null)
                _interactRect = interactUI.GetComponent<RectTransform>();

            UIReadability.ApplyAllIn(interactUI);
            interactUI.SetActive(isActive);
            return;
        }
    }

    private GameObject FindInteractUI()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            if (child.name == interactUIName)
                return child.gameObject;
        }

        foreach (Transform target in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (target.name == interactUIName && target.gameObject.scene == gameObject.scene) 
                return target.gameObject;
        }

        return CreateInteractUI();
    }

    private GameObject FindSceneObject(string targetName)
    {
        foreach (Transform target in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (target.name == targetName && target.gameObject.scene == gameObject.scene)
                return target.gameObject;
        }

        return null;
    }

    private GameObject CreateInteractUI()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null)
            return null;

        GameObject pushE = new GameObject(interactUIName, typeof(RectTransform), typeof(TextMeshProUGUI));
        pushE.transform.SetParent(canvas.transform, false);

        RectTransform rect = pushE.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(220f, 70f);
        rect.localScale = Vector3.one;

        TextMeshProUGUI text = pushE.GetComponent<TextMeshProUGUI>();
        text.text = "Press E";
        text.fontSize = 36f;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.raycastTarget = false;
        UIReadability.Apply(text);

        _interactRect = rect;
        return pushE;
    }
}



