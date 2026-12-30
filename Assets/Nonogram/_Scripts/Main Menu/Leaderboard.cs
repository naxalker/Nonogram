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
    [Tooltip("From the first place down, the other places show a number")]
    [SerializeField] private Sprite[] _crownSprites = new Sprite[TOP_ENTRIES];

    private DiContainer _container;

    [Inject]
    private void Construct(DiContainer container)
    {
        _container = container;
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
        LeaveVisibleEntries(players);

        foreach (LeaderboardEntry player in players)
        {
            // Through the container, so the entry's themed colors get injected.
            PlayerEntry entry = _container.InstantiatePrefabForComponent<PlayerEntry>(_playerEntryPrefab, transform);

            entry.Setup(
                player.Rank,
                player.Rank <= _crownSprites.Length ? _crownSprites[player.Rank - 1] : null,
                player.Name,
                player.Score,
                player.IsCurrentPlayer
            );

            StartCoroutine(LoadPlayerPhoto(player.PhotoUrl, entry));
        }
    }

    // The best players, or only the top three and the neighbours of the current player if they are further down.
    private void LeaveVisibleEntries(List<LeaderboardEntry> players)
    {
        int extraEntries = players.Count - MAX_ENTRIES;
        if (extraEntries <= 0)
            return;

        bool isPlayerInTop = players.FindIndex(player => player.IsCurrentPlayer) < MAX_ENTRIES;
        players.RemoveRange(isPlayerInTop ? MAX_ENTRIES : TOP_ENTRIES, extraEntries);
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
