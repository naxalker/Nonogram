#if UNITY_ANDROID
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using YG;
using YG.Insides;

// The game as an app: saves are kept on the device, ads come from Yandex Mobile Ads, there are no leaderboards.
public class MobileService : IPlatformService
{
    private const int TARGET_FRAME_RATE = 60;

    private bool _isInterstitialLoaded;

    // An ad that is not loaded in advance would appear in the middle of the next level.
    public bool IsInterstitialReady => _isInterstitialLoaded && YG2.isTimerAdvCompleted;
    public bool IsRewardedSupported => true;
    public bool IsLeaderboardSupported => false;

    public void Initialize(Action onInitialized)
    {
        // Mobile devices run at 30 frames per second by default.
        Application.targetFrameRate = TARGET_FRAME_RATE;

        InitializeAds();

        onInitialized?.Invoke();
    }

    public void GameReady() { }

    // A failed request is repeated on the next level.
    public void TutorialStepStarted(int step) { }

    public void LevelStarted(int levelId) => LoadAds();

    public void LevelPaused() { }

    public void LevelResumed() { }

    public void LevelCompleted(int levelId) { }

    public void LevelFailed(int levelId) { }

    public void ShowInterstitial() => YG2.InterstitialAdvShow();

    public void ShowRewarded(string placement, Action onRewarded) => YG2.RewardedAdvShow(placement, onRewarded);

    public string GetLanguage() => new LocaleIdentifier(Application.systemLanguage).Code;

    public string GetPlayerName() => null;

    public void SetLeaderboardScore(string leaderboardId, int score) { }

    public void GetLeaderboardEntries(string leaderboardId, Action<List<LeaderboardEntry>> onComplete)
        => onComplete?.Invoke(new List<LeaderboardEntry>());

    public bool HasKey(string key) => PlayerPrefs.HasKey(key);

    public string GetString(string key, string defaultValue) => PlayerPrefs.GetString(key, defaultValue);

    public int GetInt(string key, int defaultValue) => PlayerPrefs.GetInt(key, defaultValue);

    public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

    public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);

    public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);

    public void Save() => PlayerPrefs.Save();

    private void InitializeAds()
    {
        // Stores allow only non-personalized ads in games for children.
        YG2.optionalPlatform.SetAgeRestricted(true);
        YG2.optionalPlatform.SetUserConsent(false);

        YG2.optionalPlatform.onLoadedInterAdv += () => _isInterstitialLoaded = true;
        YG2.onCloseInterAdv += () => _isInterstitialLoaded = false;
        YG2.onErrorInterAdv += () => _isInterstitialLoaded = false;
        YG2.onCloseAnyAdv += LoadAds;

        // The first interstitial is shown no sooner than one interval after the launch.
        YGInsides.SetTimerInterAdv();
        LoadAds();
    }

    private void LoadAds()
    {
        YG2.optionalPlatform.LoadInterAdv();
        YG2.optionalPlatform.LoadRewardedAdv();
    }
}
#endif
