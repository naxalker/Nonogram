using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(Image))]
public class FadeImage : MonoBehaviour
{
    private const float FADE_DURATION = 0.3f;

    private static bool _hasBeenOpenedBefore;

    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void Start()
    {
        if (_hasBeenOpenedBefore)
        {
            Hide();
        }
        else
        {
            _hasBeenOpenedBefore = true;
        }
    }

    public UniTask Show()
    {
        _image.raycastTarget = true;

        return _image.DOFade(1f, FADE_DURATION)
              .From(0f)
              .AsyncWaitForCompletion()
              .AsUniTask();
    }

    private void Hide()
    {
        _image.DOFade(0f, FADE_DURATION)
              .From(1f)
              .OnComplete(() => _image.raycastTarget = false);
    }
}
