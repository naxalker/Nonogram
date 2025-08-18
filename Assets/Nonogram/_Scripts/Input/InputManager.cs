using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class InputManager : IInitializable, IDisposable
{
    public event Action OnPrimaryContactStarted;
    public event Action OnPrimaryContactPerformed;
    public event Action OnPrimaryContactCanceled;

    public event Action OnSecondaryContactStarted;
    public event Action OnSecondaryContactCanceled;

    public event Action<float> OnZoom;
    public event Action<Vector2> OnPan;

    public Vector2 PointerPosition { get; private set; }
    public bool IsPrimaryContactPressed { get; private set; }
    public bool IsSecondaryContactPressed { get; private set; }

    private PlayerControls _playerControls;

    [Inject] private LevelManager _levelManager;

    public void Initialize()
    {
        _playerControls = new PlayerControls();

        _playerControls.Gameplay.Enable();

        _playerControls.Gameplay.PrimaryContact.started += ctx => { IsPrimaryContactPressed = true; OnPrimaryContactStarted?.Invoke(); };
        _playerControls.Gameplay.PrimaryContact.performed += ctx => OnPrimaryContactPerformed?.Invoke();
        _playerControls.Gameplay.PrimaryContact.canceled += ctx => { IsPrimaryContactPressed = false; OnPrimaryContactCanceled?.Invoke(); };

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
        _playerControls.Gameplay.Disable();
        _playerControls.Camera.Disable();
    }
}
