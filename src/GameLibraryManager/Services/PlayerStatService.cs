using GameLibraryManager.Domain;
using GameLibraryManager.Exceptions;
using GameLibraryManager.Repositories;
using GameLibraryManager.Utilities;

namespace GameLibraryManager.Services;

public class PlayerStatService
{
    private readonly IRepository<PlayerStat> _repo;
    private readonly IRepository<Player> _players;
    private readonly IRepository<Game> _games;

    public PlayerStatService(
        IRepository<PlayerStat> repo,
        IRepository<Player> players,
        IRepository<Game> games)
    {
        _repo = repo;
        _players = players;
        _games = games;
    }

    public PlayerStat Record(Guid playerId, Guid gameId, double hours, int score)
    {
        if (_players.GetById(playerId) is null)
            throw new EntityNotFoundException("Player", playerId);
        if (_games.GetById(gameId) is null)
            throw new EntityNotFoundException("Game", gameId);
        if (hours <= 0)
            throw new ValidationException("Hours must be positive.");
        if (score < 0)
            throw new ValidationException("Score cannot be negative.");

        var stat = new PlayerStat
        {
            PlayerId = playerId,
            GameId = gameId,
            HoursPlayed = hours,
            Score = score,
            PlayedAt = DateTime.UtcNow
        };
        _repo.Add(stat);
        AppLogger.Instance.Log($"Session recorded for player {playerId}");
        return stat;
    }

    public IReadOnlyList<PlayerStat> GetAll() => _repo.GetAll();

    public IEnumerable<PlayerStat> GetByPlayer(Guid playerId) =>
        _repo.GetAll().Where(s => s.PlayerId == playerId);

    public IEnumerable<PlayerStat> GetByGame(Guid gameId) =>
        _repo.GetAll().Where(s => s.GameId == gameId);
}
