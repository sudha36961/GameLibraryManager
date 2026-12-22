namespace GameLibraryManager.Domain;

public class PlayerStat
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int GameId { get; set; }
    public double HoursPlayed { get; set; }
    public int Score { get; set; }
    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public override string ToString() =>
        $"{Id} [{PlayedAt:yyyy-MM-dd}] Player {PlayerId} → Game {GameId} | {HoursPlayed:F1}h | Score {Score}";
}
