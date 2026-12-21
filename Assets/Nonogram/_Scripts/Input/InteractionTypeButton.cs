using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class InteractionTypeButton : MonoBehaviour
{
    public event Action OnClicked;

    private const float ANIMATION_DURATION = 0.1f;

    [SerializeField] private Image _markImage;

    private Button _button;
    private Image _image;

    private InteractionHandler _interactionHandler;
    private ColorTheme _theme;

    [Inject]
    private void Construct(InteractionHandler interactionHandler, ThemeManager themeManager)
    {
        _interactionHandler = interactionHandler;
        _theme = themeManager.Theme;
    }

    private void Awake()
    {
        _button = GetComponent<Button>();
        _image = GetComponent<Image>();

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
        _markImage.DOKill();
        _image.DOKill();

        if (interactionType == InteractionType.Fill)
        {
            _markImage.DOFade(0f, ANIMATION_DURATION)
                .From(1f)
                .SetEase(Ease.OutSine)
                .OnComplete(() =>
                {
                    _markImage.gameObject.SetActive(false);
                });

            _image.DOColor(_theme.CellFilled, ANIMATION_DURATION)
                .From(_theme.CellEmpty)
                .SetEase(Ease.OutSine);
        }
        else
        {
            _markImage.gameObject.SetActive(true);
            _markImage.DOFade(1f, ANIMATION_DURATION)
                .From(0f)
                .SetEase(Ease.OutSine);

            _image.DOColor(_theme.CellEmpty, ANIMATION_DURATION)
               .From(_theme.CellFilled)
               .SetEase(Ease.OutSine);
        }
    }
}
