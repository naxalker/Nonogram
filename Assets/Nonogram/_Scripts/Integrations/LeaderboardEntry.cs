public class LeaderboardEntry
{
    public LeaderboardEntry(int rank, string name, int score, string photoUrl, bool isCurrentPlayer)
    {
        Rank = rank;
        Name = name;
        Score = score;
        PhotoUrl = photoUrl;
        IsCurrentPlayer = isCurrentPlayer;
    }

    public int Rank { get; }
    public string Name { get; }
    public int Score { get; }
    public string PhotoUrl { get; }
    public bool IsCurrentPlayer { get; }
}
