using GameLibraryManager.Domain;
using GameLibraryManager.Repositories;
using GameLibraryManager.Services;
using GameLibraryManager.UI;

var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
var gameService = new GameService(
    new JsonRepository<Game>(Path.Combine(dataDir, "games.json")));
var playerService = new PlayerService(
    new JsonRepository<Player>(Path.Combine(dataDir, "players.json")));

var ui = new ConsoleUI(gameService, playerService);
ui.Run();
