#if PLAYGAMA
using Playgama;
using Playgama.Modules.Advertisement;
using Playgama.Modules.Leaderboards;
using Playgama.Modules.Platform;
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlaygamaService : IPlatformService
{
    // All saves are kept in one storage key, so they are loaded once on start and the game reads them synchronously.
    private const string SAVES_KEY = "saves";
    private const string MISSING_LAST_NAME = " undefined";

    private Dictionary<string, string> _saves = new();
    private bool _isSaveInProgress;
    private bool _isSavePending;

    private float _lastInterstitialTime;
    private Action _onRewarded;
    private EventSystem _pausedEventSystem;

    // Bridge silently ignores interstitials shown before its minimum delay has passed.
    public bool IsInterstitialReady =>
        Bridge.advertisement.isInterstitialSupported
        && Time.realtimeSinceStartup - _lastInterstitialTime >= Bridge.advertisement.minimumDelayBetweenInterstitial;

    public bool IsRewardedSupported => Bridge.advertisement.isRewardedSupported;

    // Only in-game leaderboards return entries, the others are shown by the platform itself.
    public bool IsLeaderboardSupported => Bridge.leaderboards.type == LeaderboardType.InGame;

    public void Initialize(Action onInitialized)
    {
        _lastInterstitialTime = Time.realtimeSinceStartup;

        Bridge.advertisement.interstitialStateChanged += InterstitialStateChangedHandler;
        Bridge.advertisement.rewardedStateChanged += RewardedStateChangedHandler;
        Bridge.platform.audioStateChanged += AudioStateChangedHandler;
        Bridge.platform.pauseStateChanged += PauseStateChangedHandler;

        AudioStateChangedHandler(Bridge.platform.isAudioEnabled);

        Bridge.storage.Get(SAVES_KEY, (success, json) =>
        {
            if (success && !string.IsNullOrEmpty(json))
                _saves = JsonUtility.FromJson<PlaygamaSaves>(json).ToDictionary();

            onInitialized?.Invoke();
        });
    }

    public void GameReady() => Bridge.platform.SendMessage(PlatformMessage.GameReady);

    public void TutorialStepStarted(int step)
        => Bridge.analytics.Send("tutorial_step", new Dictionary<string, object> { { "step", step } });

    public void LevelStarted(int levelId) => Bridge.platform.SendMessage(PlatformMessage.LevelStarted, GetLevelOptions(levelId));

    public void LevelPaused() => Bridge.platform.SendMessage(PlatformMessage.LevelPaused);

    public void LevelResumed() => Bridge.platform.SendMessage(PlatformMessage.LevelResumed);

    public void LevelCompleted(int levelId) => Bridge.platform.SendMessage(PlatformMessage.LevelCompleted, GetLevelOptions(levelId));

    public void LevelFailed(int levelId) => Bridge.platform.SendMessage(PlatformMessage.LevelFailed, GetLevelOptions(levelId));

    private static Dictionary<string, object> GetLevelOptions(int levelId)
        => new() { { "level", levelId.ToString(CultureInfo.InvariantCulture) } };

    public void ShowInterstitial() => Bridge.advertisement.ShowInterstitial();

    // Failures are reported by Bridge itself (useBuiltInErrorPopup in playgama-bridge-config.json).
    public void ShowRewarded(string placement, Action onRewarded)
    {
        _onRewarded = onRewarded;
        Bridge.advertisement.ShowRewarded(placement);
    }

    public string GetLanguage() => Bridge.platform.language;

    // Playgama puts "undefined" in place of an empty last name.
    public string GetPlayerName()
    {
        if (!Bridge.player.isAuthorized || string.IsNullOrEmpty(Bridge.player.name))
            return null;

        return Bridge.player.name.Replace(MISSING_LAST_NAME, "");
    }

    public void SetLeaderboardScore(string leaderboardId, int score)
    {
        if (Bridge.leaderboards.type != LeaderboardType.NotAvailable)
            Bridge.leaderboards.SetScore(leaderboardId, score);
    }

    public void GetLeaderboardEntries(string leaderboardId, Action<List<LeaderboardEntry>> onComplete)
    {
        if (Bridge.leaderboards.type != LeaderboardType.InGame)
        {
            onComplete?.Invoke(new List<LeaderboardEntry>());
            return;
        }

        Bridge.leaderboards.GetEntries(leaderboardId, (success, data) =>
        {
            var entries = new List<LeaderboardEntry>();

            if (success)
            {
                string playerId = Bridge.player.id;

                foreach (Dictionary<string, string> entry in data)
                {
                    // Bridge's JSON parser turns a missing value into the "null" string.
                    string name = entry["name"] is "null" or "" ? null : entry["name"];
                    string photo = entry["photo"] != "null" ? entry["photo"] : null;

                    entries.Add(new LeaderboardEntry(
                        ParseInt(entry["rank"]),
                        name,
                        ParseInt(entry["score"]),
                        photo,
                        playerId != null && entry["id"] == playerId));
                }
            }

            onComplete?.Invoke(entries);
        });
    }

    public bool HasKey(string key) => _saves.ContainsKey(key);

    public string GetString(string key, string defaultValue) => _saves.TryGetValue(key, out string value) ? value : defaultValue;

    public int GetInt(string key, int defaultValue) => _saves.TryGetValue(key, out string value) ? ParseInt(value) : defaultValue;

    public void SetString(string key, string value) => _saves[key] = value;

    public void SetInt(string key, int value) => _saves[key] = value.ToString(CultureInfo.InvariantCulture);

    public void DeleteKey(string key) => _saves.Remove(key);

    // Bridge.storage ignores a new value while a save of the same key is in progress, so the latest saves are resent afterwards.
    public void Save()
    {
        // Bridge is already destroyed when the application is quitting.
        if (Bridge.instance == null)
            return;

        if (_isSaveInProgress)
        {
            _isSavePending = true;
            return;
        }

        _isSaveInProgress = true;

        Bridge.storage.Set(SAVES_KEY, JsonUtility.ToJson(PlaygamaSaves.FromDictionary(_saves)), _ =>
        {
            _isSaveInProgress = false;

            if (_isSavePending)
            {
                _isSavePending = false;
                Save();
            }
        });
    }

    private static int ParseInt(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    private void InterstitialStateChangedHandler(InterstitialState state)
    {
        if (state == InterstitialState.Closed || state == InterstitialState.Failed)
            _lastInterstitialTime = Time.realtimeSinceStartup;
    }

    private void RewardedStateChangedHandler(RewardedState state)
    {
        if (state == RewardedState.Rewarded)
        {
            _onRewarded?.Invoke();
            _onRewarded = null;
        }
    }

    private void AudioStateChangedHandler(bool isEnabled)
    {
        AudioListener.pause = !isEnabled;
    }

    private void PauseStateChangedHandler(bool isPaused)
    {
        if (isPaused)
        {
            Time.timeScale = 0;

            // EventSystem.current becomes null once the EventSystem is disabled, so keep the reference to re-enable it.
            if (EventSystem.current != null)
            {
                _pausedEventSystem = EventSystem.current;
                _pausedEventSystem.enabled = false;
            }
        }
        else
        {
            Time.timeScale = 1;

            if (_pausedEventSystem != null)
            {
                _pausedEventSystem.enabled = true;
                _pausedEventSystem = null;
            }
        }
    }
}
#endif
