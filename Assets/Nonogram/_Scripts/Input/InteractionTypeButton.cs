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
    [SerializeField] private Color _fillColor;

    private Button _button;
    private Image _image;

    private InteractionHandler _interactionHandler;

    [Inject]
    private void Construct(InteractionHandler interactionHandler)
    {
        _interactionHandler = interactionHandler;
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

            _image.DOColor(_fillColor, ANIMATION_DURATION)
                .From(Color.white)
                .SetEase(Ease.OutSine);
        }
        else
        {
            _markImage.gameObject.SetActive(true);
            _markImage.DOFade(1f, ANIMATION_DURATION)
                .From(0f)
                .SetEase(Ease.OutSine);

            _image.DOColor(Color.white, ANIMATION_DURATION)
               .From(_fillColor)
               .SetEase(Ease.OutSine);
        }
    }
}
