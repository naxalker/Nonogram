using System;
using UnityEngine;
using Zenject;
using System.Linq;

public class LevelManager : IInitializable, IDisposable, ITickable
{
    public event Action<bool> OnGameOver; // isVictory
    public event Action OnGamePaused;
    public event Action OnGameUnpaused;

    // Every save sends the whole progress to the platform, so it is not done after each cell.
    private const float AUTOSAVE_INTERVAL = 10f;

    [Inject] private readonly GridManager _gridManager;
    [Inject] private readonly AttemptsManager _attemptsManager;
    [Inject] private readonly SavesManager _savesManager;
    [Inject] private readonly DailyPuzzleManager _dailyPuzzleManager;

    private LevelConfig _levelConfig;
    private bool _isGameActive = true;
    private float _elapsedTime = 0f;
    private bool _isDailyPuzzle;
    private bool _hasUnsavedChanges;
    private float _timeSinceSave;

    private readonly int _levelId;
    private readonly LevelConfig[] _levelConfigs;
    private readonly SignalBus _signalBus;
    private readonly GameOverPanel _gameOverPanel;
    private readonly GameSceneLoader _sceneLoader;
    private readonly PausePanel _pausePanel;

    public LevelManager(
        [Inject(Optional = true)] int? levelId,
        LevelConfig[] levelConfigs,
        SignalBus signalBus,
        GameOverPanel gameOverPanel,
        GameSceneLoader sceneLoader,
        PausePanel pausePanel)
    {
        _levelId = levelId ?? 1;
        _levelConfigs = levelConfigs;
        _signalBus = signalBus;
        _gameOverPanel = gameOverPanel;
        _sceneLoader = sceneLoader;
        _pausePanel = pausePanel;
    }

    public int LevelId => _levelId;
    public Sprite ColoredSprite => _levelConfig.ColoredSprite;
    public string LevelName => _levelConfig.Name.GetLocalizedString();
    public LevelDifficulty Difficulty => _levelConfig.LevelDifficulty;
    public float ElapsedTime => _elapsedTime;
    // Free hints given for the daily puzzle, 0 for ordinary levels.
    public int DailyReward { get; private set; }

    public void Initialize()
    {
        _levelConfig =
            Array.Find(
                _levelConfigs,
                config => config.LevelId == _levelId
            );

        if (_levelConfig == null)
        {
            Debug.LogError("LevelConfig for level"
                           + $"ID {_levelId} not found.");
            return;
        }

        _isDailyPuzzle = _dailyPuzzleManager.IsActivePuzzle(_levelId);

        _gridManager.GeneratePattern(_levelConfig.OutlineSprite);
        // _gridManager.CheckForCompletedRows();

        IReadOnlyLevelData levelData = _savesManager.LevelsData[_levelConfig.LevelId];

        // Only an unfinished level has saved cells.
        if (levelData.CellStates != null)
        {
            _gridManager.SetPlayerPattern(levelData.CellStates);
            _elapsedTime = levelData.ElapsedTime;
            _attemptsManager.SetAttempts(levelData.Attempts);
        }

        _gridManager.OnCompleted += GameCompletedHandler;
        _gridManager.OnPlayerPatternChanged += PlayerPatternChangedHandler;

        _attemptsManager.OnAttemptsCountChanged += AttemptsCountChangedHandler;

        _gameOverPanel.OnNextLevelClicked += NextLevelClickedHandler;
        _gameOverPanel.OnRestartClicked += RestartClickedHandler;
        _gameOverPanel.OnHomeClicked += GameOverHomeClickedHandler;

        _pausePanel.OnRestartClicked += RestartClickedHandler;
        _pausePanel.OnHomeClicked += PauseHomeClickedHandler;
        _pausePanel.OnAppeared += PauseRequestedHandler;
        _pausePanel.OnDisappeared += UnpauseRequestedHandler;

        Application.focusChanged += FocusChangedHandler;

        PlatformBridge.Service.LevelStarted(_levelId);
    }

    public void Tick()
    {
        if (!_isGameActive) return;

        _elapsedTime += Time.deltaTime;
        _timeSinceSave += Time.deltaTime;

        if (_hasUnsavedChanges && _timeSinceSave >= AUTOSAVE_INTERVAL)
            SaveUnfinishedLevel();
    }

    public void Dispose()
    {
        _gridManager.OnCompleted -= GameCompletedHandler;
        _gridManager.OnPlayerPatternChanged -= PlayerPatternChangedHandler;

        _attemptsManager.OnAttemptsCountChanged -= AttemptsCountChangedHandler;

        _gameOverPanel.OnNextLevelClicked -= NextLevelClickedHandler;
        _gameOverPanel.OnRestartClicked -= RestartClickedHandler;
        _gameOverPanel.OnHomeClicked -= GameOverHomeClickedHandler;

        _pausePanel.OnRestartClicked -= RestartClickedHandler;
        _pausePanel.OnHomeClicked -= PauseHomeClickedHandler;
        _pausePanel.OnAppeared -= PauseRequestedHandler;
        _pausePanel.OnDisappeared -= UnpauseRequestedHandler;

        Application.focusChanged -= FocusChangedHandler;
    }

