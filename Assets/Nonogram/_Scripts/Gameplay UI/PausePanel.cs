using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using System;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class PausePanel : MonoBehaviour, IPointerClickHandler
{
    public event Action OnAppeared;
    public event Action OnDisappeared;
    public event Action OnRestartClicked;
    public event Action OnHomeClicked;

    private const float ANIMATION_DURATION = 0.3f;

    [SerializeField] private RectTransform _panelTransform;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _homeButton;

    private CanvasGroup _canvasGroup;

    private void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();

        _resumeButton.onClick.AddListener(Hide);
        _restartButton.onClick.AddListener(() => OnRestartClicked?.Invoke());
        _homeButton.onClick.AddListener(() => OnHomeClicked?.Invoke());

        gameObject.SetActive(false);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject == this.gameObject)
        {
            Hide();
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);

        OnAppeared?.Invoke();

        _canvasGroup.DOFade(1f, ANIMATION_DURATION)
                    .From(0f)
                    .SetEase(Ease.OutBack);

        _panelTransform.DOScale(Vector3.one, ANIMATION_DURATION)
                    .From(Vector3.zero)
                    .SetEase(Ease.OutBack);
    }

    public void Hide()
    {
        OnDisappeared?.Invoke();

        _canvasGroup.DOFade(0f, ANIMATION_DURATION).SetEase(Ease.InBack);
        _panelTransform.DOScale(Vector3.zero, ANIMATION_DURATION).SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}
