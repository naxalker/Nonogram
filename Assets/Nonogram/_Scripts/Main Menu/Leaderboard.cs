using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using YG;
using YG.Utils.LB;

public class Leaderboard : MonoBehaviour
{
#if UNITY_EDITOR
    private const string LEADERBOARD_NAME = "test";
#else
    private const string LEADERBOARD_NAME = "levelsCompleted";
#endif
    private const int DIAMOND_ENTRIES = 3;
    private const int AROUND_ENTRIES = 1;
    private const float GOLD_THRESHOLD_PERCENTAGE = 0.15f;
    private const float SILVER_THRESHOLD_PERCENTAGE = 0.35f;
    private const int MIN_SCORE = 10;
    private const int MAX_ENTRIES = 6;

    [SerializeField] private PlayerEntry _playerEntryPrefab;
    [SerializeField] private Sprite _diamodCrownSprite;
    [SerializeField] private Sprite _goldCrownSprite;
    [SerializeField] private Sprite _silverCrownSprite;
    [SerializeField] private Sprite _bronzeCrownSprite;

    private void Awake()
    {
        YG2.onGetLeaderboard += GetLeaderboardHandler;
    }

    private void OnDestroy()
    {
        YG2.onGetLeaderboard -= GetLeaderboardHandler;
    }

    private void Start()
    {
        YG2.GetLeaderboard(LEADERBOARD_NAME, DIAMOND_ENTRIES, AROUND_ENTRIES);
    }

    private void GetLeaderboardHandler(LBData data)
    {
        for (int i = 0; i < data.players.Length && i < MAX_ENTRIES; i++)
        {
            LBPlayerData player = data.players[i];

            PlayerEntry entry = Instantiate(_playerEntryPrefab, transform);

            Sprite rankSprite =
                GetRankSprite(player.rank, player.score, data.players.Length);

            entry.Setup(
                player.rank,
                rankSprite,
                player.name,
                player.score,
                data.currentPlayer != null && data.currentPlayer.rank == player.rank
            );

            StartCoroutine(LoadPlayerPhoto(player.photo, entry));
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
