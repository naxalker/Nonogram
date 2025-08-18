using UnityEngine;
using DG.Tweening;

public class MenuNavigation : MonoBehaviour
{
    [SerializeField] private Transform[] _panels = new Transform[3];

    private int _currentPanelIndex = 1;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        InitializePanelPositions();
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
        Vector3 targetOffset =
            Vector3.left * _rectTransform.rect.width * (_currentPanelIndex - 1);

        for (int i = 0; i < _panels.Length; i++)
        {
            _panels[i]
                .DOLocalMove(
                    targetOffset +
                    Vector3.right * _rectTransform.rect.width * (i - 1),
                    0.3f
                )
                .SetEase(Ease.OutQuart);
        }
    }
}
