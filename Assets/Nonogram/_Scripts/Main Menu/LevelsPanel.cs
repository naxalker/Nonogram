using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;
using Zenject;

public class LevelsPanel : MonoBehaviour
{
    // For light cards, which do not depend on the theme.
    private static readonly Color DARK_TEXT_COLOR = new Color32(0x12, 0x39, 0x4F, 0xFF);

    [Header("Tabs, in the order of LevelDifficulty")]
    [SerializeField] private DifficultyTab[] _tabs;
    [SerializeField] private ScrollRect _scrollRect;

    [Header("Buttons Settings")]
    [SerializeField] private LevelButton _levelButtonPrefab;
    [SerializeField] private Transform _buttonsContainer;
    [SerializeField] private Sprite _notCompletedSprite;

    [Space]

    [SerializeField] private LocalizedString _progressString;

    private LevelConfig[] _levelConfigs;
    private GameSceneLoader _gameSceneLoader;
    private SavesManager _savesManager;
    private ThemeManager _themeManager;
    private LevelDifficulty _difficulty = LevelDifficulty.Easy;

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
        for (int i = 0; i < _tabs.Length; i++)
        {
            var difficulty = (LevelDifficulty)i;
            _tabs[i].Setup(() => SelectDifficulty(difficulty));
        }
    }

    private void OnEnable()
    {
        SelectDifficulty(_difficulty);
    }

    private void SelectDifficulty(LevelDifficulty difficulty)
    {
        _difficulty = difficulty;

        for (int i = 0; i < _tabs.Length; i++)
        {
            _tabs[i].SetSelected(i == (int)difficulty, _themeManager.Theme);
        }

        CreateSortedLevelButtons(difficulty);
        _scrollRect.verticalNormalizedPosition = 1f;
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

        ColorTheme theme = _themeManager.Theme;
        // The pictures are drawn for a white background, so solved levels keep it in every theme.
        Color bgColor = isCompleted ? Color.white : progress > 0 ? theme.Accent : theme.Surface;
        Color imageColor = isCompleted ? Color.white : progress > 0 ? DARK_TEXT_COLOR : theme.Primary;
        Color textColor = isCompleted || progress > 0 ? DARK_TEXT_COLOR : theme.TextSecondary;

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
                imageColor,
                textColor,
                sprite,
                levelName,
                size,
                levelData.Stars,
                _gameSceneLoader.LoadLevel
            );
    }
}
