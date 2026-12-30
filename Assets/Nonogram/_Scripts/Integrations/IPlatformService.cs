using System;
using System.Collections.Generic;

public interface IPlatformService
{
    bool IsInterstitialReady { get; }
    bool IsRewardedSupported { get; }
    bool IsLeaderboardSupported { get; }

    void Initialize(Action onInitialized);
    void GameReady();
    void TutorialStepStarted(int step);
    void LevelStarted(int levelId);
    void LevelPaused();
    void LevelResumed();
    void LevelCompleted(int levelId);
    void LevelFailed(int levelId);
    void ShowInterstitial();
    void ShowRewarded(string placement, Action onRewarded);
    string GetLanguage();
    // Null for guests.
    string GetPlayerName();
    void SetLeaderboardScore(string leaderboardId, int score);
    void GetLeaderboardEntries(string leaderboardId, Action<List<LeaderboardEntry>> onComplete);

    bool HasKey(string key);
    string GetString(string key, string defaultValue);
    int GetInt(string key, int defaultValue);
    void SetString(string key, string value);
    void SetInt(string key, int value);
    void DeleteKey(string key);
    void Save();
}
