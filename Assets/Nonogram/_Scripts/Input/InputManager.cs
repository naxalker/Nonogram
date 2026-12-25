using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Zenject;

public class InputManager : IInitializable, IDisposable, ITickable
{
    // A touch waits this long for a second finger, so that a pinch does not fill cells.
    private const float TOUCH_DELAY = 0.08f;
    // A finger that has already moved this far (in screen widths) is drawing.
    private const float TOUCH_MOVE_THRESHOLD = 0.03f;
    // How far (in screen widths) two fingers move before it is clear whether they zoom or pan.
    private const float PINCH_THRESHOLD = 0.02f;

    public event Action OnPrimaryContactStarted;
    public event Action OnPrimaryContactPerformed;
    public event Action OnPrimaryContactCanceled;

    public event Action OnSecondaryContactStarted;
    public event Action OnSecondaryContactCanceled;

    public event Action<float> OnZoom;
    public event Action<Vector2> OnPan;
    // Point that stays in place and scale since the last frame.
    public event Action<Vector2, float> OnPinch;

    public Vector2 PointerPosition { get; private set; }
    public bool IsPrimaryContactPressed { get; private set; }
    public bool IsSecondaryContactPressed { get; private set; }
    // Stays true until all fingers are lifted, so the remaining one does not draw.
    public bool IsPinching { get; private set; }

    private PlayerControls _playerControls;
    private bool _isTouchPending;
    private float _touchStartTime;
    private Vector2 _touchStartPosition;
    private PinchMode _pinchMode;
    private Vector2 _pinchStartCenter;
    private float _pinchStartDistance;
    private Vector2 _pinchCenter;
    private float _pinchDistance;

    [Inject] private LevelManager _levelManager;

    public void Initialize()
    {
        _playerControls = new PlayerControls();

        _playerControls.Gameplay.Enable();

        _playerControls.Gameplay.PrimaryContact.started += PrimaryContactStartedHandler;
        _playerControls.Gameplay.PrimaryContact.performed += ctx => OnPrimaryContactPerformed?.Invoke();
        _playerControls.Gameplay.PrimaryContact.canceled += PrimaryContactCanceledHandler;

        _playerControls.Gameplay.SecondaryContact.started += ctx => { IsSecondaryContactPressed = true; OnSecondaryContactStarted?.Invoke(); };
        _playerControls.Gameplay.SecondaryContact.canceled += ctx => { IsSecondaryContactPressed = false; OnSecondaryContactCanceled?.Invoke(); };

        _playerControls.Gameplay.PointerPosition.performed += ctx => PointerPosition = ctx.ReadValue<Vector2>();
        _playerControls.Gameplay.PointerPosition.canceled += ctx => PointerPosition = ctx.ReadValue<Vector2>();

        _playerControls.Camera.Enable();

        _playerControls.Camera.Zoom.performed += MouseZoomHandler;
        _playerControls.Camera.Pan.performed += MousePanHandler;

        _levelManager.OnGameOver += GameOverHandler;
        _levelManager.OnGamePaused += GamePausedHandler;
        _levelManager.OnGameUnpaused += GameUnpausedHandler;
    }

    public void Dispose()
    {
        _playerControls.Gameplay.Disable();
        _playerControls.Camera.Disable();

        _levelManager.OnGameOver -= GameOverHandler;
        _levelManager.OnGamePaused -= GamePausedHandler;
        _levelManager.OnGameUnpaused -= GameUnpausedHandler;
    }

    public void Tick()
    {
        if (Touchscreen.current == null) return;

        TouchControl first = null;
        TouchControl second = null;

        foreach (TouchControl touch in Touchscreen.current.touches)
        {
            if (!touch.press.isPressed) continue;

            if (first == null)
            {
                first = touch;
            }
            else
            {
                second = touch;
                break;
            }
        }

        if (first == null)
            IsPinching = false;

        if (second != null)
        {
            ProcessPinch(first, second);
            return;
        }

        _pinchMode = PinchMode.None;

        if (_isTouchPending)
        {
            float distance = Vector2.Distance(PointerPosition, _touchStartPosition);

            if (Time.unscaledTime - _touchStartTime >= TOUCH_DELAY || distance >= TOUCH_MOVE_THRESHOLD * Screen.width)
                StartPendingTouch();
        }
    }

