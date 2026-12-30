using UnityEngine;
using UnityEngine.UI;

// Phones and tablets are filled completely. On wide screens (desktop portals) the game stays vertical,
// the sides are filled by the background camera.
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Camera))]
public class PortraitCamera : MonoBehaviour
{
    private const float REFERENCE_HEIGHT = 1920f;
    private const float PHONE_ASPECT_RATIO = 1080f / REFERENCE_HEIGHT;
    private const float TABLET_ASPECT_RATIO = 3f / 4f;

    [SerializeField] private CanvasScaler _canvasScaler;

    private Camera _camera;
    private int _screenWidth, _screenHeight;

    public static float GetLayoutAspect(float screenAspect)
        => Mathf.Min(screenAspect, screenAspect < 1f ? TABLET_ASPECT_RATIO : PHONE_ASPECT_RATIO);

    // In canvas units, follows from the canvas scaler settings below.
    public static float GetLayoutHeight(float screenAspect)
        => REFERENCE_HEIGHT * Mathf.Sqrt(Mathf.Max(1f, PHONE_ASPECT_RATIO / screenAspect));

    private void Awake()
    {
        _camera = GetComponent<Camera>();

        UpdateRect();
    }

    private void Update()
    {
        if (Screen.width != _screenWidth || Screen.height != _screenHeight)
            UpdateRect();
    }

    private void UpdateRect()
    {
        _screenWidth = Screen.width;
        _screenHeight = Screen.height;

        float screenAspect = (float)_screenWidth / _screenHeight;
        float width = GetLayoutAspect(screenAspect) / screenAspect;
        _camera.rect = new Rect((1f - width) / 2f, 0f, width, 1f);

        // A tablet gets extra width, the height of the layout stays the same as on a phone.
        _canvasScaler.matchWidthOrHeight = screenAspect > PHONE_ASPECT_RATIO ? 1f : 0.5f;
    }
}
