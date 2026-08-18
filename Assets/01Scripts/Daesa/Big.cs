using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
public class Big : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image Icon;
    private Color parksungxi;
    private RectTransform _rt;
    private float _sp;
    private void Start()
    {
        parksungxi = Icon.color;
        parksungxi.a = 0;
        Icon.color = parksungxi;
        _rt = GetComponent<RectTransform>();
        _sp = _rt.localScale.x;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        parksungxi.a = 1;
        Icon.color = parksungxi;
        _rt.DOScale(_sp + 0.5f,1f).SetEase(Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        parksungxi.a = 0;
        Icon.color = parksungxi;
        _rt.DOScale(_sp,1f).SetEase(Ease.InSine);
    }
}