    private void ProcessPinch(TouchControl first, TouchControl second)
    {
        _isTouchPending = false;

        if (IsPrimaryContactPressed)
            CancelPrimaryContact();

        Vector2 firstPosition = first.position.ReadValue();
        Vector2 secondPosition = second.position.ReadValue();
        Vector2 center = (firstPosition + secondPosition) / 2f;
        float distance = Vector2.Distance(firstPosition, secondPosition);

        IsPinching = true;

        if (_pinchMode == PinchMode.None)
        {
            _pinchMode = PinchMode.Undecided;
            _pinchStartCenter = center;
            _pinchStartDistance = distance;
        }
        else if (_pinchMode == PinchMode.Undecided)
        {
            float threshold = PINCH_THRESHOLD * Screen.width;

            if (Mathf.Abs(distance - _pinchStartDistance) >= threshold)
                _pinchMode = PinchMode.Zoom;
            else if (Vector2.Distance(center, _pinchStartCenter) >= threshold)
                _pinchMode = PinchMode.Pan;
        }
        else if (_playerControls.Camera.enabled)
        {
            if (_pinchMode == PinchMode.Pan)
                OnPan?.Invoke(center - _pinchCenter);
            else if (distance > 0f && _pinchDistance > 0f)
                OnPinch?.Invoke(_pinchStartCenter, distance / _pinchDistance);
        }

        _pinchCenter = center;
        _pinchDistance = distance;
    }

    private void PrimaryContactStartedHandler(InputAction.CallbackContext context)
    {
        if (context.control.device is not Touchscreen touchscreen)
        {
            StartPrimaryContact();
            return;
        }

        if (IsPinching) return;

        _isTouchPending = true;
        _touchStartTime = Time.unscaledTime;
        _touchStartPosition = touchscreen.primaryTouch.startPosition.ReadValue();
    }

    private void PrimaryContactCanceledHandler(InputAction.CallbackContext context)
    {
        // A quick tap ends before the delay does.
        if (_isTouchPending)
            StartPendingTouch();

        if (IsPrimaryContactPressed)
            CancelPrimaryContact();
    }

    // The first cell is the one the finger has landed on.
    private void StartPendingTouch()
    {
        _isTouchPending = false;

        Vector2 position = PointerPosition;
        PointerPosition = _touchStartPosition;
        StartPrimaryContact();
        PointerPosition = position;
    }

    private void StartPrimaryContact()
    {
        IsPrimaryContactPressed = true;
        OnPrimaryContactStarted?.Invoke();
    }

    private void CancelPrimaryContact()
    {
        IsPrimaryContactPressed = false;
        OnPrimaryContactCanceled?.Invoke();
    }

    private void MouseZoomHandler(InputAction.CallbackContext context)
    {
        float delta = Mathf.Sign(context.ReadValue<float>());
        OnZoom?.Invoke(delta);
    }

    private void MousePanHandler(InputAction.CallbackContext context)
    {
        Vector2 panDelta = context.ReadValue<Vector2>();
        OnPan?.Invoke(panDelta);
    }

    private void GameOverHandler(bool isVictory)
    {
        _isTouchPending = false;
        _playerControls.Gameplay.Disable();
        _playerControls.Camera.Disable();
    }

    private void GameUnpausedHandler()
    {
        _playerControls.Gameplay.Enable();
        _playerControls.Camera.Enable();
    }

    private void GamePausedHandler()
    {
        _isTouchPending = false;
        _playerControls.Gameplay.Disable();
        _playerControls.Camera.Disable();
    }
}
