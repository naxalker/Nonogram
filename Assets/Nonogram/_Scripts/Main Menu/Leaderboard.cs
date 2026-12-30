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
    private const int TOP_ENTRIES = 3;
    private const int MAX_ENTRIES = 6;
    private const float STATISTICS_OFFSET = 500f;

    [SerializeField] private GameObject _label;
    [SerializeField] private RectTransform _statistics;
    [SerializeField] private PlayerEntry _playerEntryPrefab;
    [Tooltip("Shown in place of the players left out")]
    [SerializeField] private GameObject _separatorPrefab;
    [Tooltip("From the first place down, the other places show a number")]
    [SerializeField] private Sprite[] _crownSprites = new Sprite[TOP_ENTRIES];

    private DiContainer _container;
    private StatisticsManager _statisticsManager;

    [Inject]
    private void Construct(DiContainer container, StatisticsManager statisticsManager)
    {
        _container = container;
        _statisticsManager = statisticsManager;
    }

    private void Start()
    {
        SetVisible(false);

        if (PlatformBridge.Service.IsLeaderboardSupported)
            PlatformBridge.Service.GetLeaderboardEntries(LEADERBOARD_NAME, GetLeaderboardHandler);
    }

    // Until there is something to show, the statistics take the middle of the screen.
    private void SetVisible(bool isVisible)
    {
        _label.SetActive(isVisible);
        gameObject.SetActive(isVisible);
        _statistics.anchoredPosition += (isVisible ? Vector2.down : Vector2.up) * STATISTICS_OFFSET;
    }

    private void GetLeaderboardHandler(List<LeaderboardEntry> players)
    {
        // The menu may have been unloaded before the leaderboard arrived.
        if (this == null || players.Count == 0)
            return;

        SetVisible(true);

        int playerIndex = players.FindIndex(player => player.IsCurrentPlayer);

        if (playerIndex >= 0)
            ShowRankedPlayer(players, playerIndex);
        else
            ShowUnrankedPlayer(players);
    }

    // The top three, then the current player between the neighbours.
    private void ShowRankedPlayer(List<LeaderboardEntry> players, int playerIndex)
    {
        int neighbours = MAX_ENTRIES - TOP_ENTRIES;
        int firstNeighbour = Mathf.Clamp(playerIndex - 1, TOP_ENTRIES, Mathf.Max(TOP_ENTRIES, players.Count - neighbours));

        AddEntries(players, 0, TOP_ENTRIES);

        if (firstNeighbour > TOP_ENTRIES)
            AddSeparator();

        AddEntries(players, firstNeighbour, neighbours);

        if (firstNeighbour + neighbours < players.Count)
            AddSeparator();
    }

    // Platforms return only a part of the list and do not rank guests, so the player's place may be unknown.
    private void ShowUnrankedPlayer(List<LeaderboardEntry> players)
    {
        AddEntries(players, 0, MAX_ENTRIES - 1);

        if (players.Count >= MAX_ENTRIES)
            AddSeparator();

        AddEntry(new LeaderboardEntry(0, null, _statisticsManager.CompletedLevels, null, true));
    }

    private void AddEntries(List<LeaderboardEntry> players, int start, int count)
    {
        for (int i = start; i < Mathf.Min(start + count, players.Count); i++)
            AddEntry(players[i]);
    }

    private void AddEntry(LeaderboardEntry player)
    {
        // Through the container, so the entry's themed colors get injected.
        PlayerEntry entry = _container.InstantiatePrefabForComponent<PlayerEntry>(_playerEntryPrefab, transform);

        entry.Setup(
            player.Rank,
            player.Rank > 0 && player.Rank <= _crownSprites.Length ? _crownSprites[player.Rank - 1] : null,
            player.IsCurrentPlayer ? PlatformBridge.Service.GetPlayerName() : player.Name,
            player.Score,
            player.IsCurrentPlayer
        );

        StartCoroutine(LoadPlayerPhoto(player.PhotoUrl, entry));
    }

    private void AddSeparator()
        => _container.InstantiatePrefab(_separatorPrefab, transform);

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
