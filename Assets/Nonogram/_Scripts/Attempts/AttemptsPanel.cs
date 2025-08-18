using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;

public class AttemptsPanel : MonoBehaviour
{
    private const float ANIMATION_DURATION = 0.5f;

    [SerializeField] private Image[] _heartImages;

    private AttemptsManager _attemptsManager;

    [Inject]
    private void Construct(AttemptsManager attemptsManager)
    {
        _attemptsManager = attemptsManager;
    }

    private void Awake()
    {
        _attemptsManager.OnAttemptsSet += AttemptsSetHandler;
        _attemptsManager.OnAttemptsCountChanged += OnAttemptsCountChanged;
    }

    private void OnDestroy()
    {
        _attemptsManager.OnAttemptsSet -= AttemptsSetHandler;
        _attemptsManager.OnAttemptsCountChanged -= OnAttemptsCountChanged;
    }

    private void AttemptsSetHandler(int attempts)
    {
        for (int i = 0; i < _heartImages.Length; i++)
        {
            _heartImages[i].gameObject.SetActive(i < attempts);
        }
    }

    private void OnAttemptsCountChanged(int currentValue, int previousValue)
    {
        if (currentValue < previousValue &&
            previousValue > 0 &&
            previousValue <= _heartImages.Length)
        {
            int heartIndex = previousValue - 1;
            AnimateHeartDisappear(_heartImages[heartIndex]);
        }
        else if (currentValue > previousValue &&
                 currentValue <= _heartImages.Length)
        {
            int heartIndex = currentValue - 1;
            AnimateHeartAppear(_heartImages[heartIndex]);
        }
    }

    private void AnimateHeartDisappear(Image heartImage)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(heartImage.transform.DOScale(1.2f, ANIMATION_DURATION * 0.3f).SetEase(Ease.OutQuad))
                .Append(heartImage.transform.DOScale(0f, ANIMATION_DURATION * 0.7f).SetEase(Ease.OutBack))
                .Join(heartImage.DOFade(0f, ANIMATION_DURATION * 0.7f).SetEase(Ease.InQuad));
    }

    private void AnimateHeartAppear(Image heartImage)
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(heartImage.transform.DOScale(1.2f, ANIMATION_DURATION * 0.7f).SetEase(Ease.OutBack))
                .Join(heartImage.DOFade(1f, ANIMATION_DURATION * 0.7f).SetEase(Ease.OutQuad))
                .Append(heartImage.transform.DOScale(1f, ANIMATION_DURATION * 0.3f).SetEase(Ease.InQuad));
    }
}