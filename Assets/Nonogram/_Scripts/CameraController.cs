using UnityEngine;
using Zenject;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    private const float MAX_ZOOM = 2.5f;
    // Space for the interface around the board, in canvas units.
    private const float TOP_INSET = 200f;
    private const float BOTTOM_INSET = 310f;
    private const float GAME_OVER_BOTTOM_INSET = 480f;
    // The tutorial bubble is shown between the board and the buttons.
    private const float TUTORIAL_BOTTOM_INSET = 760f;
    private const float SIDE_INSET = 24f;

    [SerializeField] private float _zoomStep = 1.2f;
    [SerializeField] private float _smoothSpeed = 14f;

    [SerializeField] private GridRenderer _gridRenderer;

    private Camera _camera;
    private Bounds? _content;
    private float _bottomInset = BOTTOM_INSET;
    private float _aspect;
    private float _initCamSize;
    private Vector3 _initPosition;
    private float _targetCamSize;
    private Vector3 _targetPosition;

    private InputManager _inputManager;
    private LevelManager _levelManager;

    [Inject]
    private void Construct(InputManager inputManager, LevelManager levelManager)
    {
        _inputManager = inputManager;
        _levelManager = levelManager;
    }

    private void Awake()
    {
        _camera = GetComponent<Camera>();

        _gridRenderer.OnGridRendered += GridRendererdHandler;

        _inputManager.OnZoom += HandleZoom;
        _inputManager.OnPan += HandlePan;
        _inputManager.OnPinch += ZoomAt;

        _levelManager.OnGameOver += GameOverHandler;
        _levelManager.OnGameUnpaused += GameUnpausedHandler;
    }

    private void OnDestroy()
    {
        _gridRenderer.OnGridRendered -= GridRendererdHandler;

        _inputManager.OnZoom -= HandleZoom;
        _inputManager.OnPan -= HandlePan;
        _inputManager.OnPinch -= ZoomAt;

        _levelManager.OnGameOver -= GameOverHandler;
        _levelManager.OnGameUnpaused -= GameUnpausedHandler;
    }

    private void Update()
    {
        if (_content == null) return;

        // The screen can be rotated or resized in the middle of a level.
        if (!Mathf.Approximately(_aspect, _camera.aspect))
            FitToScreen();

        // Size and position move by the same fraction, so the point under the cursor stays in place.
        float t = 1f - Mathf.Exp(-_smoothSpeed * Time.unscaledDeltaTime);
        _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, _targetCamSize, t);
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, _targetPosition, t);
    }

    public void MakeRoomForTutorial()
    {
        _bottomInset = TUTORIAL_BOTTOM_INSET;

        if (_content == null) return;

        ShowWholeContent();
        SnapToTarget();
    }

    private void GridRendererdHandler(Bounds board)
    {
        _content = board;

        ShowWholeContent();
        SnapToTarget();
    }

    private void FitToScreen()
    {
        float zoom = _targetCamSize / _initCamSize;
        UpdateInitView();
        _targetCamSize = _initCamSize * zoom;
        _targetPosition = ClampPosition(_targetPosition);

        SnapToTarget();
    }

    private void ShowWholeContent()
    {
        UpdateInitView();
        _targetCamSize = _initCamSize;
        _targetPosition = _initPosition;
    }

    // The content takes all the space between the top and bottom interface.
    private void UpdateInitView()
    {
        _aspect = _camera.aspect;

        float layoutAspect = PortraitCamera.GetLayoutAspect(_aspect);
        float layoutHeight = PortraitCamera.GetLayoutHeight(_aspect);
        float layoutWidth = layoutHeight * layoutAspect;

        Bounds content = _content.Value;
        float unitsPerCanvasUnit = Mathf.Max(
            content.size.x / (layoutWidth - SIDE_INSET * 2f),
            content.size.y / (layoutHeight - TOP_INSET - _bottomInset));

        _initCamSize = layoutHeight * unitsPerCanvasUnit / 2f;
        _initPosition = new Vector3(
            content.center.x,
            content.center.y + (TOP_INSET - _bottomInset) * unitsPerCanvasUnit / 2f,
            _camera.transform.position.z);
    }

    private void HandleZoom(float delta)
    {
        ZoomAt(_inputManager.PointerPosition, Mathf.Pow(_zoomStep, delta));
    }

    private void HandlePan(Vector2 panDelta)
    {
        _targetPosition = ClampPosition(_camera.transform.position - ScreenToWorldDelta(panDelta));
        SnapToTarget();
    }

    // Keeps the board under the given screen point in place.
    private void ZoomAt(Vector2 screenPoint, float scale)
    {
        _targetCamSize = Mathf.Clamp(_targetCamSize / scale, _initCamSize / MAX_ZOOM, _initCamSize);

        Vector3 fromCenter = ScreenToWorldDelta(screenPoint - _camera.pixelRect.center);
        Vector3 position = _camera.transform.position
            + fromCenter * (1f - _targetCamSize / _camera.orthographicSize);

        _targetPosition = ClampPosition(position);
    }

    private Vector3 ScreenToWorldDelta(Vector2 screenDelta)
        => screenDelta * (2f * _camera.orthographicSize / _camera.pixelHeight);

    private void SnapToTarget()
    {
        _camera.orthographicSize = _targetCamSize;
        _camera.transform.position = _targetPosition;
    }

    // The view does not leave the vertical area the level is laid out in.
    private Vector3 ClampPosition(Vector3 position)
    {
        float areaHalfWidth = _initCamSize * PortraitCamera.GetLayoutAspect(_aspect);

        float clampX = Mathf.Max(0f, areaHalfWidth - _targetCamSize * _aspect);
        float clampY = Mathf.Max(0f, _initCamSize - _targetCamSize);

        position.x = Mathf.Clamp(position.x, _initPosition.x - clampX, _initPosition.x + clampX);
        position.y = Mathf.Clamp(position.y, _initPosition.y - clampY, _initPosition.y + clampY);

        return position;
    }

    private void GameOverHandler(bool isVictory)
    {
        // On victory the clues fade out, so the picture itself takes the screen.
        if (isVictory)
            _content = _gridRenderer.VictoryBounds;

        _bottomInset = GAME_OVER_BOTTOM_INSET;
        ShowWholeContent();
    }

    // The level goes on after an extra life.
    private void GameUnpausedHandler()
    {
        if (_bottomInset != GAME_OVER_BOTTOM_INSET) return;

        _bottomInset = BOTTOM_INSET;
        ShowWholeContent();
    }
}
