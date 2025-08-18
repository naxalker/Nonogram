using TMPro;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ClueCell : MonoBehaviour
{
    private Color _initialColor;

    private SpriteRenderer _spriteRenderer;
    private TMP_Text _countText;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _countText = GetComponentInChildren<TMP_Text>();
    }

    public void SetVisuals(Color color, int? count)
    {
        _initialColor = color;
        _spriteRenderer.color = color;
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
}
