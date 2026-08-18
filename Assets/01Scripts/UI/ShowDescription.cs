using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ShowDescription : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject go;
    [SerializeField] private TextMeshProUGUI name;
    [SerializeField] private TextMeshProUGUI descrition;
    [SerializeField] private Description descriptionSo;

    public void OnPointerEnter(PointerEventData eventData)
    {
        go.SetActive(true);
        name.text = descriptionSo.itemName;
        descrition.text = descriptionSo.itemDescription;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        go.SetActive(false);
        name.text = null;
        descrition.text = null;
    }
}

