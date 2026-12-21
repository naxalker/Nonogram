using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(CanvasGroup))]
public class HintButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _hintCountText;
    [SerializeField] private GameObject _videoIcon;

    private Button _button;
    private CanvasGroup _canvasGroup;
    private int _hintCount = 3;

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
            _gridManager.RevealRandomCells(GetHintValue());
            UpdateView();
            return;
        }

        PlatformBridge.Service.ShowRewarded("hint", () =>
        {
            _gridManager.RevealRandomCells(GetHintValue());

            _hintCount--;
            UpdateView();
        });
    }

    // Free hints are used first, then the ones for ads.
    private void UpdateView()
    {
        bool hasFreeHints = _hintsManager.FreeHints > 0;

        _videoIcon.SetActive(!hasFreeHints);
        _hintCountText.text = (hasFreeHints ? _hintsManager.FreeHints : _hintCount).ToString();

        if (!hasFreeHints && _hintCount <= 0)
        {
            _canvasGroup.interactable = false;
            _canvasGroup.alpha = 0.5f;
        }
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
