using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization.Settings;
using Zenject;

public class SettingsManager : IInitializable
{
    private const string VolumeKey = "Volume";

    private const string DEFAULT_LOCALE = "en";
    private static readonly string[] LOCALES = { "en", "ru", "es", "pt", "de", "fr", "tr" };
    private static readonly string[] LANGUAGE_NAMES =
        { "English", "Русский", "Español", "Português", "Deutsch", "Français", "Türkçe" };

#if !YandexGamesPlatform_yg
    private const string LocaleKey = "Locale";
#endif
    private bool _isVolumeOn;
    private string _locale;

    private readonly GameSceneLoader _gameSceneLoader;
    private readonly AudioMixer _audioMixer;
    private readonly SignalBus _signalBus;

    public SettingsManager(
        AudioMixer audioMixer,
        GameSceneLoader gameSceneLoader,
        SignalBus signalBus)
    {
        _audioMixer = audioMixer;
        _gameSceneLoader = gameSceneLoader;
        _signalBus = signalBus;
    }

    public bool IsVolumeOn => _isVolumeOn;
    public string Locale => _locale;
    public string LanguageName => LANGUAGE_NAMES[Array.IndexOf(LOCALES, _locale)];

    public void Initialize()
    {
        _isVolumeOn = PlatformBridge.Service.GetInt(VolumeKey, 1) == 1;

        InitializeLanguage();
    }

    public void ToggleVolume()
    {
        _isVolumeOn = !_isVolumeOn;

        _audioMixer.SetFloat("MasterVolume", _isVolumeOn ? 0f : -80f);

        PlatformBridge.Service.SetInt(VolumeKey, _isVolumeOn ? 1 : 0);
        PlatformBridge.Service.Save();
    }

    public void ToggleLanguage()
    {
        _locale = LOCALES[(Array.IndexOf(LOCALES, _locale) + 1) % LOCALES.Length];

        ChangeLanguage();
    }

    public void ResetProgress()
    {
        _signalBus.Fire(new ProgressResetSignal());
        _gameSceneLoader.LoadMainMenu();
    }

    private async void ChangeLanguage()
    {
        await LocalizationSettings.InitializationOperation;
        LocalizationSettings.SelectedLocale =
            LocalizationSettings.AvailableLocales.GetLocale(_locale);

#if !YandexGamesPlatform_yg
        PlatformBridge.Service.SetString(LocaleKey, _locale);
        PlatformBridge.Service.Save();
#endif
    }

    private void InitializeLanguage()
    {
#if YandexGamesPlatform_yg
        _locale = GetPlatformLocale();
#else
        if (PlatformBridge.Service.HasKey(LocaleKey))
        {
            _locale = PlatformBridge.Service.GetString(LocaleKey, null);
        }
        else
        {
            _locale = GetPlatformLocale();
        }
#endif

        ChangeLanguage();
    }

    private static string GetPlatformLocale()
    {
        // Some platforms add a region, like "pt-BR".
        string language = PlatformBridge.Service.GetLanguage()?.Split('-', '_')[0].ToLowerInvariant();

        return Array.IndexOf(LOCALES, language) >= 0 ? language : DEFAULT_LOCALE;
    }
}
