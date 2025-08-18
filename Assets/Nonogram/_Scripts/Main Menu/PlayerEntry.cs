using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class PlayerEntry : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _rankText;
    [SerializeField] private Image _rankImage;
    [SerializeField] private Image _photoImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _scoreText;

    private Image _image;

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    public void Setup(
        int rank,
        Sprite rankSprite,
        string _playerName,
        int _playerScore,
        bool isCurrentPlayer)
    {
        _rankText.text = rank.ToString();
        _rankImage.sprite = rankSprite;
        _nameText.text = _playerName;
        _scoreText.text = _playerScore.ToString();

        if (isCurrentPlayer)
        {
            _image.enabled = true;
        }
    }

    public void SetPlayerPhoto(Sprite playerPhoto)
    {
        _photoImage.sprite = playerPhoto;
    }
}
