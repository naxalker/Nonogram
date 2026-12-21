using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

// Fullscreen view of one picture, closes on tap.
[RequireComponent(typeof(Button))]
public class GalleryViewer : MonoBehaviour
{
    private const float APPEAR_DURATION = 0.3f;

    [SerializeField] private Transform _frame;
    [SerializeField] private Image _pictureImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private StarsView _starsView;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => gameObject.SetActive(false));
    }

    public async void Show(Sprite picture, LocalizedString pictureName, int stars)
    {
        gameObject.SetActive(true);

        _pictureImage.sprite = picture;
        _starsView.Show(stars);
        _nameText.text = "";

        _frame.DOKill();
        _frame.DOScale(1f, APPEAR_DURATION)
            .From(0.5f)
            .SetEase(Ease.OutBack);

        _nameText.text = await pictureName.GetLocalizedStringAsync();
    }
}
