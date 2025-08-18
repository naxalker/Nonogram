using System;
using System.Linq;
using UnityEngine;
using Zenject;
using Newtonsoft.Json;
using PlayerPrefs = RedefineYG.PlayerPrefs;
using YG;

[Serializable]
public class StatisticsData
{
    public int AttemptsSpent;
    public float TotalTime;
    public float TimePlaying;
}

public class StatisticsManager :
    IInitializable, IDisposable, ITickable, IResettable
{
    private const string STATISTICS_KEY = "Statistics";
    private const string LEVELS_COMPLETED_KEY = "LevelsCompleted";

    public int CompletedLevels =>
        _savesManager.LevelsData.Values
            .Count(level => level.IsCompleted);

    public int NoMistakesLevels =>
        _savesManager.LevelsData.Values
            .Count(level => level.NoMistakes);

    public int AttemptsSpent { get; private set; }
    public float AverageTime =>
        _timePlaying / Mathf.Max(1, CompletedLevels);
    public float TotalTime { get; private set; }

    private float _timePlaying;
    private int _levelsCompletedMax;

    private readonly SavesManager _savesManager;
    private readonly SignalBus _signalBus;

    public StatisticsManager(
        SavesManager savesManager,
        SignalBus signalBus)
    {
        _savesManager = savesManager;
        _signalBus = signalBus;
    }

    public void Initialize()
    {
        LoadStatistics();
        _signalBus.Subscribe<LevelVictorySignal>(LevelCompletedHandler);
        _signalBus.Subscribe<AttemptSpentSignal>(AttemptSpentHandler);
        _signalBus.Subscribe<ProgressResetSignal>(ResetProgress);
    }

    public void Dispose()
    {
        SaveStatistics();
        _signalBus.Unsubscribe<LevelVictorySignal>(LevelCompletedHandler);
        _signalBus.Unsubscribe<AttemptSpentSignal>(AttemptSpentHandler);
        _signalBus.Unsubscribe<ProgressResetSignal>(ResetProgress);
    }

    public void Tick()
    {
        TotalTime += Time.deltaTime;
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(STATISTICS_KEY);
        PlayerPrefs.Save();

        AttemptsSpent = 0;
        TotalTime = 0f;
        _timePlaying = 0f;
    }

    private void LevelCompletedHandler(LevelVictorySignal signal)
    {
        _timePlaying += signal.ElapsedTime;

        if (_levelsCompletedMax < CompletedLevels)
        {
            _levelsCompletedMax = CompletedLevels;

            YG2.SetLeaderboard("levelsCompleted", _levelsCompletedMax);
        }

        SaveStatistics();
    }

    private void AttemptSpentHandler(AttemptSpentSignal signal)
    {
        AttemptsSpent++;
        SaveStatistics();
    }

    private void SaveStatistics()
    {
        StatisticsData data = new StatisticsData
        {
            AttemptsSpent = AttemptsSpent,
            TotalTime = TotalTime,
            TimePlaying = _timePlaying
        };

        PlayerPrefs.SetString(
            STATISTICS_KEY,
            JsonConvert.SerializeObject(data)
        );

        PlayerPrefs.SetInt(LEVELS_COMPLETED_KEY, _levelsCompletedMax);

        PlayerPrefs.Save();
    }

    private void LoadStatistics()
    {
        string json = PlayerPrefs.GetString(STATISTICS_KEY, "{}");
        StatisticsData data =
            JsonConvert.DeserializeObject<StatisticsData>(json);

        AttemptsSpent = data.AttemptsSpent;
        TotalTime = data.TotalTime;
        _timePlaying = data.TimePlaying;

        _levelsCompletedMax =
            PlayerPrefs.GetInt(LEVELS_COMPLETED_KEY, 0);
    }
}
