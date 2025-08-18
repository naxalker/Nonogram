using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using YG;

[RequireComponent(typeof(TextMeshProUGUI))]
public class GreetingsLabel : MonoBehaviour
{
    [SerializeField] private LocalizedString _greetingsString;
    [SerializeField] private LocalizedString _guestString;

    private TextMeshProUGUI _greetingsText;

    private string _playerName;

    private void Awake()
    {
        _greetingsText = GetComponent<TextMeshProUGUI>();

        LocalizationSettings.SelectedLocaleChanged += LocaleChangedHandler;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -= LocaleChangedHandler;
    }

    private void Start()
    {
        _playerName = YG2.player.name;

        UpdateGreetings();
    }

    private void LocaleChangedHandler(Locale locale)
    {
        UpdateGreetings();
    }

    private async void UpdateGreetings()
    {
        string playerName = _playerName;

        if (_playerName == "unauthorized" || _playerName == "anonymous")
        {
            playerName = await _guestString.GetLocalizedStringAsync();
        }

        _greetingsString.Arguments = new object[] { playerName };

        _greetingsText.text = await _greetingsString.GetLocalizedStringAsync();
    }
}
