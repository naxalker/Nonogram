using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using Zenject;

public class LevelsPanel : MonoBehaviour
{
    [Header("Dropdown Settings")]
    [SerializeField] private TMP_Dropdown _dropdown;

    [Header("Buttons Settings")]
    [SerializeField] private LevelButton _levelButtonPrefab;
    [SerializeField] private Transform _buttonsContainer;
    [SerializeField] private Sprite _notCompletedSprite;

    [Space]

    [SerializeField] private Color _completedColor;

    [Space]

    [SerializeField] private LocalizedString _progressString;

    private LevelConfig[] _levelConfigs;
    private GameSceneLoader _gameSceneLoader;
    private SavesManager _savesManager;
    private ThemeManager _themeManager;

    [Inject]
    private void Construct(LevelConfig[] levelConfigs, GameSceneLoader gameSceneLoader, SavesManager savesManager, ThemeManager themeManager)
    {
        _levelConfigs = levelConfigs;
        _gameSceneLoader = gameSceneLoader;
        _savesManager = savesManager;
        _themeManager = themeManager;
    }

    private void Awake()
    {
        _dropdown.onValueChanged
            .AddListener(DropdownValueChangedHandler);
    }

    private void OnEnable()
    {
        CreateSortedLevelButtons(LevelDifficulty.Easy);
    }

    private void DropdownValueChangedHandler(int index)
    {
        CreateSortedLevelButtons((LevelDifficulty)_dropdown.value);
    }

    private void CreateSortedLevelButtons(LevelDifficulty difficulty)
    {
        foreach (Transform child in _buttonsContainer)
        {
            Destroy(child.gameObject);
        }

        // Sort configs by completion status (in-progress first, then not started, then completed)
        LevelConfig[] configs = _levelConfigs
            .Where(config => config.LevelDifficulty == difficulty)
            .OrderBy(config =>
            {
                LevelData data = _savesManager.LevelsData[config.LevelId];
                return data.IsCompleted ? 2 : data.Progress > 0 ? 0 : 1;
            })
            .ToArray();

        foreach (LevelConfig config in configs)
            CreateLevelButton(config);
    }

    private async void CreateLevelButton(
        LevelConfig levelConfig)
    {
        LevelButton levelButton =
            Instantiate(_levelButtonPrefab, _buttonsContainer);

        LevelData levelData = _savesManager.LevelsData[levelConfig.LevelId];

        bool isCompleted = levelData.IsCompleted;
        float progress = levelData.Progress;

        Color bgColor = isCompleted
            ? _completedColor
            : progress > 0
                ? _themeManager.Theme.Accent
                : _themeManager.Theme.Primary;

        Sprite sprite = isCompleted
            ? levelConfig.ColoredSprite
            : _notCompletedSprite;

        string levelName;

        if (isCompleted)
        {
            levelName = await levelConfig.Name.GetLocalizedStringAsync();
        }
        else
        {
            if (progress > 0)
            {
                _progressString.Arguments =
                    new object[] { Mathf.RoundToInt(progress * 100) };
                levelName =
                    await _progressString.GetLocalizedStringAsync();
            }
            else
            {
                levelName = "???";
            }
        }

        string size =
            $"{levelConfig.OutlineSprite.texture.width}x"
            + $"{levelConfig.OutlineSprite.texture.height / 2}";

        levelButton
            .Setup(
                levelConfig.LevelId,
                bgColor,
                sprite,
                levelName,
                size,
                levelData.Stars,
                _gameSceneLoader.LoadLevel
            );
    }
}
