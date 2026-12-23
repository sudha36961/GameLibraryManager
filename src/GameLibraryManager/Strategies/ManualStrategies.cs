using GameLibraryManager.Algorithms;
using GameLibraryManager.Domain;

namespace GameLibraryManager.Strategies;

/// <summary>
/// Manual bubble sort strategy for Games by Title (A-Z).
/// Uses ManualAlgorithms.BubbleSortGamesByTitle instead of LINQ OrderBy.
/// </summary>
public class GameTitleBubbleSortStrategy : ISortStrategy<Game>
{
    public IEnumerable<Game> Sort(IEnumerable<Game> items) =>
        ManualAlgorithms.BubbleSortGamesByTitle(items);
}

/// <summary>
/// Manual bubble sort strategy for Players by Name (A-Z).
/// </summary>
public class PlayerNameBubbleSortStrategy : ISortStrategy<Player>
{
    public IEnumerable<Player> Sort(IEnumerable<Player> items) =>
        ManualAlgorithms.BubbleSortPlayersByName(items);
}

/// <summary>
/// Manual linear search strategy for Games by Title.
/// </summary>
public class GameTitleLinearSearchStrategy : ISearchStrategy<Game>
{
    public IEnumerable<Game> Search(IEnumerable<Game> items, string query) =>
        ManualAlgorithms.LinearSearchGamesByTitle(items, query);
}

/// <summary>
/// Manual linear search strategy for Players by Id (query must be numeric).
/// </summary>
public class PlayerIdLinearSearchStrategy : ISearchStrategy<Player>
{
    public IEnumerable<Player> Search(IEnumerable<Player> items, string query)
    {
        if (!int.TryParse(query, out var id))
            throw new Exceptions.ValidationException("Player id must be numeric.");
        var p = ManualAlgorithms.LinearSearchPlayerById(items, id);
        return p is null ? Enumerable.Empty<Player>() : new[] { p };
    }
}
