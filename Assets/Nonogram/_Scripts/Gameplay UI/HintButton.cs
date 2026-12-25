using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Spends hints from the balance. When it is empty, one hint per level is available for an ad.
[RequireComponent(typeof(Button))]
[RequireComponent(typeof(CanvasGroup))]
public class HintButton : MonoBehaviour
{
    [SerializeField] private GameObject _countBadge;
    [SerializeField] private TextMeshProUGUI _hintCountText;
    [SerializeField] private GameObject _videoBadge;

    private Button _button;
    private CanvasGroup _canvasGroup;
    private bool _isAdHintUsed;

    private GridManager _gridManager;
    private LevelManager _levelManager;
    private HintsManager _hintsManager;

    [Inject]
    private void Construct(
        GridManager gridManager,
        LevelManager levelManager,
        HintsManager hintsManager)
    {
        _gridManager = gridManager;
        _levelManager = levelManager;
        _hintsManager = hintsManager;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(HintButtonClickedHandler);

        _canvasGroup = GetComponent<CanvasGroup>();

        UpdateView();
    }

    private void HintButtonClickedHandler()
    {
        if (_hintsManager.FreeHints > 0)
        {
            _hintsManager.SpendFreeHint();
            UseHint();
            return;
        }

        PlatformBridge.Service.ShowRewarded("hint", () =>
        {
            _isAdHintUsed = true;
            UseHint();
        });
    }

    private void UseHint()
    {
        _gridManager.RevealRandomCells(GetHintValue());
        UpdateView();
    }

    private void UpdateView()
    {
        bool hasFreeHints = _hintsManager.FreeHints > 0;
        bool hasAdHint = !hasFreeHints && !_isAdHintUsed && PlatformBridge.Service.IsRewardedSupported;
        bool isAvailable = hasFreeHints || hasAdHint;

        _countBadge.SetActive(hasFreeHints);
        _hintCountText.text = _hintsManager.FreeHints.ToString();
        _videoBadge.SetActive(hasAdHint);

        _canvasGroup.interactable = isAvailable;
        _canvasGroup.alpha = isAvailable ? 1f : 0.5f;
    }

    private int GetHintValue()
    {
        switch (_levelManager.Difficulty)
        {
            case LevelDifficulty.Easy:
                return 3;
            case LevelDifficulty.Medium:
                return 4;
            case LevelDifficulty.Hard:
                return 5;
            default:
                return 0;
        }
    }
}
