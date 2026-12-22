namespace GameLibraryManager.Domain;

public class Player
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public int Level { get; set; } = 1;

    public override string ToString() =>
        $"{Name} <{Email}> (Level {Level}) since {JoinedAt:yyyy-MM-dd}";
}
