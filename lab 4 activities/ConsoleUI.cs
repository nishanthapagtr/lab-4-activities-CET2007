using System;
using System.Collections.Generic;

/// <summary>
/// How every screen looks: header, menus, coloured messages, tables and pauses.
/// </summary>
public static class ConsoleUI
{
    private const int Width = 72;

    public static void ShowHeader(string breadcrumb)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(new string('=', Width));
        Console.WriteLine("  SKY RUNNER CUP  |  Results Explorer  |  Phewa Games");
        Console.WriteLine(new string('=', Width));
        Console.ResetColor();
        Console.WriteLine("  " + breadcrumb);
        Console.WriteLine(new string('-', Width));
    }

    public static void ShowMenu(string[] options)
    {
        foreach (string option in options)
            Console.WriteLine("  " + option);
        Console.WriteLine();
    }

    public static void ShowError(string message)
    {
        WriteInColour("[ERROR] " + message, ConsoleColor.Red);
    }

    public static void ShowSuccess(string message)
    {
        WriteInColour("[OK] " + message, ConsoleColor.Green);
    }

    public static void ShowWarning(string message)
    {
        WriteInColour("[!] " + message, ConsoleColor.Yellow);
    }

    private static void WriteInColour(string message, ConsoleColor colour)
    {
        Console.ForegroundColor = colour;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press any key to continue...");
        Console.ReadKey(true);
    }

    /// <summary>
    /// Shows players as a table. Rank shows "-" until Task 3 is done.
    /// </summary>
    public static void ShowPlayerTable(string title, List<Player> players, int totalPlayers)
    {
        if (players.Count == 0)
        {
            ShowWarning("No players match.");
            return;
        }
        Console.WriteLine(title);
        Console.WriteLine($"{"Rank",-6}{"Tag",-14}{"Name",-18}{"Tier",-10}{"Points",6}{"Wins",6}  {"Last match",-10}");
        Console.WriteLine(new string('-', Width));
        foreach (Player p in players)
        {
            string rank = p.Rank == 0 ? "-" : p.Rank.ToString();
            Console.WriteLine($"{rank,-6}{p.Tag,-14}{p.Name,-18}{p.Tier,-10}{p.Points,6}{p.Wins,6}  " +
                              $"{p.LastMatch:yyyy-MM-dd}");
        }
        Console.WriteLine(new string('-', Width));
        Console.WriteLine("Showing " + players.Count + " of " + totalPlayers + " players");
    }
}
