using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class InteractionTypeButton : MonoBehaviour
{
    public event Action OnClicked;

    private const float ANIMATION_DURATION = 0.15f;

    // Moves under the icon of the current mode.
    [SerializeField] private RectTransform _highlight;
    [SerializeField] private RectTransform _fillIcon;
    [SerializeField] private RectTransform _markIcon;

    private Button _button;

    private InteractionHandler _interactionHandler;

    [Inject]
    private void Construct(InteractionHandler interactionHandler)
    {
        _interactionHandler = interactionHandler;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();

        _interactionHandler.OnInteractionTypeChanged += OnInteractionTypeChanged;
    }

    private void OnDestroy()
    {
        _interactionHandler.OnInteractionTypeChanged -= OnInteractionTypeChanged;
    }

    public void Setup(Action onClick)
    {
        _button.onClick.AddListener(() =>
        {
            onClick?.Invoke();
            OnClicked?.Invoke();
        });
    }

    private void OnInteractionTypeChanged(InteractionType interactionType)
    {
        ToggleButton(interactionType);
    }

    private void ToggleButton(InteractionType interactionType)
    {
        RectTransform icon = interactionType == InteractionType.Fill ? _fillIcon : _markIcon;

        _highlight.DOKill();
        _highlight.DOAnchorPos(icon.anchoredPosition, ANIMATION_DURATION).SetEase(Ease.OutSine);
    }
}
