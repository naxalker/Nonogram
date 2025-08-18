using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class NextLevelButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _buttonLabel;
    [SerializeField] private TextMeshProUGUI _levelInfoText;
    [SerializeField] private LocalizedString _levelNumberString;
    [SerializeField] private LocalizedString _easyDifficultyString;
    [SerializeField] private LocalizedString _normalDifficultyString;
    [SerializeField] private LocalizedString _hardDifficultyString;

    private LevelDifficulty _levelDifficulty;

    private Button _button;

    public void Awake()
    {
        _button = GetComponent<Button>();

        gameObject.SetActive(false);

        LocalizationSettings.SelectedLocaleChanged +=
            SelectedLocaleChangedHandler;
    }

    private void OnDestroy()
    {
        LocalizationSettings.SelectedLocaleChanged -=
            SelectedLocaleChangedHandler;
    }

    private async void SelectedLocaleChangedHandler(Locale locale)
    {
        _levelInfoText.text = _levelDifficulty switch
        {
            LevelDifficulty.Easy =>
                await _easyDifficultyString.GetLocalizedStringAsync(),
            LevelDifficulty.Medium =>
                await _normalDifficultyString.GetLocalizedStringAsync(),
            LevelDifficulty.Hard =>
                await _hardDifficultyString.GetLocalizedStringAsync(),
            _ => "Unknown Difficulty"
        } + " | " + await _levelNumberString.GetLocalizedStringAsync();
    }

    public async void Setup(
        string label,
        LevelDifficulty levelDifficulty,
        int levelNumber,
        Action onClick)
    {
        gameObject.SetActive(true);

        _buttonLabel.text = label;

        gameObject.SetActive(true);

        _levelDifficulty = levelDifficulty;

        string levelDifficultyString = levelDifficulty switch
        {
            LevelDifficulty.Easy
                => await _easyDifficultyString.GetLocalizedStringAsync(),
            LevelDifficulty.Medium
                => await _normalDifficultyString.GetLocalizedStringAsync(),
            LevelDifficulty.Hard
                => await _hardDifficultyString.GetLocalizedStringAsync(),
            _ => "Unknown Difficulty"
        };

        _levelNumberString.Arguments = new object[] { levelNumber };
        string levelNumberString =
            await _levelNumberString.GetLocalizedStringAsync();

        _levelInfoText.text =
            levelDifficultyString + " | " + levelNumberString;

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(() => onClick.Invoke());
    }
}
