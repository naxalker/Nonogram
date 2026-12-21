using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MenuNavigation : MonoBehaviour
{
    private const float PANEL_DURATION = 0.3f;
    private const float INACTIVE_TAB_ALPHA = 0.4f;

    [SerializeField] private Transform[] _panels = new Transform[3];
    [SerializeField] private Image[] _tabIcons = new Image[3];

    private int _currentPanelIndex = 1;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        InitializePanelPositions();
        UpdateTabs(0f);
    }

    private void InitializePanelPositions()
    {
        for (int i = 0; i < _panels.Length; i++)
        {
            _panels[i].localPosition =
                Vector3.right * _rectTransform.rect.width * (i - 1);
            _panels[i].gameObject.SetActive(true);
        }
    }

    public void NavigateToPanel(int index)
    {
        if (index < 0 ||
            index >= _panels.Length ||
            index == _currentPanelIndex) { return; }

        _currentPanelIndex = index;
        UpdateTabs(PANEL_DURATION);

        Vector3 targetOffset =
            Vector3.left * _rectTransform.rect.width * (_currentPanelIndex - 1);

        for (int i = 0; i < _panels.Length; i++)
        {
            _panels[i]
                .DOLocalMove(
                    targetOffset +
                    Vector3.right * _rectTransform.rect.width * (i - 1),
                    PANEL_DURATION
                )
                .SetEase(Ease.OutQuart);
        }
    }

    private void UpdateTabs(float duration)
    {
        for (int i = 0; i < _tabIcons.Length; i++)
        {
            _tabIcons[i].DOFade(i == _currentPanelIndex ? 1f : INACTIVE_TAB_ALPHA, duration);
        }
    }
}
