using System;
using UnityEngine;

public class ThemeManager
{
    public event Action OnThemeChanged;

    private const string THEME_KEY = "Theme";

    private readonly ColorTheme[] _themes;
    private int _themeIndex;

    // Created when the first scene is injected, after the platform (and its saves) is initialized.
    public ThemeManager(ColorTheme[] themes)
    {
        _themes = themes;
        _themeIndex = Mathf.Clamp(PlatformBridge.Service.GetInt(THEME_KEY, 0), 0, _themes.Length - 1);
    }

    public ColorTheme Theme => _themes[_themeIndex];

    public void NextTheme()
    {
        _themeIndex = (_themeIndex + 1) % _themes.Length;

        PlatformBridge.Service.SetInt(THEME_KEY, _themeIndex);
        PlatformBridge.Service.Save();

        OnThemeChanged?.Invoke();
    }
}
