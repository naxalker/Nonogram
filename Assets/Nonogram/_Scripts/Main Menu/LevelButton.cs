using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class LevelButton : MonoBehaviour
{
    [SerializeField] private Image _levelImage;
    [SerializeField] private TextMeshProUGUI _levelNameText;
    [SerializeField] private TextMeshProUGUI _levelSizeText;
    [SerializeField] private StarsView _starsView;

    private Button _button;
    private Image _bgImage;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _bgImage = GetComponent<Image>();
    }

    public void Setup(int levelId,
                    Color bgColor,
                    Color imageColor,
                    Color textColor,
                    Sprite levelSprite,
                    string levelName,
                    string size,
                    int stars,
                    Action<int> onClickAction = null)
    {
        _button.onClick.AddListener(() => onClickAction?.Invoke(levelId));

        _bgImage.color = bgColor;

        _levelImage.sprite = levelSprite;
        _levelImage.color = imageColor;

        _levelNameText.color = textColor;
        _levelSizeText.color = textColor;
        _levelNameText.text = levelName;
        _levelSizeText.text = size;

        // Solved levels show the result instead of the size.
        _levelSizeText.gameObject.SetActive(stars == 0);
        _starsView.gameObject.SetActive(stars > 0);
        _starsView.Show(stars);
    }
}
