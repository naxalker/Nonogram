using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(CanvasGroup))]
public class HintButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _hintCountText;

    private Button _button;
    private CanvasGroup _canvasGroup;
    private int _hintCount = 3;

    private GridManager _gridManager;
    private LevelManager _levelManager;

    [Inject]
    private void Construct(
        GridManager gridManager,
        LevelManager levelManager)
    {
        _gridManager = gridManager;
        _levelManager = levelManager;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(HintButtonClickedHandler);

        _canvasGroup = GetComponent<CanvasGroup>();
    }

    private void HintButtonClickedHandler()
    {
        PlatformBridge.Service.ShowRewarded("hint", () =>
        {
            _gridManager.RevealRandomCells(GetHintValue());

            _hintCount--;
            _hintCountText.text = _hintCount.ToString();

            if (_hintCount <= 0)
            {
                _canvasGroup.interactable = false;
                _canvasGroup.alpha = 0.5f;
            }
        });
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
