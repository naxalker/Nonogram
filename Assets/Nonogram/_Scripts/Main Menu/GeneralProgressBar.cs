using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Slider))]
public class GeneralProgressBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private LocalizedString _progressString;

    private Slider _progressBar;

    private SavesManager _savesManager;
    private LevelConfig[] _levelConfigs;

    [Inject]
    private void Construct(SavesManager savesManager, LevelConfig[] levelConfigs)
    {
        _savesManager = savesManager;
        _levelConfigs = levelConfigs;
    }

    private void Awake()
    {
        _progressBar = GetComponent<Slider>();

        LocalizationSettings.SelectedLocaleChanged +=
            SelectedLocaleChangedHandler;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -=
            SelectedLocaleChangedHandler;
    }

    private void Start()
    {
        UpdateProgressBar();
    }

    private void SelectedLocaleChangedHandler(Locale locale)
    {
        UpdateProgressBar();
    }

    private async void UpdateProgressBar()
    {
        int completedLevels = _savesManager.LevelsData
            .Where(level => level.Value.IsCompleted)
            .Count();

        _progressBar.value = completedLevels / (float)_levelConfigs.Length;

        _progressString.Arguments =
            new object[] { completedLevels, _levelConfigs.Length };

        _progressText.text = await _progressString.GetLocalizedStringAsync();
    }
}
