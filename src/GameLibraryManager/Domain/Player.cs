namespace GameLibraryManager.Domain;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public int Level { get; set; } = 1;

    public override string ToString() =>
        $"{Id} {Name} <{Email}> (Level {Level}) since {JoinedAt:yyyy-MM-dd}";
}
