using UnityEngine;
using Zenject;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    private const float TARGET_ASPECT_RATIO = 1080f / 1920f;
    private const float MAX_ZOOM = 2.5f;

    [SerializeField] private float _zoomStep = 1.2f;
    [SerializeField] private float _smoothSpeed = 14f;

    [SerializeField] private GridRenderer _gridRenderer;

    private Camera _camera;
    private float _portraitCamSize;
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
        _inputManager.OnPinch += HandlePinch;

        _levelManager.OnGameOver += GameOverHandler;
    }

    private void OnDestroy()
    {
        _gridRenderer.OnGridRendered -= GridRendererdHandler;

        _inputManager.OnZoom -= HandleZoom;
        _inputManager.OnPan -= HandlePan;
        _inputManager.OnPinch -= HandlePinch;

        _levelManager.OnGameOver -= GameOverHandler;
    }

    private void Update()
    {
        if (_portraitCamSize <= 0f) return;

        // The screen can be rotated or resized in the middle of a level.
        if (!Mathf.Approximately(_aspect, _camera.aspect))
            FitToScreen();

        // Size and position move by the same fraction, so the point under the cursor stays in place.
        float t = 1f - Mathf.Exp(-_smoothSpeed * Time.unscaledDeltaTime);
        _camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, _targetCamSize, t);
        _camera.transform.position = Vector3.Lerp(_camera.transform.position, _targetPosition, t);
    }

    private void GridRendererdHandler(int rows, int cols)
    {
        _portraitCamSize = _camera.orthographicSize * Mathf.Max(rows, cols) / 5f;
        _initCamSize = _camera.orthographicSize;
        _initPosition = _camera.transform.position;
        _targetCamSize = _initCamSize;
        _targetPosition = _initPosition;

        FitToScreen();
    }

    private void FitToScreen()
    {
        _aspect = _camera.aspect;

        float zoom = _targetCamSize / _initCamSize;
        _initCamSize = _portraitCamSize * Mathf.Max(1f, TARGET_ASPECT_RATIO / _aspect);
        _targetCamSize = _initCamSize * zoom;
        _targetPosition = ClampPosition(_targetPosition);

        SnapToTarget();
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

    private void HandlePinch(Vector2 center, Vector2 centerDelta, float scale)
    {
        HandlePan(centerDelta);
        ZoomAt(center, scale);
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
        float areaHalfWidth = _initCamSize * Mathf.Min(_aspect, TARGET_ASPECT_RATIO);

        float clampX = Mathf.Max(0f, areaHalfWidth - _targetCamSize * _aspect);
        float clampY = Mathf.Max(0f, _initCamSize - _targetCamSize);

        position.x = Mathf.Clamp(position.x, _initPosition.x - clampX, _initPosition.x + clampX);
        position.y = Mathf.Clamp(position.y, _initPosition.y - clampY, _initPosition.y + clampY);

        return position;
    }

    private void GameOverHandler(bool isVictory)
    {
        // On victory the clues fade out, so the picture itself is centered.
        if (isVictory)
            _initPosition = new Vector3(_gridRenderer.CellsCenter.x, _gridRenderer.CellsCenter.y, _initPosition.z);

        _targetCamSize = _initCamSize;
        _targetPosition = _initPosition;
    }
}
