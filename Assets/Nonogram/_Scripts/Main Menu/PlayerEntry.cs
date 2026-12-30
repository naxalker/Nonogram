using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PlayerEntry : MonoBehaviour
{
    private const string UNKNOWN_RANK = "–";

    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private Image _rankImage;
    [SerializeField] private Image _photoImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private LocalizedString _guestString;

    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void OnDestroy()
    {
        _guestString.StringChanged -= SetName;
    }

    // A player without a name is shown as a guest, a player without a place has a zero rank.
    public void Setup(
        int rank,
        Sprite crownSprite,
        string _playerName,
        int _playerScore,
        bool isCurrentPlayer)
    {
        bool hasCrown = crownSprite != null;
        _rankText.gameObject.SetActive(!hasCrown);
        _rankImage.gameObject.SetActive(hasCrown);

        _rankText.text = rank > 0 ? rank.ToString() : UNKNOWN_RANK;
        _rankImage.sprite = crownSprite;

        if (_playerName != null)
            SetName(_playerName);
        else
            _guestString.StringChanged += SetName;

        _scoreText.text = _playerScore.ToString();

        if (isCurrentPlayer)
        {
            _image.enabled = true;
        }
    }

    private void SetName(string playerName)
    {
        _nameText.text = playerName;
    }

    public void SetPlayerPhoto(Sprite playerPhoto)
    {
        _photoImage.sprite = playerPhoto;
    }
}
