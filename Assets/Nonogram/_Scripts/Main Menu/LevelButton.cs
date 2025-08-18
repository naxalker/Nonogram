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

    private Button _button;
    private Image _bgImage;
    private Outline _outline;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _bgImage = GetComponent<Image>();
        _outline = GetComponent<Outline>();
    }

    public void Setup(int levelId,
                    Color _bgColor,
                    Sprite levelSprite,
                    string levelName,
                    string size,
                    Action<int> onClickAction = null)
    {
        _button.onClick.AddListener(() => onClickAction?.Invoke(levelId));

        _bgImage.color = _bgColor;

        Color outlineColor = _bgColor * 0.9f;
        outlineColor.a = 1f;
        _outline.effectColor = outlineColor;

        _levelImage.sprite = levelSprite;

        _levelNameText.text = levelName;
        _levelSizeText.text = size;
    }
}
