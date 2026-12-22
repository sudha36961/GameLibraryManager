using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Factories;
using GameLibraryManager.Repositories;
using GameLibraryManager.Strategies;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

public class GameService
{
    private readonly IRepository<Game> _repo;

    public GameService(IRepository<Game> repo) => _repo = repo;

    public Game Add(GameDto dto)
    {
        var game = EntityFactory.CreateGame(dto);
        EnsureUniqueTitle(game.Title);
        _repo.Add(game);
        AppLogger.Instance.Log($"Game added: {game.Title}");
        return game;
    }

    public Game Update(GameDto dto)
    {
        if (dto.Id is null)
            throw new ValidationException("Id is required for update.");
        var existing = _repo.GetById(dto.Id.Value)
                       ?? throw new EntityNotFoundException("Game", dto.Id.Value);
        var updated = EntityFactory.CreateGame(dto with { Id = existing.Id });
        EnsureUniqueTitle(updated.Title, excludeId: existing.Id);
        _repo.Update(updated);
        AppLogger.Instance.Log($"Game updated: {updated.Title}");
        return updated;
    }

    public void Delete(Guid id)
    {
        _repo.Delete(id);
        AppLogger.Instance.Log($"Game deleted: {id}");
    }

    public IReadOnlyList<Game> GetAll() => _repo.GetAll();

    public IEnumerable<Game> Search(string query, ISearchStrategy<Game> strategy) =>
        strategy.Search(_repo.GetAll(), query);

    public IEnumerable<Game> Sort(ISortStrategy<Game> strategy) =>
        strategy.Sort(_repo.GetAll());

    private void EnsureUniqueTitle(string title, Guid? excludeId = null)
    {
        var clash = _repo.GetAll().Any(g =>
            g.Title.Equals(title, StringComparison.OrdinalIgnoreCase) &&
            g.Id != excludeId);
        if (clash)
            throw new DuplicateEntityException("Game", title);
    }
}
