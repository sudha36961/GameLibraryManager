using GameLibraryManager.Domain;
using GameLibraryManager.DTOs;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Factories;
using GameLibraryManager.Repositories;
using GameLibraryManager.Strategies;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

public class PlayerService
{
    private readonly IRepository<Player> _repo;

    public PlayerService(IRepository<Player> repo) => _repo = repo;

    public Player Add(PlayerDto dto)
    {
        var player = EntityFactory.CreatePlayer(dto);
        EnsureUniqueEmail(player.Email);
        _repo.Add(player);
        AppLogger.Instance.Log($"Player added: {player.Name}");
        return player;
    }

    public Player Update(PlayerDto dto)
    {
        if (dto.Id is null)
            throw new ValidationException("Id is required for update.");
        var existing = _repo.GetById(dto.Id.Value)
                       ?? throw new EntityNotFoundException("Player", dto.Id.Value);
        var updated = EntityFactory.CreatePlayer(dto with { Id = existing.Id });
        updated.JoinedAt = existing.JoinedAt;
        EnsureUniqueEmail(updated.Email, excludeId: existing.Id);
        _repo.Update(updated);
        AppLogger.Instance.Log($"Player updated: {updated.Name}");
        return updated;
    }

    public void Delete(Guid id)
    {
        _repo.Delete(id);
        AppLogger.Instance.Log($"Player deleted: {id}");
    }

    public IReadOnlyList<Player> GetAll() => _repo.GetAll();

    public IEnumerable<Player> Search(string query, ISearchStrategy<Player> strategy) =>
        strategy.Search(_repo.GetAll(), query);

    public IEnumerable<Player> Sort(ISortStrategy<Player> strategy) =>
        strategy.Sort(_repo.GetAll());

    private void EnsureUniqueEmail(string email, Guid? excludeId = null)
    {
        var clash = _repo.GetAll().Any(p =>
            p.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
            p.Id != excludeId);
        if (clash)
            throw new DuplicateEntityException("Player", email);
    }
}
