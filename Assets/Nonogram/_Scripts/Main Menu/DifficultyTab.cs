using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(Image))]
public class DifficultyTab : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;

    public void Setup(Action onClick)
    {
        GetComponent<Button>().onClick.AddListener(() => onClick());
    }

    public void SetSelected(bool isSelected, ColorTheme theme)
    {
        GetComponent<Image>().color = isSelected ? theme.Primary : theme.Surface;
        _label.color = isSelected ? Color.white : theme.TextSecondary;
    }
}
