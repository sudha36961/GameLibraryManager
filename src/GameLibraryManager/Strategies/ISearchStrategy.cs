namespace GameLibraryManager.Strategies;

public interface ISearchStrategy<T>
{
    IEnumerable<T> Search(IEnumerable<T> items, string query);
}
