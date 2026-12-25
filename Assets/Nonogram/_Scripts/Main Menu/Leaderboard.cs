using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

public class Leaderboard : MonoBehaviour
{
#if UNITY_EDITOR
    private const string LEADERBOARD_NAME = "test";
#else
    private const string LEADERBOARD_NAME = "levelsCompleted";
#endif
    private const int DIAMOND_ENTRIES = 3;
    private const float GOLD_THRESHOLD_PERCENTAGE = 0.15f;
    private const float SILVER_THRESHOLD_PERCENTAGE = 0.35f;
    private const int MIN_SCORE = 10;
    private const int MAX_ENTRIES = 6;
    private const float STATISTICS_OFFSET = 500f;

    [SerializeField] private GameObject _label;
    [SerializeField] private RectTransform _statistics;
    [SerializeField] private PlayerEntry _playerEntryPrefab;
    [SerializeField] private Sprite _diamodCrownSprite;
    [SerializeField] private Sprite _goldCrownSprite;
    [SerializeField] private Sprite _silverCrownSprite;
    [SerializeField] private Sprite _bronzeCrownSprite;

    private DiContainer _container;

    [Inject]
    private void Construct(DiContainer container)
    {
        _container = container;
    }

    private void Start()
    {
        if (!PlatformBridge.Service.IsLeaderboardSupported)
        {
            Hide();
            return;
        }

        PlatformBridge.Service.GetLeaderboardEntries(LEADERBOARD_NAME, GetLeaderboardHandler);
    }

    // The statistics take the middle of the screen instead.
    private void Hide()
    {
        _label.SetActive(false);
        gameObject.SetActive(false);
        _statistics.anchoredPosition += Vector2.up * STATISTICS_OFFSET;
    }

    private void GetLeaderboardHandler(List<LeaderboardEntry> players)
    {
        // The menu may have been unloaded before the leaderboard arrived.
        if (this == null)
            return;

        for (int i = 0; i < players.Count && i < MAX_ENTRIES; i++)
        {
            LeaderboardEntry player = players[i];

            // Through the container, so the entry's themed colors get injected.
            PlayerEntry entry = _container.InstantiatePrefabForComponent<PlayerEntry>(_playerEntryPrefab, transform);

            Sprite rankSprite =
                GetRankSprite(player.Rank, player.Score, players.Count);

            entry.Setup(
                player.Rank,
                rankSprite,
                player.Name,
                player.Score,
                player.IsCurrentPlayer
            );

            StartCoroutine(LoadPlayerPhoto(player.PhotoUrl, entry));
        }
    }

    private Sprite GetRankSprite(int rank, int score, int totalPlayers)
    {
        if (score <= MIN_SCORE) return _bronzeCrownSprite;

        if (rank <= DIAMOND_ENTRIES) return _diamodCrownSprite;

        int remainingPlayers = totalPlayers - DIAMOND_ENTRIES;

        int goldThreshold =
            DIAMOND_ENTRIES +
            Mathf.CeilToInt(remainingPlayers * GOLD_THRESHOLD_PERCENTAGE);

        int silverThreshold =
            goldThreshold +
            Mathf.CeilToInt(remainingPlayers * SILVER_THRESHOLD_PERCENTAGE);

        if (rank <= goldThreshold) return _goldCrownSprite;
        if (rank <= silverThreshold) return _silverCrownSprite;
        return _bronzeCrownSprite;
    }

    private IEnumerator LoadPlayerPhoto(string photoUrl, PlayerEntry entry)
    {
        if (!string.IsNullOrEmpty(photoUrl))
        {
            using UnityWebRequest www = UnityWebRequestTexture.GetTexture(photoUrl);
            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                Texture2D texture = ((DownloadHandlerTexture)www.downloadHandler).texture;
                Sprite playerPhoto = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
                entry.SetPlayerPhoto(playerPhoto);
            }
        }
    }
}
