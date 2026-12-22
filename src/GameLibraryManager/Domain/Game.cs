namespace GameLibraryManager.Domain;

public class Game
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public string Developer { get; set; } = string.Empty;

    public override string ToString() =>
        $"{Id} {Title} ({ReleaseYear}) [{Genre}] ★{Rating:F1} by {Developer}";
}
