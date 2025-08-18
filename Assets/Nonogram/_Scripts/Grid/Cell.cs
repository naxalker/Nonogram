using UnityEngine;
using DG.Tweening;

[RequireComponent(typeof(AudioSource))]
public class Cell : MonoBehaviour
{
    private const float COLOR_FADE_DURATION = 0.2f;
    private const float SCALE_DURATION = 0.15f;

    [Header("Color Settings")]
    [SerializeField] private Color _filledColor;
    [SerializeField] private Color _markedColor;
    [SerializeField] private Color _errorColor;

    [Header("Sounds")]
    [SerializeField] private AudioClip _correctSound;
    [SerializeField] private AudioClip _incorrectSound;


    [Header("References")]
    [SerializeField] private SpriteRenderer _fillSprite;
    [SerializeField] private SpriteRenderer _markSprite;

    private int _x, _y;
    private CellType _cellType;
    private Color _initialColor;
    private Color _revealedColor;
    private bool _isInteractable = true;
    private float _startScale;

    private AudioSource _audioSource;

    public int X => _x;
    public int Y => _y;
    public bool IsInteractable => _isInteractable;
    public CellType CellType => _cellType;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _startScale = _fillSprite.transform.localScale.x;
        _initialColor = _fillSprite.color;
    }

    public void Setup(int y, int x, CellType cellType, Color color)
    {
        _y = y;
        _x = x;
        _revealedColor = color;
        _cellType = cellType;

        name = $"Cell_{_y}_{_x}";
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

    public void AnimateVictoryReveal()
    {
        _fillSprite.DOColor(_revealedColor, 0.6f)
            .SetEase(Ease.OutBack)
            .SetDelay(0.1f);

        _markSprite.DOFade(0f, 0.6f);
    }
}
