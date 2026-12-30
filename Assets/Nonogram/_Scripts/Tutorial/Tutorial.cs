using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using Zenject;

// Guides a new player through the first level: shows hints, points at cells and lets only the expected moves through.
[RequireComponent(typeof(RectTransform))]
public class Tutorial : MonoBehaviour
{
    private const float BUBBLE_MARGIN = 30f;
    private const float BUBBLE_WIDTH = 920f;
    private const float BUBBLE_APPEAR_DURATION = 0.25f;
    private const float TAP_SCALE = 0.85f;
    private const float TAP_DURATION = 0.45f;

    [SerializeField] private TutorialStep[] _steps;
    [SerializeField] private LocalizedString _tapToContinueString;

    [Header("References")]
    [SerializeField] private RectTransform _bubble;
    [SerializeField] private TextMeshProUGUI _bubbleText;
    [SerializeField] private TextMeshProUGUI _tapToContinueText;
    [SerializeField] private RectTransform _pointer;
    [SerializeField] private RectTransform _pointerImage;
    [SerializeField] private Button _continueButton;
    [SerializeField] private RectTransform _interactionTypeButton;
    [SerializeField] private GameObject _hintButton;
    [SerializeField] private GridRenderer _gridRenderer;
    [SerializeField] private CameraController _cameraController;

    private RectTransform _rectTransform;
    private Camera _canvasCamera;
    private bool _isActive;
    private int _stepIndex = -1;

    private GridManager _gridManager;
    private InteractionHandler _interactionHandler;
    private LevelManager _levelManager;
    private SavesManager _savesManager;
    private GameSceneLoader _gameSceneLoader;
    private LevelConfig[] _levelConfigs;

    [Inject]
    private void Construct(
        GridManager gridManager,
        InteractionHandler interactionHandler,
        LevelManager levelManager,
        SavesManager savesManager,
        GameSceneLoader gameSceneLoader,
        LevelConfig[] levelConfigs)
    {
        _gridManager = gridManager;
        _interactionHandler = interactionHandler;
        _levelManager = levelManager;
        _savesManager = savesManager;
        _gameSceneLoader = gameSceneLoader;
        _levelConfigs = levelConfigs;
    }

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();

        Canvas canvas = GetComponentInParent<Canvas>().rootCanvas;
        _canvasCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;

        _continueButton.onClick.AddListener(ContinueClickedHandler);
        _levelManager.OnGameOver += GameOverHandler;
        LocalizationSettings.SelectedLocaleChanged += LocaleChangedHandler;

