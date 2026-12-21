using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Paints a graphic, shadow or camera with a color of the current theme, keeping its alpha.
public class ThemedColor : MonoBehaviour
{
    [SerializeField] private Component _target;
    [SerializeField] private ThemeColor _color;

    private ThemeManager _themeManager;

    [Inject]
    private void Construct(ThemeManager themeManager)
    {
        _themeManager = themeManager;
    }

    private void Start()
    {
        Apply();
        _themeManager.OnThemeChanged += Apply;
    }

    private void OnDestroy()
    {
        if (_themeManager != null)
            _themeManager.OnThemeChanged -= Apply;
    }

    private void Apply()
    {
        Color color = _themeManager.Theme.Get(_color);

        switch (_target)
        {
            case Graphic graphic:
                graphic.color = WithAlpha(color, graphic.color.a);
                break;
            case Shadow shadow:
                shadow.effectColor = WithAlpha(color, shadow.effectColor.a);
                break;
            case Camera targetCamera:
                targetCamera.backgroundColor = color;
                break;
        }
    }

    private static Color WithAlpha(Color color, float alpha)
    {
        color.a = alpha;
        return color;
    }
}
