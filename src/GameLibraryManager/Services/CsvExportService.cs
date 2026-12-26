using System.Globalization;
using System.Text;
using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;

namespace GameLibraryManager.Services;

public class CsvExportService
{
    private readonly IRepository<Game> _games;
    private readonly IRepository<Player> _players;
    private readonly IRepository<PlayerStat> _stats;
    private readonly ReportService _reports;

    public CsvExportService(
        IRepository<Game> games,
        IRepository<Player> players,
        IRepository<PlayerStat> stats,
        ReportService reports)
    {
        _games = games;
        _players = players;
        _stats = stats;
        _reports = reports;
    }

    public List<string> ExportAll(string outputDir)
    {
        Directory.CreateDirectory(outputDir);
        var files = new List<string>();

        files.Add(ExportGames(Path.Combine(outputDir, "games.csv")));
        files.Add(ExportPlayers(Path.Combine(outputDir, "players.csv")));
        files.Add(ExportSessions(Path.Combine(outputDir, "sessions.csv")));
        files.Add(ExportTopPlayers(Path.Combine(outputDir, "top_players.csv")));
        files.Add(ExportTopScores(Path.Combine(outputDir, "top_scores.csv")));

        return files;
    }

    public string ExportGames(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Title,Genre,ReleaseYear,Rating,Developer");
        foreach (var g in _games.GetAll())
            sb.AppendLine($"{g.Id},{Escape(g.Title)},{Escape(g.Genre)},{g.ReleaseYear}," +
                          $"{g.Rating.ToString("F1", CultureInfo.InvariantCulture)},{Escape(g.Developer)}");
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    public string ExportPlayers(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,Name,Email,Level,JoinedAt");
        foreach (var p in _players.GetAll())
            sb.AppendLine($"{p.Id},{Escape(p.Name)},{Escape(p.Email)},{p.Level}," +
                          $"{p.JoinedAt:yyyy-MM-dd}");
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    public string ExportSessions(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,PlayerId,GameId,HoursPlayed,Score,PlayedAt");
        foreach (var s in _stats.GetAll())
            sb.AppendLine($"{s.Id},{s.PlayerId},{s.GameId}," +
                          $"{s.HoursPlayed.ToString("F1", CultureInfo.InvariantCulture)}," +
                          $"{s.Score},{s.PlayedAt:yyyy-MM-dd}");
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    public string ExportTopPlayers(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Rank,PlayerId,PlayerName,TotalHours,Sessions");
        var top = _reports.TopPlayersByHours(10);
        for (int i = 0; i < top.Count; i++)
        {
            var r = top[i];
            sb.AppendLine($"{i + 1},{r.PlayerId},{Escape(r.PlayerName)}," +
                          $"{r.TotalHours.ToString("F1", CultureInfo.InvariantCulture)},{r.Sessions}");
        }
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    public string ExportTopScores(string path)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Rank,PlayerId,PlayerName,GameId,GameTitle,Score,PlayedAt");
        var top = _reports.TopScores(10);
        for (int i = 0; i < top.Count; i++)
        {
            var r = top[i];
            sb.AppendLine($"{i + 1},{r.PlayerId},{Escape(r.PlayerName)},{r.GameId}," +
                          $"{Escape(r.GameTitle)},{r.Score},{r.PlayedAt:yyyy-MM-dd}");
        }
        File.WriteAllText(path, sb.ToString());
        return path;
    }

    private static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        return value;
    }
}
