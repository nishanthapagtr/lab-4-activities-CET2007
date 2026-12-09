using System;
using System.Collections.Generic;

/// <summary>
/// Presentation layer: menus and screens. Complete. Your work is in Player, Comparers and Leaderboard.
/// </summary>
public class ResultsApp
{
    private Leaderboard board;

    public ResultsApp(Leaderboard board)
    {
        this.board = board;
    }

    public void Run()
    {
        Logger.GetInstance().Log("Program started.");
        bool running = true;
        while (running)
        {
            ConsoleUI.ShowHeader("Main Menu");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. View and sort players",
                "2. Search players",
                "0. Exit"
            });
            switch (InputValidator.ReadMenuChoice(2))
            {
                case 1:
                    ShowSortMenu();
                    break;
                case 2:
                    ShowSearchMenu();
                    break;
                case 0:
                    if (InputValidator.ReadYesNo("Are you sure you want to exit?"))
                        running = false;
                    break;
            }
        }
        Logger.GetInstance().Log("Program finished.");
        ConsoleUI.ShowSuccess("Goodbye!");
    }

    // ------------------------------------------------------------ View and sort
    private void ShowSortMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > View and sort");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. By name (A-Z)",
                "2. Leaderboard by points",
                "3. By tier (Platinum first)",
                "4. By last match (newest first)",
                "5. By wins (highest first)",
                "6. By wins (lowest first)",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(6))
            {
                case 1:
                    ShowList("View and sort > By name", "Players by name (A-Z)", board.SortByName());
                    break;
                case 2:
                    ShowList("View and sort > Leaderboard", "Leaderboard (highest points first)", board.SortByPoints());
                    break;
                case 3:
                    ShowList("View and sort > By tier", "Players by tier (Platinum first)", board.SortByTier());
                    break;
                case 4:
                    ShowList("View and sort > By last match", "Players by last match (newest first)", board.SortByDate());
                    break;
                case 5:
                    ShowList("View and sort > By wins (highest)", "Players by wins (highest first)", board.SortByWinsHighToLow());
                    break;
                case 6:
                    ShowList("View and sort > By wins (lowest)", "Players by wins (lowest first)", board.SortByWinsLowToHigh());
                    break;
                case 0:
                    back = true;
                    break;
            }

        }
    }

    private void ShowList(string crumb, string title, List<Player> players)
    {
        ConsoleUI.ShowHeader("Main Menu > " + crumb);
        ConsoleUI.ShowPlayerTable(title, players, board.Count);
        ConsoleUI.Pause();
    }

    // ------------------------------------------------------------ Search
    private void ShowSearchMenu()
    {
        bool back = false;
        while (!back)
        {
            ConsoleUI.ShowHeader("Main Menu > Search");
            ConsoleUI.ShowMenu(new string[]
            {
                "1. Find a player by full name (binary vs linear)",
                "2. Search by part of a name",
                "3. Players in a tier",
                "4. Players in a points range",
                "5. Players whose last match is between two dates",
                "0. Back to Main Menu"
            });
            switch (InputValidator.ReadMenuChoice(5))
            {
                case 1:
                    FindByFullName();
                    break;
                case 2:
                    SearchByPartialName();
                    break;
                case 3:
                    SearchByTier();
                    break;
                case 4:
                    SearchByPoints();
                    break;
                case 5:
                    SearchByDates();
                    break;
                case 0:
                    back = true;
                    break;
            }
        }
    }

    private void FindByFullName()
    {
        ConsoleUI.ShowHeader("Main Menu > Search > Find by full name");
        string name = InputValidator.ReadRequiredText("Full name: ", 30);

        int binaryChecks;
        int linearChecks;
        Player found = board.BinarySearchByName(name, out binaryChecks);
        board.LinearSearchByName(name, out linearChecks);

        Console.WriteLine();
        if (found == null)
            ConsoleUI.ShowWarning("No player called " + name + ".");
        else
            ConsoleUI.ShowPlayerTable("Result", new List<Player> { found }, board.Count);
        Console.WriteLine();
        Console.WriteLine("Binary search checks: " + binaryChecks);
        Console.WriteLine("Linear search checks: " + linearChecks);
        Logger.GetInstance().Log("Full-name search for '" + name + "': binary " + binaryChecks +
                                 ", linear " + linearChecks);
        ConsoleUI.Pause();
    }

    private void SearchByPartialName()
    {
        ConsoleUI.ShowHeader("Main Menu > Search > Part of a name");
        string text = InputValidator.ReadRequiredText("Text to find in names: ", 30);
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable("Names containing \"" + text + "\"", board.SearchByPartialName(text), board.Count);
        ConsoleUI.Pause();
    }

    private void SearchByTier()
    {
        ConsoleUI.ShowHeader("Main Menu > Search > Players in a tier");
        string tier = InputValidator.ReadChoiceFromList("Tier:", Player.TierOrder);
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable(tier + " players (highest points first)", board.FilterByTier(tier), board.Count);
        ConsoleUI.Pause();
    }

    private void SearchByPoints()
    {
        ConsoleUI.ShowHeader("Main Menu > Search > Points range");
        int min = InputValidator.ReadIntInRange("Minimum points (0-5000): ", 0, 5000);
        int max = InputValidator.ReadIntInRange("Maximum points (" + min + "-5000): ", min, 5000);
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable("Players with " + min + " to " + max + " points", board.FilterByPoints(min, max),
                                  board.Count);
        ConsoleUI.Pause();
    }

    private void SearchByDates()
    {
        ConsoleUI.ShowHeader("Main Menu > Search > Last match between two dates");
        DateTime from = InputValidator.ReadDate("From date (yyyy-MM-dd): ");
        DateTime to = InputValidator.ReadDateOnOrAfter("To date (yyyy-MM-dd): ", from);
        Console.WriteLine();
        ConsoleUI.ShowPlayerTable("Last match from " + from.ToString("yyyy-MM-dd") + " to " + to.ToString("yyyy-MM-dd"),
                                  board.FilterByDateRange(from, to), board.Count);
        ConsoleUI.Pause();
    }
}
