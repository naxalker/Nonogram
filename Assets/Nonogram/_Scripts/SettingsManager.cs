using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization.Settings;
using YG;
using Zenject;
using PlayerPrefs = RedefineYG.PlayerPrefs;

public class SettingsManager : IInitializable
{
    private const string VolumeKey = "Volume";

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

    public void Initialize()
    {
        _isVolumeOn = PlayerPrefs.GetInt(VolumeKey, 1) == 1;

        InitializeLanguage();
    }

    public void ToggleVolume()
    {
        _isVolumeOn = !_isVolumeOn;

        _audioMixer.SetFloat("MasterVolume", _isVolumeOn ? 0f : -80f);

        PlayerPrefs.SetInt(VolumeKey, _isVolumeOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleLanguage()
    {
        _locale = _locale == "en" ? "ru" : "en";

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
        PlayerPrefs.SetString(LocaleKey, _locale);
        PlayerPrefs.Save();
#endif
    }

    private void InitializeLanguage()
    {
#if YandexGamesPlatform_yg
        _locale = YG2.envir.language == "ru" ? "ru" : "en";
#else
        if (PlayerPrefs.HasKey(LocaleKey))
        {
            _locale = PlayerPrefs.GetString(LocaleKey);
        }
        else
        {
            _locale = YG2.envir.language == "ru" ? "ru" : "en";
        }
#endif

        ChangeLanguage();
    }
}