        SetVisible(false);
    }

    private void OnDestroy()
    {
        _levelManager.OnGameOver -= GameOverHandler;
        LocalizationSettings.SelectedLocaleChanged -= LocaleChangedHandler;
        _pointerImage.DOKill();
        _bubble.DOKill();
    }

    private void Start()
    {
        int firstLevelId = _levelConfigs[0].LevelId;

        if (_levelManager.LevelId != firstLevelId || _savesManager.LevelsData[firstLevelId].IsCompleted)
        {
            gameObject.SetActive(false);
            return;
        }

        _isActive = true;
        _hintButton.SetActive(false);
        _interactionHandler.InteractionFilter = IsInteractionAllowed;
        _cameraController.MakeRoomForTutorial();

        _pointerImage.DOScale(TAP_SCALE, TAP_DURATION)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);

        ShowTapToContinueText();
    }

    private void Update()
    {
        if (!_isActive) return;

        if (_stepIndex < 0)
        {
            if (_gridManager.IsSolutionPatternCreated)
                GoToStep(0);

            return;
        }

        TutorialStep step = _steps[_stepIndex];

        if (step.Action != TutorialAction.Tap && IsStepDone(step))
            GoToStep(_stepIndex + 1);
    }

    private void LateUpdate()
    {
        if (!_isActive || _stepIndex < 0) return;

        UpdateBubblePosition();
        UpdatePointerPosition();
    }

    private void GoToStep(int index)
    {
        if (index >= _steps.Length)
        {
            Finish();
            return;
        }

        _stepIndex = index;
        TutorialStep step = _steps[index];

        SetVisible(true);

        bool isTap = step.Action == TutorialAction.Tap;
        _continueButton.gameObject.SetActive(isTap);
        _tapToContinueText.gameObject.SetActive(isTap);

        ShowStepText(step, index);
        PlatformBridge.Service.TutorialStepStarted(index + 1);

        _bubble.DOKill();
        _bubble.localScale = Vector3.one * 0.9f;
        _bubble.DOScale(1f, BUBBLE_APPEAR_DURATION).SetEase(Ease.OutBack);
    }

    private async void ShowStepText(TutorialStep step, int index)
    {
        _bubbleText.text = string.Empty;

        string text = await step.Text.GetLocalizedStringAsync();

        if (this != null && index == _stepIndex)
            _bubbleText.text = text;
    }

    private async void ShowTapToContinueText()
    {
        string text = await _tapToContinueString.GetLocalizedStringAsync();

        if (this != null)
            _tapToContinueText.text = text;
    }

    private void Finish()
    {
        _isActive = false;
        _interactionHandler.InteractionFilter = null;
        _hintButton.SetActive(true);
        _gameSceneLoader.SkipNextInterstitial();
        gameObject.SetActive(false);
    }

    private bool IsStepDone(TutorialStep step)
    {
        foreach (Vector2Int cell in step.Cells)
        {
            if (!IsCellDone(step, cell))
                return false;
        }

        return true;
    }

    private bool IsCellDone(TutorialStep step, Vector2Int cell)
    {
        CellType cellType = _gridManager.PlayerPattern[cell.y, cell.x];

        return step.Action == TutorialAction.Fill
            ? cellType == CellType.Filled
            : cellType != CellType.Empty;
    }

    private bool IsInteractionAllowed(Cell cell, InteractionType interactionType)
    {
        if (_stepIndex < 0 || _stepIndex >= _steps.Length) return false;

        TutorialStep step = _steps[_stepIndex];

        if (step.Action == TutorialAction.Tap || interactionType != GetRequiredInteraction(step)) return false;

        return Array.Exists(step.Cells, c => c.x == cell.X && c.y == cell.Y);
    }

    private static InteractionType GetRequiredInteraction(TutorialStep step)
        => step.Action == TutorialAction.Mark ? InteractionType.Mark : InteractionType.Fill;

    // Under the grid.
    private void UpdateBubblePosition()
    {
        int lastRow = _gridManager.SolutionPattern.GetLength(0) - 1;
        Vector2 gridBottomLeft = ToLocalPoint(Camera.main.WorldToScreenPoint(GetCellBounds(lastRow, 0).min));

        _bubble.pivot = new Vector2(0.5f, 1f);
        _bubble.sizeDelta = new Vector2(BUBBLE_WIDTH, _bubble.sizeDelta.y);
        _bubble.localPosition = new Vector2(0f, gridBottomLeft.y - BUBBLE_MARGIN);
    }

    private Bounds GetCellBounds(int y, int x) => _gridRenderer.GetCell(y, x).GetComponent<Renderer>().bounds;

    private void UpdatePointerPosition()
    {
        Vector2? screenPoint = GetPointerScreenPoint(_steps[_stepIndex]);

        _pointer.gameObject.SetActive(screenPoint.HasValue);

        if (screenPoint.HasValue)
            _pointer.localPosition = ToLocalPoint(screenPoint.Value);
    }

    private Vector2? GetPointerScreenPoint(TutorialStep step)
    {
        if (step.Action == TutorialAction.Tap)
        {
            if (step.Cells.Length > 0)
                return GetCellScreenPoint(step.Cells[0]);

            if (step.PointerTarget != null)
                return RectTransformUtility.WorldToScreenPoint(_canvasCamera, step.PointerTarget.position);

            return null;
        }

        if (_interactionHandler.InteractionType != GetRequiredInteraction(step))
            return RectTransformUtility.WorldToScreenPoint(_canvasCamera, _interactionTypeButton.position);

        foreach (Vector2Int cell in step.Cells)
        {
            if (!IsCellDone(step, cell))
                return GetCellScreenPoint(cell);
        }

        return null;
    }

    private Vector2 GetCellScreenPoint(Vector2Int cell)
        => Camera.main.WorldToScreenPoint(_gridRenderer.GetCell(cell.y, cell.x).transform.position);

    private Vector2 ToLocalPoint(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_rectTransform, screenPoint, _canvasCamera, out Vector2 localPoint);
        return localPoint;
    }

    private void SetVisible(bool isVisible)
    {
        _bubble.gameObject.SetActive(isVisible);
        _pointer.gameObject.SetActive(isVisible);

        if (!isVisible)
            _continueButton.gameObject.SetActive(false);
    }

    private void ContinueClickedHandler()
    {
        if (_stepIndex >= 0 && _steps[_stepIndex].Action == TutorialAction.Tap)
            GoToStep(_stepIndex + 1);
    }

    // The language is applied asynchronously at startup, possibly after the first step is shown.
    private void LocaleChangedHandler(Locale locale)
    {
        if (!_isActive) return;

        ShowTapToContinueText();

        if (_stepIndex >= 0)
            ShowStepText(_steps[_stepIndex], _stepIndex);
    }

    private void GameOverHandler(bool isVictory)
    {
        if (_isActive)
            Finish();
    }
}
