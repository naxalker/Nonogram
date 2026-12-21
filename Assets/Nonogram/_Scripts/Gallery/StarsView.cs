using UnityEngine;
using UnityEngine.UI;

public class StarsView : MonoBehaviour
{
    [SerializeField] private Image[] _starImages;
    [SerializeField] private Color _missedColor;

    public void Show(int stars)
    {
        for (int i = 0; i < _starImages.Length; i++)
        {
            _starImages[i].color = i < stars ? Color.white : _missedColor;
        }
    }
}
