#if PLUGIN_YG_2
using System;
using System.Collections.Generic;
using YG;
using YG.Utils.LB;
using PlayerPrefs = RedefineYG.PlayerPrefs;
#if CrazyGamesPlatform_yg
using CrazyGames;
#endif

public class PluginYourGamesService : IPlatformService
{
    private const int LEADERBOARD_TOP_ENTRIES = 6;
    private const int LEADERBOARD_AROUND_ENTRIES = 1;
    private const string UNAUTHORIZED_PLAYER_NAME = "unauthorized";
    private const string ANONYMOUS_PLAYER_NAME = "anonymous";
    private const string DEFAULT_AVATAR_PATH = "/avatar/0/";

    public bool IsInterstitialReady => YG2.isTimerAdvCompleted;

#if CrazyGamesPlatform_yg
    // CrazyGames keeps ads off during Basic Launch, so the buttons would do nothing. Set to true for Full Launch.
    public bool IsRewardedSupported => false;
#else
    public bool IsRewardedSupported => true;
#endif

    // The plugin has leaderboards only for Yandex Games.
#if YandexGamesPlatform_yg
    public bool IsLeaderboardSupported => true;
#else
    public bool IsLeaderboardSupported => false;
#endif

    // Saves and environment data are available only after the platform SDK has initialized.
    public void Initialize(Action onInitialized)
    {
        if (YG2.isSDKEnabled)
        {
            onInitialized?.Invoke();
            return;
        }

        void SDKDataReceivedHandler()
        {
            YG2.onGetSDKData -= SDKDataReceivedHandler;
            onInitialized?.Invoke();
        }

        YG2.onGetSDKData += SDKDataReceivedHandler;
    }

    public void GameReady() => YG2.GameReadyAPI();

    public void TutorialStepStarted(int step) { }

    // The plugin only distinguishes active gameplay from everything else.
    public void LevelStarted(int levelId) => YG2.GameplayStart();

    public void LevelPaused() => YG2.GameplayStop();

    public void LevelResumed() => YG2.GameplayStart();

    public void LevelCompleted(int levelId) => YG2.GameplayStop();

    public void LevelFailed(int levelId) => YG2.GameplayStop();

    public void ShowInterstitial() => YG2.InterstitialAdvShow();

    public void ShowRewarded(string placement, Action onRewarded)
    {
#if GameMonetizePlatform_yg
        // GameMonetize has no rewarded ads, so an interstitial is shown instead.
        YG2.InterstitialAdvShow();
        onRewarded?.Invoke();
#else
        YG2.RewardedAdvShow(placement, onRewarded);
#endif
    }

#if CrazyGamesPlatform_yg
    // The plugin reports the country code instead of the language.
    public string GetLanguage() => CrazySDK.IsAvailable ? CrazySDK.User.SystemInfo.locale : null;
#else
    public string GetLanguage() => YG2.envir.language;
#endif

    public string GetPlayerName() => GetVisibleName(YG2.player.name);

    // The name is empty when the player has not allowed the game to see it.
    private static string GetVisibleName(string name)
        => string.IsNullOrEmpty(name) || name == UNAUTHORIZED_PLAYER_NAME || name == ANONYMOUS_PLAYER_NAME ? null : name;

    public void SetLeaderboardScore(string leaderboardId, int score) => YG2.SetLeaderboard(leaderboardId, score);

    public void GetLeaderboardEntries(string leaderboardId, Action<List<LeaderboardEntry>> onComplete)
    {
        void LeaderboardReceivedHandler(LBData data)
        {
            if (data.technoName != leaderboardId)
                return;

            YG2.onGetLeaderboard -= LeaderboardReceivedHandler;

            var entries = new List<LeaderboardEntry>(data.players.Length);
            foreach (LBPlayerData player in data.players)
            {
                string photo = player.photo.Contains(DEFAULT_AVATAR_PATH) ? null : player.photo;
                bool isCurrentPlayer = player.uniqueID == YG2.player.id;
                entries.Add(new LeaderboardEntry(player.rank, GetVisibleName(player.name), player.score, photo, isCurrentPlayer));
            }

            onComplete?.Invoke(entries);
        }

        YG2.onGetLeaderboard += LeaderboardReceivedHandler;
        YG2.GetLeaderboard(leaderboardId, LEADERBOARD_TOP_ENTRIES, LEADERBOARD_AROUND_ENTRIES);
    }

    public bool HasKey(string key) => PlayerPrefs.HasKey(key);

    public string GetString(string key, string defaultValue) => PlayerPrefs.GetString(key, defaultValue);

    public int GetInt(string key, int defaultValue) => PlayerPrefs.GetInt(key, defaultValue);

    public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

    public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);

    public void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);

    public void Save() => PlayerPrefs.Save();
}
#endif
