using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class DailyPuzzleButton : MonoBehaviour
{
    private const float PULSE_SCALE = 1.08f;
    private const float PULSE_DURATION = 0.6f;

    [SerializeField] private GameObject _streakBadge;
    [SerializeField] private TextMeshProUGUI _streakText;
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
    }

    private void Start()
    {
        bool isCompleted = _dailyPuzzleManager.IsCompletedToday;
        int streak = _dailyPuzzleManager.Streak;

        // Refreshes the puzzle of the day, so yesterday's one no longer counts as daily.
        _dailyPuzzleManager.GetTodayLevelId();

        _button.interactable = !isCompleted;
        _completedMark.SetActive(isCompleted);
        _streakBadge.SetActive(streak > 0);
        _streakText.text = streak.ToString();

        if (!isCompleted)
        {
            transform.DOScale(PULSE_SCALE, PULSE_DURATION)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }
    }
}
