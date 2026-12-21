using UnityEngine;

// Keeps the game vertical on wide screens (desktop portals). The sides are filled by the background camera.
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(Camera))]
public class PortraitCamera : MonoBehaviour
{
    private const float MAX_ASPECT_RATIO = 1080f / 1920f;

    private Camera _camera;
    private int _screenWidth, _screenHeight;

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

        float width = Mathf.Min(1f, MAX_ASPECT_RATIO * _screenHeight / _screenWidth);
        _camera.rect = new Rect((1f - width) / 2f, 0f, width, 1f);
    }
}
