using UnityEngine;

public class OpenUI : MonoBehaviour
{
    [SerializeField] private GameObject targetUI;

    public void Open()
    {
        targetUI.SetActive(true);
    }
}

