using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class SettingsPanel : MonoBehaviour
{
    private const float ANIMATION_DURATION = 0.3f;

    [Header("Volume Button")]
    [SerializeField] private Button _volumeButton;
    [SerializeField] private Image _volumeImage;
    [SerializeField] private Sprite _volumeOnSprite;
    [SerializeField] private Sprite _volumeOffSprite;

    [Header("Language Button")]
    [SerializeField] private Button _languageButton;
    [SerializeField] private TextMeshProUGUI _languageText;

    [Header("Theme Button")]
    [SerializeField] private Button _themeButton;

    [Header("Reset Settings")]
    [SerializeField] private Button _resetButton;
    [SerializeField] private GameObject _resetWarningPanel;
    [SerializeField] private Transform _resetWarningWindow;
    [SerializeField] private Button _confirmResetButton;
    [SerializeField] private Button _cancelResetButton;

    private SettingsManager _settingsManager;
    private ThemeManager _themeManager;

    [Inject]
    private void Construct(SettingsManager settingsManager, ThemeManager themeManager)
    {
        _settingsManager = settingsManager;
        _themeManager = themeManager;
    }

    private void Awake()
    {
        _volumeButton.onClick.AddListener(VolumeButtonClickHandler);

        _languageButton.onClick.AddListener(LanguageButtonClickedHandler);

        _themeButton.onClick.AddListener(ThemeButtonClickedHandler);

        _resetButton.onClick.AddListener(ResetButtonClickedHandler);
        _confirmResetButton.onClick.AddListener(ConfirmResetClickedHandler);
        _cancelResetButton.onClick.AddListener(CancelResetClickedHandler);
    }

    private void Start()
    {
        UpdateButtons();
    }

    private void VolumeButtonClickHandler()
    {
        _settingsManager.ToggleVolume();

        _volumeImage.sprite = _settingsManager.IsVolumeOn
            ? _volumeOnSprite
            : _volumeOffSprite;
    }

    private void LanguageButtonClickedHandler()
    {
        _settingsManager.ToggleLanguage();

        UpdateLanguageText();
    }

    private void ThemeButtonClickedHandler()
    {
        _themeManager.NextTheme();
    }

    private void ResetButtonClickedHandler()
    {
        _resetWarningPanel.SetActive(true);
        _resetWarningWindow.DOScale(Vector3.one, ANIMATION_DURATION)
            .From(Vector3.zero)
            .SetEase(Ease.OutBack);
    }

    private void ConfirmResetClickedHandler()
    {
        _settingsManager.ResetProgress();
    }

    private void CancelResetClickedHandler()
    {
        HideWarningPanel();
    }

    private void UpdateButtons()
    {
        _volumeImage.sprite = _settingsManager.IsVolumeOn
            ? _volumeOnSprite
            : _volumeOffSprite;

        UpdateLanguageText();
    }

    private void UpdateLanguageText()
    {
        _languageText.text = _settingsManager.LanguageName;
    }

    private void HideWarningPanel()
    {
        _resetWarningWindow.DOScale(Vector3.zero, ANIMATION_DURATION)
            .SetEase(Ease.InBack)
            .From(Vector3.one)
            .OnComplete(() => _resetWarningPanel.SetActive(false));
    }
}
