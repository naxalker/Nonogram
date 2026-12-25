using UnityEngine;
using UnityEngine.UI;

// Repeats full-screen overlays of the interface (popup dimming, scene fade) on the sides of wide screens:
// the board takes the whole window, the interface only the middle column.
public class SideOverlay : MonoBehaviour
{
    [SerializeField] private Camera _uiCamera;
    [SerializeField] private Image _leftSide;
    [SerializeField] private Image _rightSide;
    // From bottom to top.
    [SerializeField] private Image[] _overlays;

    private void LateUpdate()
    {
        _leftSide.rectTransform.anchorMax = new Vector2(_uiCamera.rect.xMin, 1f);
        _rightSide.rectTransform.anchorMin = new Vector2(_uiCamera.rect.xMax, 0f);

        Color color = GetOverlayColor();
        _leftSide.color = color;
        _rightSide.color = color;
    }

    private Color GetOverlayColor()
    {
        Color result = Color.clear;

        foreach (Image overlay in _overlays)
        {
            if (!overlay.isActiveAndEnabled) continue;

            // Includes the fading of the parent canvas groups.
            float alpha = overlay.color.a * overlay.canvasRenderer.GetInheritedAlpha();

            if (alpha <= 0f) continue;

            float resultAlpha = alpha + result.a * (1f - alpha);
            result = Color.Lerp(result, overlay.color, alpha / resultAlpha);
            result.a = resultAlpha;
        }

        return result;
    }
}
