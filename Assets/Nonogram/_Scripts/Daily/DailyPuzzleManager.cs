using System;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

// Picks one level a day. Solving it extends the streak and gives free hints.
public class DailyPuzzleManager : IInitializable, IDisposable, IResettable
{
    private const string DAILY_PUZZLE_KEY = "DailyPuzzle";
    private const string DATE_FORMAT = "yyyy-MM-dd";
    private const int MAX_REWARD_HINTS = 3;

    private readonly SavesManager _savesManager;
    private readonly HintsManager _hintsManager;
    private readonly LevelConfig[] _levelConfigs;
    private readonly SignalBus _signalBus;

    private DailyPuzzleData _data;

    public DailyPuzzleManager(
        SavesManager savesManager,
        HintsManager hintsManager,
        LevelConfig[] levelConfigs,
        SignalBus signalBus)
    {
        _savesManager = savesManager;
        _hintsManager = hintsManager;
        _levelConfigs = levelConfigs;
        _signalBus = signalBus;

        _data = JsonConvert.DeserializeObject<DailyPuzzleData>(
            PlatformBridge.Service.GetString(DAILY_PUZZLE_KEY, "{}")) ?? new DailyPuzzleData();
    }

    public bool IsCompletedToday => _data.LastCompletedDate == ToKey(DateTime.Now);

    // The streak is alive until a whole day is missed.
    public int Streak =>
        IsCompletedToday || _data.LastCompletedDate == ToKey(DateTime.Now.AddDays(-1)) ? _data.Streak : 0;

    public int NextReward => Mathf.Min(Streak + 1, MAX_REWARD_HINTS);

    public void Initialize()
    {
        _signalBus.Subscribe<ProgressResetSignal>(ResetProgress);
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<ProgressResetSignal>(ResetProgress);
    }

    public int GetTodayLevelId()
    {
        string today = ToKey(DateTime.Now);

        if (_data.Date != today)
        {
            _data.Date = today;
            _data.LevelId = PickLevelId();
            Save();
        }

        return _data.LevelId;
    }

    public bool IsActivePuzzle(int levelId) =>
        _data.LevelId == levelId && _data.LastCompletedDate != _data.Date;

    // Counts for the day the puzzle was given, so finishing right after midnight keeps the streak.
    // Returns the number of free hints given as a reward.
    public int Complete()
    {
        DateTime date = DateTime.ParseExact(_data.Date, DATE_FORMAT, CultureInfo.InvariantCulture);

        _data.Streak = _data.LastCompletedDate == ToKey(date.AddDays(-1)) ? _data.Streak + 1 : 1;
        _data.LastCompletedDate = _data.Date;
        Save();

        int reward = Mathf.Min(_data.Streak, MAX_REWARD_HINTS);
        _hintsManager.AddFreeHints(reward);

        return reward;
    }

    public void ResetProgress()
    {
        _data = new DailyPuzzleData();
        PlatformBridge.Service.DeleteKey(DAILY_PUZZLE_KEY);
        PlatformBridge.Service.Save();
    }

    // Unsolved levels first, hard ones only when nothing easier is left.
    private int PickLevelId()
    {
        LevelConfig[] candidates = _levelConfigs
            .Where(config => !_savesManager.LevelsData[config.LevelId].IsCompleted)
            .ToArray();

        if (candidates.Length == 0)
            candidates = _levelConfigs;

        LevelConfig[] easierCandidates = candidates
            .Where(config => config.LevelDifficulty != LevelDifficulty.Hard)
            .ToArray();

        if (easierCandidates.Length > 0)
            candidates = easierCandidates;

        return candidates[Random.Range(0, candidates.Length)].LevelId;
    }

    private void Save()
    {
        PlatformBridge.Service.SetString(DAILY_PUZZLE_KEY, JsonConvert.SerializeObject(_data));
        PlatformBridge.Service.Save();
    }

    private static string ToKey(DateTime date) => date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);
}
