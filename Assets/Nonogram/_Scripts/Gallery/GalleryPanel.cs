using System.Linq;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using Zenject;

public class GalleryPanel : MonoBehaviour
{
    [SerializeField] private GalleryItem _itemPrefab;
    [SerializeField] private Transform _itemsContainer;
    [SerializeField] private GalleryViewer _viewer;
    [SerializeField] private GameObject _emptyText;

    [Space]

    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private LocalizedString _countString;

    private LevelConfig[] _levelConfigs;
    private SavesManager _savesManager;
    private ThemeManager _themeManager;

    [Inject]
    private void Construct(LevelConfig[] levelConfigs, SavesManager savesManager, ThemeManager themeManager)
    {
        _levelConfigs = levelConfigs;
        _savesManager = savesManager;
        _themeManager = themeManager;
    }

    private void OnEnable()
    {
        foreach (Transform child in _itemsContainer)
        {
            Destroy(child.gameObject);
        }

        LevelConfig[] solvedConfigs = _levelConfigs
            .Where(config => _savesManager.LevelsData[config.LevelId].IsCompleted)
            .ToArray();

        foreach (LevelConfig config in solvedConfigs)
            CreateItem(config);

        _emptyText.SetActive(solvedConfigs.Length == 0);

        UpdateCountText(solvedConfigs.Length);
    }

    private void OnDisable()
    {
        _viewer.gameObject.SetActive(false);
    }

    private async void CreateItem(LevelConfig config)
    {
        GalleryItem item = Instantiate(_itemPrefab, _itemsContainer);

        int stars = _savesManager.LevelsData[config.LevelId].Stars;

        item.Setup(
            config.ColoredSprite,
            stars,
            _themeManager.Theme.PrimaryDark,
            () => _viewer.Show(config.ColoredSprite, config.Name, stars)
        );

        string pictureName = await config.Name.GetLocalizedStringAsync();

        // The gallery may have been reopened or unloaded while the name was loading.
        if (item != null)
            item.SetName(pictureName);
    }

    private async void UpdateCountText(int solvedCount)
    {
        int stars = _savesManager.LevelsData.Values.Sum(level => level.Stars);

        _countString.Arguments = new object[]
        {
            solvedCount,
            _levelConfigs.Length,
            stars,
            _levelConfigs.Length * AttemptsManager.MAX_ATTEMPTS
        };

        _countText.text = await _countString.GetLocalizedStringAsync();
    }
}
