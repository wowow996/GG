using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tuto4 : MonoBehaviour
{
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private TextMeshProUGUI tutoT;
    [SerializeField] private Image fadeImage;

    [TextArea]
    [SerializeField] private string tutorialText = "\uB9C8\uC6B0\uC2A4\uB97C \uB3CC\uB824 \uCCA0\uD1F4\uB97C \uD718\uB450\uB974\uC138\uC694.";

    private bool _played;

    private void Start()
    {
        tutorialUI.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_played)
            return;

        if (!other.CompareTag("Player"))
            return;

        _played = true;

        tutorialUI.SetActive(true);

        Color imageColor = fadeImage.color;
        imageColor.a = 0;
        fadeImage.color = imageColor;

        Color textColor = tutoT.color;
        textColor.a = 0;
        tutoT.color = textColor;

        tutoT.text = tutorialText;
        UIReadability.Apply(tutoT);

        Sequence seq = DOTween.Sequence();

        seq.Append(fadeImage.DOFade(0.7f, 0.5f));
        seq.Join(tutoT.DOFade(1f, 0.5f));

        seq.AppendInterval(3f);

        seq.Append(tutoT.DOFade(0f, 1f));
        seq.Join(fadeImage.DOFade(0f, 1f));

        seq.OnComplete(() =>
        {
            tutorialUI.SetActive(false);
        });
    }
}


