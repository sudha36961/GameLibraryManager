using GameLibraryManager.Domain;

namespace GameLibraryManager.Strategies;

public class GameTitleSearch : ISearchStrategy<Game>
{
    public IEnumerable<Game> Search(IEnumerable<Game> items, string query) =>
        items.Where(g => g.Title.Contains(query, StringComparison.OrdinalIgnoreCase));
}

public class GameGenreSearch : ISearchStrategy<Game>
{
    public IEnumerable<Game> Search(IEnumerable<Game> items, string query) =>
        items.Where(g => g.Genre.Equals(query, StringComparison.OrdinalIgnoreCase));
}

public class PlayerNameSearch : ISearchStrategy<Player>
{
    public IEnumerable<Player> Search(IEnumerable<Player> items, string query) =>
        items.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));
}

public class PlayerMinLevelSearch : ISearchStrategy<Player>
{
    public IEnumerable<Player> Search(IEnumerable<Player> items, string query)
    {
        if (!int.TryParse(query, out var level))
            throw new Exceptions.ValidationException("Level must be numeric.");
        return items.Where(p => p.Level >= level);
    }
}

public class GameTitleAscSort : ISortStrategy<Game>
{
    public IEnumerable<Game> Sort(IEnumerable<Game> items) =>
        items.OrderBy(g => g.Title, StringComparer.OrdinalIgnoreCase);
}

public class GameRatingDescSort : ISortStrategy<Game>
{
    public IEnumerable<Game> Sort(IEnumerable<Game> items) =>
        items.OrderByDescending(g => g.Rating);
}

public class PlayerNameAscSort : ISortStrategy<Player>
{
    public IEnumerable<Player> Sort(IEnumerable<Player> items) =>
        items.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase);
}

public class PlayerLevelDescSort : ISortStrategy<Player>
{
    public IEnumerable<Player> Sort(IEnumerable<Player> items) =>
        items.OrderByDescending(p => p.Level);
}
