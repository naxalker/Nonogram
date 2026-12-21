using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;

public class AttemptsPanel : MonoBehaviour
{
    private const float ANIMATION_DURATION = 0.5f;
    private const float STAR_DURATION = 0.3f;
    private const float STAR_DELAY = 0.2f;
    private const float STARS_PANEL_SCALE = 1.3f;

    [SerializeField] private Image[] _heartImages;
    [SerializeField] private Sprite _starSprite;
    [SerializeField] private Color _missedStarColor;

    private AttemptsManager _attemptsManager;
    private LevelManager _levelManager;

    [Inject]
    private void Construct(AttemptsManager attemptsManager, LevelManager levelManager)
    {
        _attemptsManager = attemptsManager;
        _levelManager = levelManager;
    }

    private void Awake()
    {
        _attemptsManager.OnAttemptsSet += AttemptsSetHandler;
        _attemptsManager.OnAttemptsCountChanged += OnAttemptsCountChanged;
        _levelManager.OnGameOver += GameOverHandler;
    }

    private void OnDestroy()
    {
        _attemptsManager.OnAttemptsSet -= AttemptsSetHandler;
        _attemptsManager.OnAttemptsCountChanged -= OnAttemptsCountChanged;
        _levelManager.OnGameOver -= GameOverHandler;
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

    // Every heart kept until the end turns into a star.
    private void GameOverHandler(bool isVictory)
    {
        if (!isVictory)
            return;

        transform.DOScale(STARS_PANEL_SCALE, STAR_DURATION).SetEase(Ease.OutBack);

        for (int i = 0; i < _heartImages.Length; i++)
        {
            AnimateStarAppear(_heartImages[i], i < _attemptsManager.AttemptsCount, (i + 1) * STAR_DELAY);
        }
    }

    private void AnimateStarAppear(Image heartImage, bool isEarned, float delay)
    {
        heartImage.gameObject.SetActive(true);

        DOTween.Sequence()
            .AppendInterval(delay)
            .Append(heartImage.transform.DOScale(0f, STAR_DURATION * 0.5f).SetEase(Ease.InQuad))
            .AppendCallback(() =>
            {
                heartImage.sprite = _starSprite;
                heartImage.color = isEarned ? Color.white : _missedStarColor;
            })
            .Append(heartImage.transform.DOScale(1f, STAR_DURATION).SetEase(Ease.OutBack));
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