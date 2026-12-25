using System;
using UnityEngine;
using Zenject;

public enum InteractionType
{
    Fill,
    Mark
}

public class InteractionHandler : IInitializable, IDisposable, ITickable
{
    public event Action<Cell, InteractionType> OnCellInteracted;
    public event Action<InteractionType> OnInteractionTypeChanged;
    public event Action<Cell> OnCellHovered;

    private bool _isDraggingPrimary = false;
    private bool _isDraggingSecondary = false;
    private LayerMask _cellLayerMask = LayerMask.GetMask("Cell");
    private InteractionType _interactionType = InteractionType.Fill;

    [Inject] private readonly InputManager _inputManager;
    private readonly InteractionTypeButton _interactionTypeButton;

    public InteractionHandler(InteractionTypeButton interactionTypeButton)
    {
        _interactionTypeButton = interactionTypeButton;
    }

    public InteractionType InteractionType => _interactionType;

    // When set, only interactions it approves reach the grid (used by the tutorial).
    public Func<Cell, InteractionType, bool> InteractionFilter { get; set; }

    public void Initialize()
    {
        _inputManager.OnPrimaryContactStarted += PrimaryContactStartedHandler;
        _inputManager.OnPrimaryContactCanceled += PrimaryContactCanceledHandler;

        _inputManager.OnSecondaryContactStarted += SecondaryContactStartedHandler;
        _inputManager.OnSecondaryContactCanceled += SecondaryContactCanceledHandler;

        _interactionTypeButton.Setup(() => ToggleInteractionType());
    }

    public void Dispose()
    {
        _inputManager.OnPrimaryContactStarted -= PrimaryContactStartedHandler;
        _inputManager.OnPrimaryContactCanceled -= PrimaryContactCanceledHandler;

        _inputManager.OnSecondaryContactStarted -= SecondaryContactStartedHandler;
        _inputManager.OnSecondaryContactCanceled -= SecondaryContactCanceledHandler;
    }

    public void Tick()
    {
        if (_isDraggingPrimary)
        {
            ProcessInteraction(_inputManager.PointerPosition, _interactionType);
        }
        else if (_isDraggingSecondary)
        {
            ProcessInteraction(_inputManager.PointerPosition, InteractionType.Mark);
        }

        if (!_inputManager.IsPinching)
            ProcessHover(_inputManager.PointerPosition);
    }

    public void ResetInteraction()
    {
        _isDraggingPrimary = false;
        _isDraggingSecondary = false;
    }

    private void PrimaryContactStartedHandler()
    {
        _isDraggingPrimary = true;
        ProcessInteraction(_inputManager.PointerPosition, _interactionType);
    }

    private void PrimaryContactCanceledHandler()
    {
        _isDraggingPrimary = false;
    }

    private void SecondaryContactStartedHandler()
    {
        _isDraggingSecondary = true;
        ProcessInteraction(_inputManager.PointerPosition, InteractionType.Mark);
    }

    private void SecondaryContactCanceledHandler()
    {
        _isDraggingSecondary = false;
    }

    private void ProcessInteraction(Vector2 pointerPosition, InteractionType interactionType)
    {
        if (PointerOverUILayerObject.IsPointerOverUI(pointerPosition)) { return; }

        Ray ray = Camera.main.ScreenPointToRay(pointerPosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 10f, _cellLayerMask);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out Cell cell))
            {
                if (cell.IsInteractable && (InteractionFilter == null || InteractionFilter(cell, interactionType)))
                {
#if UNITY_EDITOR
                    Debug.Log($"Interacted with cell ({cell.name}) with type: {interactionType}");
#endif
                    OnCellInteracted?.Invoke(cell, interactionType);
                }
            }
        }
    }

    private void ProcessHover(Vector2 pointerPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(pointerPosition);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, 10f, _cellLayerMask);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out Cell cell))
            {
                OnCellHovered?.Invoke(cell);
            }
        }
    }

    private void ToggleInteractionType()
    {
        _interactionType = _interactionType == InteractionType.Fill ? InteractionType.Mark : InteractionType.Fill;
        OnInteractionTypeChanged?.Invoke(_interactionType);
    }
}
