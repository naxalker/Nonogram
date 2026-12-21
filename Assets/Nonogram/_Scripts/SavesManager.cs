using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using Zenject;

public interface IReadOnlyGameData
{
    IReadOnlyDictionary<int, LevelData> LevelsData { get; }
    int LastPlayedLevelId { get; }
}

public interface IReadOnlyLevelData
{
    int LevelId { get; }
    bool IsCompleted { get; }
    bool NoMistakes { get; }
    float Progress { get; }
    CellType[,] CellStates { get; }
    int Attempts { get; }
    float ElapsedTime { get; }
}

[Serializable]
public class GameData : IReadOnlyGameData
{
    public Dictionary<int, LevelData> LevelsData;
    public int LastPlayedLevelId;

    public GameData()
    {
        LevelsData = new Dictionary<int, LevelData>();
        LastPlayedLevelId = 0;
    }

    [JsonIgnore]
    IReadOnlyDictionary<int, LevelData> IReadOnlyGameData.LevelsData => LevelsData;

    [JsonIgnore]
    int IReadOnlyGameData.LastPlayedLevelId => LastPlayedLevelId;
}

[Serializable]
public class LevelData : IReadOnlyLevelData
{
    public int LevelId;
    public bool IsCompleted;
    public bool NoMistakes;
    public float Progress;
    public CellType[,] CellStates;
    public int Attempts;
    public float ElapsedTime;
    public int Stars; // best result: attempts left when the level was solved

    public LevelData(int levelId,
                     bool isCompleted = false,
                     bool noMistakes = false,
                     float progress = 0f,
                     CellType[,] cellStates = null,
                     int attempts = 0,
                     float elapsedTime = 0f,
                     int stars = 0)
    {
        LevelId = levelId;
        IsCompleted = isCompleted;
        NoMistakes = noMistakes;
        Progress = progress;
        CellStates = cellStates;
        Attempts = attempts;
        ElapsedTime = elapsedTime;
        Stars = stars;
    }

    [JsonIgnore]
    int IReadOnlyLevelData.LevelId => LevelId;

    [JsonIgnore]
    bool IReadOnlyLevelData.IsCompleted => IsCompleted;

    [JsonIgnore]
    bool IReadOnlyLevelData.NoMistakes => NoMistakes;

    [JsonIgnore]
    float IReadOnlyLevelData.Progress => Progress;

    [JsonIgnore]
    CellType[,] IReadOnlyLevelData.CellStates => CellStates;

    [JsonIgnore]
    int IReadOnlyLevelData.Attempts => Attempts;

    [JsonIgnore]
    float IReadOnlyLevelData.ElapsedTime => ElapsedTime;
}

public class SavesManager : IResettable, IInitializable, IDisposable
{
    public const string GAME_DATA_KEY = "gameData";

    private GameData _gameData;

    private readonly LevelConfig[] _levelConfigs;
    private readonly SignalBus _signalBus;

    public SavesManager(LevelConfig[] levelConfigs, SignalBus signalBus)
    {
        _levelConfigs = levelConfigs;
        _signalBus = signalBus;

        LoadGameData();
    }

    public IReadOnlyDictionary<int, LevelData> LevelsData => _gameData.LevelsData;
    public IReadOnlyLevelData LastPlayedLevel =>
        _gameData.LevelsData.TryGetValue(_gameData.LastPlayedLevelId, out LevelData levelData) ? levelData : null;

    public void Initialize()
    {
        _signalBus.Subscribe<ProgressResetSignal>(ResetProgress);
    }

    public void Dispose()
    {
        _signalBus.Unsubscribe<ProgressResetSignal>(ResetProgress);
    }

    public void SaveLevelProgress(
        int levelId,
        bool isCompleted,
        float progress,
        CellType[,] cellStates,
        int attempts,
        float time,
        bool isDailyPuzzle)
    {
        // The daily puzzle can be any level, it must not move the player's place in the level order.
        if (!isDailyPuzzle)
            _gameData.LastPlayedLevelId = levelId;

        LevelData levelData = new LevelData(
            levelId,
            isCompleted || _gameData.LevelsData[levelId].IsCompleted,
            (isCompleted && attempts == 3) || _gameData.LevelsData[levelId].NoMistakes,
            progress,
            cellStates,
            attempts,
            time,
            Mathf.Max(_gameData.LevelsData[levelId].Stars, isCompleted ? attempts : 0)
        );

        _gameData.LevelsData[levelId] = levelData;

        SaveGameDataInternal();
    }

    public void ResetProgress()
    {
        PlatformBridge.Service.DeleteKey(GAME_DATA_KEY);
        LoadGameData();
        PlatformBridge.Service.Save();
    }

    private void LoadGameData()
    {
        string json = PlatformBridge.Service.GetString(GAME_DATA_KEY, "{}");

        try
        {
            _gameData = JsonConvert.DeserializeObject<GameData>(json);
        }
        catch
        {
            _gameData = null;
        }

        if (_gameData == null)
        {
            _gameData = new GameData();
        }

        for (int i = 0; i < _levelConfigs.Length; i++)
        {
            if (!_gameData.LevelsData.ContainsKey(_levelConfigs[i].LevelId))
            {
                _gameData.LevelsData[_levelConfigs[i].LevelId] =
                    new LevelData(_levelConfigs[i].LevelId);
            }
        }

        // Levels solved before stars were added.
        foreach (LevelData level in _gameData.LevelsData.Values)
        {
            if (level.IsCompleted && level.Stars == 0)
                level.Stars = Mathf.Clamp(level.Attempts, 1, AttemptsManager.MAX_ATTEMPTS);
        }
    }

    private void SaveGameDataInternal()
    {
        string json =
            JsonConvert.SerializeObject(_gameData);

#if UNITY_EDITOR
        Debug.Log($"Saving game data: {json}");
#endif
        PlatformBridge.Service.SetString(GAME_DATA_KEY, json);
        PlatformBridge.Service.Save();
    }
}
