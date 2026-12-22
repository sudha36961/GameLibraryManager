namespace GameLibraryManager.Domain;

public class Game
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public string Developer { get; set; } = string.Empty;

    public override string ToString() =>
        $"{Title} ({ReleaseYear}) [{Genre}] \u2605{Rating:F1} by {Developer}";
}
