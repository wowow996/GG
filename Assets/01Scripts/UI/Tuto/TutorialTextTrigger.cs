using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TutorialTextTrigger : MonoBehaviour
{
    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private TextMeshProUGUI tutorialTextUI;
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeInTime = 0.5f;
    [SerializeField] private float showTime = 3f;
    [SerializeField] private float fadeOutTime = 1f;
    [SerializeField] private float backgroundAlpha = 0.7f;

    [TextArea]
    [SerializeField] private string tutorialText;

    private bool _played;
    private Sequence _sequence;

    private void Start()
    {
        if (tutorialUI != null)
            tutorialUI.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_played || !other.CompareTag("Player"))
            return;

        _played = true;
        PlayTutorial();
    }

    private void PlayTutorial()
    {
        if (tutorialUI == null || tutorialTextUI == null || fadeImage == null)
            return;

        tutorialUI.SetActive(true);
        tutorialTextUI.text = tutorialText;
        UIReadability.Apply(tutorialTextUI);

        SetAlpha(fadeImage, 0f);
        SetAlpha(tutorialTextUI, 0f);

        _sequence?.Kill();
        _sequence = DOTween.Sequence();
        _sequence.Append(fadeImage.DOFade(backgroundAlpha, fadeInTime));
        _sequence.Join(tutorialTextUI.DOFade(1f, fadeInTime));
        _sequence.AppendInterval(showTime);
        _sequence.Append(tutorialTextUI.DOFade(0f, fadeOutTime));
        _sequence.Join(fadeImage.DOFade(0f, fadeOutTime));
        _sequence.OnComplete(() => tutorialUI.SetActive(false));
    }

    private void SetAlpha(Graphic graphic, float alpha)
    {
        Color color = graphic.color;
        color.a = alpha;
        graphic.color = color;
    }
}



