using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

// The title is drawn on the logo, in Cyrillic for Russian and in Latin letters for other languages.
[RequireComponent(typeof(Image))]
public class MenuLogo : MonoBehaviour
{
    private const string CYRILLIC_LOCALE = "ru";

    [SerializeField] private Sprite _latinSprite;
    [SerializeField] private Sprite _cyrillicSprite;

    private void Awake()
    {
        LocalizationSettings.SelectedLocaleChanged += UpdateSprite;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= UpdateSprite;
    }

    private void Start()
    {
        UpdateSprite(LocalizationSettings.SelectedLocale);
    }

    private void UpdateSprite(Locale locale)
    {
        GetComponent<Image>().sprite =
            locale.Identifier.Code == CYRILLIC_LOCALE ? _cyrillicSprite : _latinSprite;
    }
}
