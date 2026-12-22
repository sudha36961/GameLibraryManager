namespace GameLibraryManager.Domain;

public class PlayerStat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PlayerId { get; set; }
    public Guid GameId { get; set; }
    public double HoursPlayed { get; set; }
    public int Score { get; set; }
    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public override string ToString() =>
        $"[{PlayedAt:yyyy-MM-dd}] Player {PlayerId:N} \u2192 Game {GameId:N} | " +
        $"{HoursPlayed:F1}h | Score {Score}";
}
