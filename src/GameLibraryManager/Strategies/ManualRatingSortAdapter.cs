using GameLibraryManager.Algorithms;
using GameLibraryManager.Domain;

namespace GameLibraryManager.Strategies;

public class ManualRatingBubbleSortAdapter : ISortStrategy<Game>
{
    public IEnumerable<Game> Sort(IEnumerable<Game> items) =>
        ManualAlgorithms.BubbleSortGamesByRatingDesc(items);
}
