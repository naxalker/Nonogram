using UnityEngine;
using Zenject;
using System.Linq;
using System;
using UnityEngine.Localization;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Settings;

public class MainPanel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NextLevelButton _nextLevelButton;
    [SerializeField] private ContinueButton _continueButton;
    [SerializeField] private LocalizedString _startGameString;
    [SerializeField] private LocalizedString _nextLevelString;

    private SavesManager _savesManager;
    private GameSceneLoader _gameSceneLoader;
    private LevelConfig[] _levelConfigs;

    [Inject]
    private void Construct(SavesManager savesManager, GameSceneLoader gameSceneLoader, LevelConfig[] levelConfigs)
    {
        _savesManager = savesManager;
        _gameSceneLoader = gameSceneLoader;
        _levelConfigs = levelConfigs;
    }

    private void Awake()
    {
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
        SetupPlayButtons();
    }

    private void SelectedLocaleChangedHandler(Locale locale)
    {
        SetupPlayButtons();
    }

    private async void SetupPlayButtons()
    {
        IReadOnlyLevelData lastPlayedLevel
            = _savesManager.LastPlayedLevel;

        // Показать кнопку продолжения для незавершенного уровня
        if (lastPlayedLevel?.Progress < 1f)
        {
            SetupContinueButton(lastPlayedLevel);
            return;
        }

        // Настроить кнопку следующего уровня
        LevelConfig nextLevel
            = GetNextLevel(lastPlayedLevel?.LevelId ?? 0);

        string buttonText
            = lastPlayedLevel == null
                ? await _startGameString.GetLocalizedStringAsync()
                : await _nextLevelString.GetLocalizedStringAsync();

        SetupNextLevelButton(buttonText, nextLevel);
    }

    private void SetupContinueButton(IReadOnlyLevelData levelData)
    {
        LevelConfig levelConfig = Array.Find(_levelConfigs, config => config.LevelId == levelData.LevelId);
        if (levelConfig == null)
        {
            Debug.LogError($"LevelConfig for level ID {levelData.LevelId} not found.");
            return;
        }

        _continueButton.Setup(
            levelConfig.LevelDifficulty,
            Array.IndexOf(_levelConfigs, levelConfig) + 1,
            levelData.Progress,
            () => _gameSceneLoader.LoadLevel(levelData.LevelId)
        );
    }

    private void SetupNextLevelButton(string buttonText, LevelConfig levelConfig)
    {
        _nextLevelButton.Setup(
            buttonText,
            levelConfig.LevelDifficulty,
            Array.IndexOf(_levelConfigs, levelConfig) + 1,
            () => _gameSceneLoader.LoadLevel(levelConfig.LevelId)
        );
    }

    private LevelConfig GetNextLevel(int lastPlayedLevelId)
    {
        // Следующий непройденный уровень после последнего
        LevelConfig nextLevel = _levelConfigs.FirstOrDefault(config =>
            config.LevelId > lastPlayedLevelId && !_savesManager.LevelsData[config.LevelId].IsCompleted);

        // Первый непройденный уровень в списке
        nextLevel ??= _levelConfigs.FirstOrDefault(config =>
            !_savesManager.LevelsData[config.LevelId].IsCompleted);

        // Случайный уровень если все пройдены, или первый уровень для новых игроков
        return nextLevel ?? _levelConfigs[UnityEngine.Random.Range(0, _levelConfigs.Length)];
    }
}
