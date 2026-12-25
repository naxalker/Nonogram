using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The system "back" button or gesture of Android, Unity reports it as Escape.
public class BackButton : MonoBehaviour
{
    // From top to bottom, the first visible one is pressed.
    [SerializeField] private Button[] _buttons;
    [SerializeField] private Image _fadeImage;

    [Header("Only in the menu")]
    [SerializeField] private MenuNavigation _menuNavigation;

#if UNITY_ANDROID
    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        // Another scene is being loaded.
        if (_fadeImage.raycastTarget) return;

        foreach (Button button in _buttons)
        {
            if (button.isActiveAndEnabled)
            {
                button.onClick.Invoke();
                return;
            }
        }

        if (_menuNavigation == null) return;

        if (_menuNavigation.IsHome)
            Application.Quit();
        else
            _menuNavigation.NavigateHome();
    }
#endif
}
