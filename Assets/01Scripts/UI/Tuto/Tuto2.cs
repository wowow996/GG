using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tuto2 : MonoBehaviour
{
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private TextMeshProUGUI tutoT;
    [SerializeField] private Image fadeImage;

    [TextArea]
    [SerializeField] private string tutorialText = "Space?????쑎 ?癒곕늄??뤾쉭??";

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


