using System.Collections.Generic;

/// <summary>
/// Loads the results and starts the app.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        PlayerRepository repository = new PlayerRepository("results.json");
        List<Player> players = repository.Load();
        if (players.Count == 0)
        {
            players = StarterData.CreatePlayers();
            repository.Save(players);
        }
        ResultsApp app = new ResultsApp(new Leaderboard(players));
        app.Run();
    }
}
