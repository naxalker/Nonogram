using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Shows one of the themes in the settings and highlights it while it is selected.
public class ThemeSwatch : MonoBehaviour
{
    private const float SELECTED_SCALE = 1.25f;

    [SerializeField] private ColorTheme _theme;
    [SerializeField] private Image _outline;
    [SerializeField] private Image _background;
    [SerializeField] private Image _dot;

    private ThemeManager _themeManager;

    [Inject]
    private void Construct(ThemeManager themeManager)
    {
        _themeManager = themeManager;
    }

    private void Start()
    {
        _background.color = _theme.Background;
        _dot.color = _theme.Primary;

        UpdateSelection();
        _themeManager.OnThemeChanged += UpdateSelection;
    }

    private void OnDestroy()
    {
        if (_themeManager != null)
            _themeManager.OnThemeChanged -= UpdateSelection;
    }

    private void UpdateSelection()
    {
        bool isSelected = _themeManager.Theme == _theme;

        _outline.color = isSelected ? _themeManager.Theme.Primary : _themeManager.Theme.SurfaceShadow;
        transform.localScale = Vector3.one * (isSelected ? SELECTED_SCALE : 1f);
    }
}
