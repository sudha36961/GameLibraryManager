using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;

namespace GameLibraryManager.Services;

public record PlayerHours(int PlayerId, string PlayerName, double TotalHours, int Sessions);
public record TopScore(int PlayerId, string PlayerName, int GameId, string GameTitle, int Score, DateTime PlayedAt);

public class ReportService
{
    private readonly IRepository<Player> _players;
    private readonly IRepository<Game> _games;
    private readonly IRepository<PlayerStat> _stats;

    public ReportService(IRepository<Player> players, IRepository<Game> games, IRepository<PlayerStat> stats)
    {
        _players = players;
        _games = games;
        _stats = stats;
    }

    public List<PlayerHours> TopPlayersByHours(int topN = 3)
    {
        var stats = _stats.GetAll();
        var players = _players.GetAll();

        return stats
            .GroupBy(s => s.PlayerId)
            .Select(g =>
            {
                var p = players.FirstOrDefault(x => x.Id == g.Key);
                return new PlayerHours(
                    g.Key,
                    p?.Name ?? $"Player {g.Key}",
                    g.Sum(x => x.HoursPlayed),
                    g.Count());
            })
            .OrderByDescending(x => x.TotalHours)
            .Take(topN)
            .ToList();
    }

    public List<TopScore> TopScores(int topN = 3)
    {
        var stats = _stats.GetAll();
        var players = _players.GetAll();
        var games = _games.GetAll();

        return stats
            .OrderByDescending(s => s.Score)
            .Take(topN)
            .Select(s =>
            {
                var p = players.FirstOrDefault(x => x.Id == s.PlayerId);
                var g = games.FirstOrDefault(x => x.Id == s.GameId);
                return new TopScore(
                    s.PlayerId,
                    p?.Name ?? $"Player {s.PlayerId}",
                    s.GameId,
                    g?.Title ?? $"Game {s.GameId}",
                    s.Score,
                    s.PlayedAt);
            })
            .ToList();
    }

    public List<Game> TopGamesByRating(int topN = 3) =>
        _games.GetAll().OrderByDescending(g => g.Rating).Take(topN).ToList();
}
