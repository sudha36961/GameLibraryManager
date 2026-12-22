namespace GameLibraryManager.Strategies;

public interface ISortStrategy<T>
{
    IEnumerable<T> Sort(IEnumerable<T> items);
}
