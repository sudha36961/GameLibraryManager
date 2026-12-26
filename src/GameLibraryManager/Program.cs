using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using GameLibraryManager.UI;

var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
var gamesRepo = new JsonRepository<Game>(Path.Combine(dataDir, "games.json"));
var playersRepo = new JsonRepository<Player>(Path.Combine(dataDir, "players.json"));
var statsRepo = new JsonRepository<PlayerStat>(Path.Combine(dataDir, "playerstats.json"));

var gameService = new GameService(gamesRepo);
var playerService = new PlayerService(playersRepo);
var statService = new PlayerStatService(statsRepo, playersRepo, gamesRepo);
var reportService = new ReportService(playersRepo, gamesRepo, statsRepo);
var csvService = new CsvExportService(gamesRepo, playersRepo, statsRepo, reportService);

var ui = new ConsoleUI(gameService, playerService, statService, reportService, csvService);
ui.Run();
