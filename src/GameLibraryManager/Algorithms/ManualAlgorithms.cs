using GameLibraryManager.Domain;

namespace GameLibraryManager.Algorithms;

/// <summary>
/// Manual sorting and searching algorithms (no LINQ) for the assignment's
/// "basic manual implementation + built-in comparison" requirement.
/// </summary>
public static class ManualAlgorithms
{
    // ---------- BUBBLE SORT: Games by Title (A-Z) ----------
    public static List<Game> BubbleSortGamesByTitle(IEnumerable<Game> source)
    {
        var list = source.ToList();
        int n = list.Count;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (string.Compare(list[j].Title, list[j + 1].Title,
                        StringComparison.OrdinalIgnoreCase) > 0)
                {
                    (list[j], list[j + 1]) = (list[j + 1], list[j]);
                    swapped = true;
                }
            }
            if (!swapped) break; // early exit if already sorted
        }
        return list;
    }

    // ---------- BUBBLE SORT: Players by Name (A-Z) ----------
    public static List<Player> BubbleSortPlayersByName(IEnumerable<Player> source)
    {
        var list = source.ToList();
        int n = list.Count;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (string.Compare(list[j].Name, list[j + 1].Name,
                        StringComparison.OrdinalIgnoreCase) > 0)
                {
                    (list[j], list[j + 1]) = (list[j + 1], list[j]);
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
        return list;
    }

    // ---------- BUBBLE SORT: Games by Rating (desc) ----------
    public static List<Game> BubbleSortGamesByRatingDesc(IEnumerable<Game> source)
    {
        var list = source.ToList();
        int n = list.Count;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (list[j].Rating < list[j + 1].Rating)
                {
                    (list[j], list[j + 1]) = (list[j + 1], list[j]);
                }
            }
        }
        return list;
    }

    // ---------- LINEAR SEARCH: Games by Title (case-insensitive contains) ----------
    public static List<Game> LinearSearchGamesByTitle(
        IEnumerable<Game> source, string query)
    {
        var results = new List<Game>();
        if (string.IsNullOrWhiteSpace(query)) return results;

        foreach (var g in source)
        {
            if (g.Title.Contains(query, StringComparison.OrdinalIgnoreCase))
                results.Add(g);
        }
        return results;
    }

    // ---------- LINEAR SEARCH: Player by Id ----------
    public static Player? LinearSearchPlayerById(
        IEnumerable<Player> source, int id)
    {
        foreach (var p in source)
        {
            if (p.Id == id) return p;
        }
        return null;
    }

    // ---------- LINEAR SEARCH: Game by Id ----------
    public static Game? LinearSearchGameById(IEnumerable<Game> source, int id)
    {
        foreach (var g in source)
        {
            if (g.Id == id) return g;
        }
        return null;
    }
}
