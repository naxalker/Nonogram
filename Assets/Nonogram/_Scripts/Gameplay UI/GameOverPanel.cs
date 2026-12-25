using UnityEngine;
using UnityEngine.UI;
using Zenject;
using DG.Tweening;
using System;
using TMPro;
using Random = UnityEngine.Random;
using UnityEngine.Localization;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(AudioSource))]
public class GameOverPanel : MonoBehaviour
{
    public event Action OnNextLevelClicked;
    public event Action OnHomeClicked;
    public event Action OnRestartClicked;

    [Header("Particles")]
    [SerializeField] private ParticleSystem _confettiParticleSystem;

    [Header("Audio")]
    [SerializeField] private AudioClip _victorySound;
    [SerializeField] private AudioClip _loseSound;

    [Header("Game Over Text")]
    [SerializeField] private TextMeshProUGUI _gameOverText;
    [SerializeField] private LocalizedString[] _gameOverMessages;
    [SerializeField] private LocalizedString _dailyRewardString;

    [Header("Hidden while the panel is shown")]
    [SerializeField] private GameObject _gameplayControls;

    [Header("Option Panel")]
    [SerializeField] private Transform _optionPanel;
    [SerializeField] private Button _nextLevelButton;
    [SerializeField] private Button _restartButton;
    [SerializeField] private Button _homeButton;

    [Header("Extra Life Panel")]
    [SerializeField] private GameObject _extraLifeDim;
    [SerializeField] private Transform _extraLifePanel;
    [SerializeField] private Button _extraLifeButton;
    [SerializeField] private Button _declineButton;

    private bool _extraLifeAlreadyGiven;
    private AudioSource _audioSource;

    private LevelManager _levelManager;
    private AttemptsManager _attemptsManager;
    private DailyPuzzleManager _dailyPuzzleManager;
    private Color _textColor;

    [Inject]
    private void Construct(LevelManager levelManager, AttemptsManager attemptsManager, ThemeManager themeManager, DailyPuzzleManager dailyPuzzleManager)
    {
        _levelManager = levelManager;
        _attemptsManager = attemptsManager;
        _textColor = themeManager.Theme.Text;
        _dailyPuzzleManager = dailyPuzzleManager;
    }

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();

        _nextLevelButton.onClick.AddListener(() => OnNextLevelClicked?.Invoke());
        _homeButton.onClick.AddListener(() => OnHomeClicked?.Invoke());
        _restartButton.onClick.AddListener(() => OnRestartClicked?.Invoke());
        _extraLifeButton.onClick.AddListener(ExtraLifeButtonClickedHandler);
        _declineButton.onClick.AddListener(DeclineButtonClickedHandler);

        _levelManager.OnGameOver += GameOverHandler;
    }

    private void Start()
    {
        _optionPanel.gameObject.SetActive(false);
        _gameOverText.gameObject.SetActive(false);
        _extraLifeDim.SetActive(false);
        _extraLifePanel.gameObject.SetActive(false);

        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _levelManager.OnGameOver -= GameOverHandler;
    }

    private void GameOverHandler(bool isVictory)
    {
        gameObject.SetActive(true);
        _gameplayControls.SetActive(false);

        if (isVictory)
        {
            ShowVictory();
        }
        else
        {
            if (_extraLifeAlreadyGiven == false && PlatformBridge.Service.IsRewardedSupported)
            {
                ShowExtraLifePanel();
            }
            else
            {
                ShowLose();
            }
        }
    }

    private void ShowVictory()
    {
        _optionPanel.gameObject.SetActive(true);

        _restartButton.gameObject.SetActive(false);

        _nextLevelButton.transform.localScale = Vector3.zero;
        _homeButton.transform.localScale = Vector3.zero;

        _gameOverText.gameObject.SetActive(true);
        _gameOverText.text = _levelManager.LevelName;
        _gameOverText.color =
            new Color(_textColor.r, _textColor.g, _textColor.b, 0f);

        if (_levelManager.DailyReward > 0)
            AddDailyRewardText();

        _confettiParticleSystem.Play();

        _optionPanel.DOScale(Vector3.one, 0.6f)
            .SetEase(Ease.OutBack)
            .From(Vector3.zero)
            .SetDelay(.5f)
            .OnComplete(() =>
            {
                _gameOverText.DOFade(1f, 1f).From(0f);

                _nextLevelButton.transform.DOScale(Vector3.one, 0.4f)
                    .SetEase(Ease.OutBack)
                    .From(Vector3.zero)
                    .SetDelay(0.1f);

                _homeButton.transform.DOScale(Vector3.one, 0.4f)
                    .SetEase(Ease.OutBack)
                    .From(Vector3.zero)
                    .SetDelay(0.25f);
            });

        _audioSource.clip = _victorySound;
        _audioSource.Play();
    }

    private async void AddDailyRewardText()
    {
        _dailyRewardString.Arguments =
            new object[] { _dailyPuzzleManager.Streak, _levelManager.DailyReward };

        string rewardText = await _dailyRewardString.GetLocalizedStringAsync();

        _gameOverText.text = $"{_levelManager.LevelName}\n<size=60%>{rewardText}</size>";
    }

    private async void ShowLose()
    {
        _optionPanel.gameObject.SetActive(true);

        _nextLevelButton.gameObject.SetActive(false);

        _restartButton.transform.localScale = Vector3.zero;
        _homeButton.transform.localScale = Vector3.zero;

        _gameOverText.gameObject.SetActive(true);
        _gameOverText.text =
                await _gameOverMessages[
                        Random.Range(0, _gameOverMessages.Length)]
                            .GetLocalizedStringAsync();
        _gameOverText.color =
            new Color(_textColor.r, _textColor.g, _textColor.b, 0f);

        _optionPanel.DOScale(Vector3.one, 0.6f)
            .SetEase(Ease.OutBack)
            .From(Vector3.zero)
            .SetDelay(.5f)
            .OnComplete(() =>
            {
                _gameOverText.DOFade(1f, 1f).From(0f);

                _restartButton.transform.DOScale(Vector3.one, 0.4f)
                    .SetEase(Ease.OutBack)
                    .From(Vector3.zero)
                    .SetDelay(0.1f);

                _homeButton.transform.DOScale(Vector3.one, 0.4f)
                    .SetEase(Ease.OutBack)
                    .From(Vector3.zero)
                    .SetDelay(0.25f);
            });

        _audioSource.clip = _loseSound;
        _audioSource.Play();
    }

    private void ShowExtraLifePanel()
    {
        _extraLifeDim.SetActive(true);
        _extraLifePanel.gameObject.SetActive(true);

        _extraLifeAlreadyGiven = true;

        _extraLifePanel.DOScale(Vector3.one, 0.5f)
            .SetEase(Ease.OutBack)
            .From(Vector3.zero)
            .SetDelay(.5f);
    }

    private void ExtraLifeButtonClickedHandler()
    {
        PlatformBridge.Service.ShowRewarded("extraLife", () =>
        {
            gameObject.SetActive(false);
            _extraLifeDim.SetActive(false);
            _extraLifePanel.gameObject.SetActive(false);
            _gameplayControls.SetActive(true);

            // Last, because it can finish the level and show this panel again.
            _attemptsManager.AddExtraAttempt();
        });
    }

    private void DeclineButtonClickedHandler()
    {
        _extraLifeDim.SetActive(false);
        _extraLifePanel.DOScale(Vector3.zero, 0.5f)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                _extraLifePanel.gameObject.SetActive(false);
            });

        ShowLose();
    }
}
