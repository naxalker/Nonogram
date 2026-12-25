using UnityEngine;
using UnityEngine.UI;
using Zenject;

// Darkens the sides of wide screens together with a popup overlay: the main camera draws only the middle column,
// the sides are the plain color of the background camera.
[RequireComponent(typeof(Image))]
public class SideDim : MonoBehaviour
{
    [SerializeField] private Camera _backgroundCamera;

    private Image _image;
    private ThemeManager _themeManager;

    [Inject]
    private void Construct(ThemeManager themeManager)
    {
        _themeManager = themeManager;
    }

    private void Awake()
    {
        _image = GetComponent<Image>();
    }

    private void LateUpdate()
    {
        // Includes the fading of the parent canvas groups.
        float alpha = _image.color.a * _image.canvasRenderer.GetInheritedAlpha();

        // The overlay itself is blended in linear space.
        Color color = Color.Lerp(_themeManager.Theme.Background.linear, _image.color.linear, alpha).gamma;
        color.a = 1f;

        _backgroundCamera.backgroundColor = color;
    }

    private void OnDisable()
    {
        // The camera can already be destroyed when the scene is unloaded.
        if (_backgroundCamera != null)
            _backgroundCamera.backgroundColor = _themeManager.Theme.Background;
    }
}
