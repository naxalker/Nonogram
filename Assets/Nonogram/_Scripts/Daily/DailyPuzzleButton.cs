using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using Zenject;

// Main menu card: how many days in a row the daily puzzle was solved and what today's one gives.
[RequireComponent(typeof(Button))]
public class DailyPuzzleButton : MonoBehaviour
{
    private const float PULSE_SCALE = 1.12f;
    private const float PULSE_DURATION = 0.6f;

    [SerializeField] private TextMeshProUGUI _infoText;
    [SerializeField] private LocalizedString _startString;
    [SerializeField] private LocalizedString _streakString;
    [SerializeField] private LocalizedString _completedString;

    [Space]

    [SerializeField] private Transform _icon;
    [SerializeField] private GameObject _reward;
    [SerializeField] private TextMeshProUGUI _rewardText;
    [SerializeField] private GameObject _completedMark;

    private Button _button;

    private DailyPuzzleManager _dailyPuzzleManager;
    private GameSceneLoader _gameSceneLoader;

    [Inject]
    private void Construct(DailyPuzzleManager dailyPuzzleManager, GameSceneLoader gameSceneLoader)
    {
        _dailyPuzzleManager = dailyPuzzleManager;
        _gameSceneLoader = gameSceneLoader;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(() => _gameSceneLoader.LoadLevel(_dailyPuzzleManager.GetTodayLevelId()));

        LocalizationSettings.SelectedLocaleChanged += LocaleChangedHandler;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= LocaleChangedHandler;
    }

    private void Start()
    {
        bool isCompleted = _dailyPuzzleManager.IsCompletedToday;

        // Refreshes the puzzle of the day, so yesterday's one no longer counts as daily.
        _dailyPuzzleManager.GetTodayLevelId();

        _button.interactable = !isCompleted;
        _completedMark.SetActive(isCompleted);
        _reward.SetActive(!isCompleted);
        _rewardText.text = $"+{_dailyPuzzleManager.NextReward}";

        UpdateInfoText();

        if (!isCompleted)
        {
            _icon.DOScale(PULSE_SCALE, PULSE_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }
    }

    private void LocaleChangedHandler(Locale locale)
    {
        UpdateInfoText();
    }

    private async void UpdateInfoText()
    {
        int streak = _dailyPuzzleManager.Streak;

        LocalizedString infoString = _dailyPuzzleManager.IsCompletedToday
            ? _completedString
            : streak > 0 ? _streakString : _startString;
        infoString.Arguments = new object[] { streak };

        string info = await infoString.GetLocalizedStringAsync();

        if (this != null)
            _infoText.text = info;
    }
}