    private void GameCompletedHandler()
    {
        // A mistake with the last heart can also reveal the last cell, the level is already lost then.
        if (_isGameActive)
            ProcessGameOver(true);
    }

    private void PlayerPatternChangedHandler()
    {
        _hasUnsavedChanges = true;
    }

    private void AttemptsCountChangedHandler(int currentValue, int previousValue)
    {
        if (currentValue <= 0)
        {
            ProcessGameOver(false);
        }
        else if (currentValue > previousValue)
        {
            ProcessContinue();
        }
    }

    private void ProcessGameOver(bool isVictory)
    {
        if (isVictory && _isDailyPuzzle)
            DailyReward = _dailyPuzzleManager.Complete();

        OnGameOver?.Invoke(isVictory);

        _isGameActive = false;

        if (isVictory)
        {
            PlatformBridge.Service.LevelCompleted(_levelId);

            _savesManager.SaveLevelProgress(
                _levelId,
                true,
                1f,
                null,
                _attemptsManager.AttemptsCount,
                _elapsedTime,
                _isDailyPuzzle
            );

            // Statistics count the completed levels, so this one has to be saved already.
            _signalBus.Fire(new LevelVictorySignal(_elapsedTime));
#if UNITY_EDITOR
            Debug.Log("You won!");
#endif
        }
        else
        {
            PlatformBridge.Service.LevelFailed(_levelId);

            ClearUnfinishedLevel();
#if UNITY_EDITOR
            Debug.Log("Game Over! No attempts left.");
#endif
        }
    }

    private void ProcessContinue()
    {
        OnGameUnpaused?.Invoke();
        _isGameActive = true;

        PlatformBridge.Service.LevelResumed();

        // The mistake that took the last heart revealed the last cell, so nothing is left to solve.
        if (_gridManager.LevelProgress >= 1f)
            ProcessGameOver(true);
    }

    private void NextLevelClickedHandler()
    {
        // After the daily puzzle the player returns to where they left off.
        int currentLevelId = _isDailyPuzzle
            ? _savesManager.LastPlayedLevel?.LevelId ?? 0
            : _levelId;

        LevelConfig nextLevelConfig = _levelConfigs.FirstOrDefault(config =>
            config.LevelId >= currentLevelId && !_savesManager.LevelsData[config.LevelId].IsCompleted);

        if (nextLevelConfig != null)
        {
            _sceneLoader.LoadLevel(nextLevelConfig.LevelId);
            return;
        }

        nextLevelConfig = _levelConfigs.FirstOrDefault(
            config => !_savesManager.LevelsData[config.LevelId].IsCompleted);

        if (nextLevelConfig != null)
        {
            _sceneLoader.LoadLevel(nextLevelConfig.LevelId);
            return;
        }

        _sceneLoader.LoadLevel(1);
    }

    private void RestartClickedHandler()
    {
        ClearUnfinishedLevel();

        _sceneLoader.LoadLevel(_levelId);
    }

    private void GameOverHomeClickedHandler()
    {
        _sceneLoader.LoadMainMenu();
    }

    private void PauseHomeClickedHandler()
    {
        SaveUnfinishedLevel();

        _sceneLoader.LoadMainMenu();
    }

    private void SaveUnfinishedLevel()
    {
        _savesManager.SaveLevelProgress(
            _levelId,
            false,
            _gridManager.LevelProgress,
            _gridManager.PlayerPattern,
            _attemptsManager.AttemptsCount,
            _elapsedTime,
            _isDailyPuzzle
        );

        _hasUnsavedChanges = false;
        _timeSinceSave = 0f;
    }

    private void ClearUnfinishedLevel()
    {
        _savesManager.SaveLevelProgress(
            _levelId,
            false,
            0f,
            null,
            AttemptsManager.MAX_ATTEMPTS,
            0f,
            _isDailyPuzzle
        );
    }

    // A minimized app can be closed by the system without any notice.
    private void FocusChangedHandler(bool hasFocus)
    {
        if (!hasFocus && _isGameActive && _hasUnsavedChanges)
            SaveUnfinishedLevel();
    }

    private void PauseRequestedHandler()
    {
        if (_hasUnsavedChanges)
            SaveUnfinishedLevel();

        _isGameActive = false;

        PlatformBridge.Service.LevelPaused();

        OnGamePaused?.Invoke();
    }

    private void UnpauseRequestedHandler()
    {
        _isGameActive = true;

        PlatformBridge.Service.LevelResumed();

        OnGameUnpaused?.Invoke();
    }
}
