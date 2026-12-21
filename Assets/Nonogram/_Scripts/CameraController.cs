using DG.Tweening;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    private const float TARGET_ASPECT_RATIO = 1080f / 1920f;

    [SerializeField] private float _zoomSpeed = 1f;
    [SerializeField] private float _panSpeed = 1f;

    [SerializeField] private GridRenderer _gridRenderer;

    private Camera _camera;
    private float _initCamSize;
    private Vector3 _initPosition;
    private float _maxX, _maxY;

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

        _levelManager.OnGameOver += GameOverHandler;
    }

    private void OnDestroy()
    {
        _gridRenderer.OnGridRendered -= GridRendererdHandler;

        _inputManager.OnZoom -= HandleZoom;
        _inputManager.OnPan -= HandlePan;

        _levelManager.OnGameOver -= GameOverHandler;
    }

    private void GridRendererdHandler(int rows, int cols)
    {
        int maxDimension = Mathf.Max(rows, cols);
        float aspectMultiplier = TARGET_ASPECT_RATIO / _camera.aspect;

        _camera.orthographicSize *=
            (float)maxDimension / 5 * Mathf.Max(1f, aspectMultiplier);

        _initCamSize = _camera.orthographicSize;
        _initPosition = _camera.transform.position;

        float halfWidth = _initCamSize * _camera.aspect;
        _maxX = halfWidth;
        _maxY = _initCamSize;
    }

    private void HandleZoom(float delta)
    {
        _camera.orthographicSize -= delta * _zoomSpeed;
        _camera.orthographicSize =
            Mathf.Clamp(_camera.orthographicSize, _initCamSize * .5f, _initCamSize);

        if (delta < 0)
        {
            _camera.transform.position = Vector3.Lerp(
                _camera.transform.position,
                _initPosition,
                _camera.orthographicSize / _initCamSize
            );
        }
    }

    private void HandlePan(Vector2 panDelta)
    {
        Vector3 worldDelta = _camera.ScreenToWorldPoint(panDelta) - _camera.ScreenToWorldPoint(Vector2.zero);
        Vector3 newPosition = _camera.transform.position - worldDelta * _panSpeed;

        float currentHalfWidth = _camera.orthographicSize * _camera.aspect;
        float currentHalfHeight = _camera.orthographicSize;

        float clampX = Mathf.Max(0, _maxX - currentHalfWidth);
        float clampY = Mathf.Max(0, _maxY - currentHalfHeight);

        newPosition.x =
            Mathf.Clamp(newPosition.x, _initPosition.x - clampX, _initPosition.x + clampX);
        newPosition.y =
            Mathf.Clamp(newPosition.y, _initPosition.y - clampY, _initPosition.y + clampY);

        _camera.transform.position = newPosition;
    }

    private void GameOverHandler(bool isVictory)
    {
        // On victory the clues fade out, so the picture itself is centered.
        Vector3 targetPosition = isVictory
            ? new Vector3(_gridRenderer.CellsCenter.x, _gridRenderer.CellsCenter.y, _initPosition.z)
            : _initPosition;

        _camera.DOOrthoSize(_initCamSize, 0.5f)
            .SetEase(Ease.OutCubic);
        _camera.transform.DOMove(targetPosition, 0.5f)
            .SetEase(Ease.OutCubic);
    }
}
