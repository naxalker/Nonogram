using DG.Tweening;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ClueCell : MonoBehaviour
{
    private const float APPEAR_DURATION = 0.25f;
    private const float LINE_PUNCH_STRENGTH = 0.15f;
    private const float LINE_PUNCH_DURATION = 0.35f;

    private Vector3 _rootScale;
    private Color _initialColor;

    private SpriteRenderer _spriteRenderer;
    private TMP_Text _countText;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _countText = GetComponentInChildren<TMP_Text>();
        _rootScale = transform.localScale;
    }

    public void SetVisuals(Color color, Color textColor, int? count)
    {
        _initialColor = color;
        _spriteRenderer.color = color;
        _countText.color = textColor;
        _countText.text = count.HasValue ? count.Value.ToString() : "";
    }
    public void SetCompleted()
    {
        Color textColor = _countText.color;
        textColor.a = 0.5f;
        _countText.color = textColor;
    }

    public void HighlightCell()
    {
        _spriteRenderer.color = Color.Lerp(_initialColor, Color.black, 0.2f);
    }

    public void ResetHighlight()
    {
        _spriteRenderer.color = _initialColor;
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

    public void FadeOut(float duration)
    {
        _spriteRenderer.DOFade(0f, duration);
        DOTween.To(() => _countText.alpha, alpha => _countText.alpha = alpha, 0f, duration)
            .SetTarget(this);
    }

    private void OnDestroy()
    {
        DOTween.Kill(this);
    }
}
