using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CurrentLevelPanel : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private Sprite _incompleteLevelSprite;
    [SerializeField] private Color _incompleteLevelColor;

    [Header("References")]
    [SerializeField] private Image _levelImage;
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private Image[] _attemptsImages;
    [SerializeField] private TextMeshProUGUI _elapsedTimeText;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Setup(Sprite levelSprite, string levelName, int attemptsCount, float elapsedTime, float progress)
    {
        gameObject.SetActive(true);

        if (levelSprite == null)
        {
            _levelImage.sprite = _incompleteLevelSprite;
            _levelImage.color = _incompleteLevelColor;
        }
        else
        {
            _levelImage.sprite = levelSprite;
            _levelImage.color = Color.white;
        }

        _levelNameText.text = levelName;

        for (int i = 0; i < _attemptsImages.Length; i++)
        {
            _attemptsImages[i].gameObject.SetActive(i < attemptsCount);
        }

        _elapsedTimeText.text = string.Format("{0:00}:{1:00}", (int)(elapsedTime / 60), (int)(elapsedTime % 60));
        _progressSlider.value = progress;
        _progressText.text = $"Прогресс: {(int)(progress * 100)}%";
    }
}
