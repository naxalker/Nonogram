using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class GalleryItem : MonoBehaviour
{
    [SerializeField] private Image _pictureImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private StarsView _starsView;

    public void Setup(Sprite picture, int stars, Color nameColor, Action onClick)
    {
        _pictureImage.sprite = picture;
        _nameText.text = "";
        _nameText.color = nameColor;
        _starsView.Show(stars);

        GetComponent<Button>().onClick.AddListener(() => onClick());
    }

    public void SetName(string pictureName)
    {
        _nameText.text = pictureName;
    }
}
