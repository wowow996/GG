using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tuto3 : MonoBehaviour
{
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private TextMeshProUGUI tutoT;
    [SerializeField] private Image fadeImage;

    [TextArea]
    [SerializeField] private string tutorialText = "\uCCB4\uB825\uC774 \uC788\uC2B5\uB2C8\uB2E4. 0\uC774 \uB418\uBA74 \uC8FD\uC2B5\uB2C8\uB2E4.";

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


