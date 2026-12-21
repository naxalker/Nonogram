using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(AudioSource))]
public class Cell : MonoBehaviour
{
    private const float COLOR_FADE_DURATION = 0.2f;
    private const float SCALE_DURATION = 0.15f;
    private const float APPEAR_DURATION = 0.25f;
    private const float LINE_PUNCH_STRENGTH = 0.18f;
    private const float LINE_PUNCH_DURATION = 0.35f;
    private const float VICTORY_DURATION = 0.6f;
    // Slightly bigger than the cell, so the rounded corners of neighbours overlap and the picture has no gaps.
    private const float VICTORY_COVER_FACTOR = 1.06f;

    [Header("Sounds")]
    [SerializeField] private AudioClip _correctSound;
    [SerializeField] private AudioClip _incorrectSound;


    [Header("References")]
    [SerializeField] private SpriteRenderer _fillSprite;
    [SerializeField] private SpriteRenderer _markSprite;

    private int _x, _y;
    private CellType _cellType;
    private Color _initialColor;
    private Color _filledColor;
    private Color _markedColor;
    private Color _errorColor;
    private Color _revealedColor;
    private bool _isInteractable = true;
    private float _startScale;
    private Vector3 _rootScale;

    private AudioSource _audioSource;

    public int X => _x;
    public int Y => _y;
    public bool IsInteractable => _isInteractable;
    public CellType CellType => _cellType;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _startScale = _fillSprite.transform.localScale.x;
        _rootScale = transform.localScale;
    }

    public void Setup(int y, int x, CellType cellType, Color color)
    {
        _y = y;
        _x = x;
        _revealedColor = color;
        _cellType = cellType;

        name = $"Cell_{_y}_{_x}";
    }

    public void ApplyTheme(ColorTheme theme)
    {
        _initialColor = theme.CellEmpty;
        _filledColor = theme.CellFilled;
        _markedColor = theme.CellEmpty;
        _errorColor = theme.Cross;

        GetComponent<SpriteRenderer>().color = theme.GridLines;
        _fillSprite.color = theme.CellEmpty;
        _markSprite.color = theme.Cross;
    }

    public bool Reveal(bool revealImmideately = false, bool isCorrect = true, bool withSound = true)
    {
        if (_isInteractable == false) { return false; }

        _isInteractable = false;

        if (_cellType == CellType.Empty)
        {
            _cellType = CellType.Marked;
        }

        if (revealImmideately)
        {
            _fillSprite.color = _cellType.ToBool() ? _filledColor : _markedColor;
            _markSprite.gameObject.SetActive(_cellType.ToBool() == false);
        }
        else
        {
            Sequence animationSequence = DOTween.Sequence();

            if (!isCorrect)
            {
                animationSequence.Append(
                    _fillSprite.DOColor(_errorColor, .1f)
                                .SetEase(Ease.OutQuad)
                );

                animationSequence.Join(
                    _fillSprite.transform.DOShakePosition(.25f, .08f, 20)
                                        .SetEase(Ease.OutCubic)
                );
            }

            animationSequence.Append(
                _fillSprite.transform.DOScale(_startScale * .9f, SCALE_DURATION)
                                    .From(_startScale)
                                    .SetEase(Ease.InSine)
                                    .SetLoops(2, LoopType.Yoyo)
            );

            if (_cellType.ToBool())
            {
                animationSequence.Join(
                    _fillSprite.DOColor(_filledColor, COLOR_FADE_DURATION)
                                .SetEase(Ease.OutSine)
                );
            }
            else
            {
                animationSequence.Join(
                    _fillSprite.DOColor(_markedColor, COLOR_FADE_DURATION)
                                .SetEase(Ease.OutSine)
                );

                _markSprite.gameObject.SetActive(true);

                animationSequence.Join(
                    _markSprite.DOFade(1f, COLOR_FADE_DURATION)
                                .From(0f)
                                .SetEase(Ease.OutSine)
                );
            }

            animationSequence.Play();
        }

        if (withSound)
        {
            _audioSource.clip = isCorrect ? _correctSound : _incorrectSound;
            _audioSource.Play();
        }

        return true;
    }

    public void HighlightCell()
    {
        if (_isInteractable)
        {
            _fillSprite.color = Color.Lerp(_initialColor, Color.black, 0.1f);
        }
    }

    public void ResetHighlight()
    {
        if (_isInteractable)
        {
            _fillSprite.color = _initialColor;
        }
    }

    public void AnimateAppear(float delay)
    {
        transform.DOScale(_rootScale, APPEAR_DURATION)
            .From(Vector3.zero)
            .SetEase(Ease.OutBack)
            .SetDelay(delay);
    }

    public void AnimateLineCompleted(float delay)
    {
        transform.DOComplete();
        transform.DOPunchScale(_rootScale * LINE_PUNCH_STRENGTH, LINE_PUNCH_DURATION, 6, 0.5f)
            .SetDelay(delay);
    }

    public void AnimateVictoryReveal()
    {
        _fillSprite.DOColor(_revealedColor, VICTORY_DURATION)
            .SetEase(Ease.OutBack)
            .SetDelay(0.1f);

        // Grow the fill over the cell background, so the solved grid turns into a seamless picture.
        float coverScale = GetComponent<SpriteRenderer>().sprite.bounds.size.x
                           / _fillSprite.sprite.bounds.size.x
                           * VICTORY_COVER_FACTOR;

        _fillSprite.transform.DOScale(coverScale, VICTORY_DURATION)
            .SetEase(Ease.OutBack)
            .SetDelay(0.1f);

        _markSprite.DOFade(0f, VICTORY_DURATION);
    }
}
