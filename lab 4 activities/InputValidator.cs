using System;
using System.Globalization;

/// <summary>
/// Reads input and keeps asking until it is valid. Nothing here can crash.
/// </summary>
public static class InputValidator
{
    public static int ReadIntInRange(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            int value;
            if (!int.TryParse(input, out value))
                ConsoleUI.ShowError("Please enter a whole number.");
            else if (value < min || value > max)
                ConsoleUI.ShowError("Please enter a number from " + min + " to " + max + ".");
            else
                return value;
        }
    }

    public static int ReadMenuChoice(int maxOption)
    {
        return ReadIntInRange("Choose an option (0-" + maxOption + "): ", 0, maxOption);
    }

    public static string ReadRequiredText(string prompt, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            if (input.Length == 0)
                ConsoleUI.ShowError("This cannot be empty.");
            else if (input.Length > maxLength)
                ConsoleUI.ShowError("Please use " + maxLength + " characters or fewer.");
            else
                return input;
        }
    }

    /// <summary>
    /// Reads a date in the format yyyy-MM-dd, for example 2026-12-05.
    /// </summary>
    public static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? "").Trim();
            DateTime value;
            if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out value))
                return value;
            ConsoleUI.ShowError("Please enter a real date as yyyy-MM-dd, for example 2026-12-05.");
        }
    }

    /// <summary>
    /// Reads a date that must be on or after 'earliest' (used for the end of a date range).
    /// </summary>
    public static DateTime ReadDateOnOrAfter(string prompt, DateTime earliest)
    {
        while (true)
        {
            DateTime value = ReadDate(prompt);
            if (value >= earliest)
                return value;
            ConsoleUI.ShowError("The end date must be on or after " + earliest.ToString("yyyy-MM-dd") + ".");
        }
    }

    public static bool ReadYesNo(string question)
    {
        while (true)
        {
            Console.Write(question + " (Y/N): ");
            string input = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (input == "Y" || input == "YES")
                return true;
            if (input == "N" || input == "NO")
                return false;
            ConsoleUI.ShowError("Please type Y or N.");
        }
    }

    public static string ReadChoiceFromList(string title, string[] items)
    {
        Console.WriteLine(title);
        for (int i = 0; i < items.Length; i++)
            Console.WriteLine("  " + (i + 1) + ". " + items[i]);
        int choice = ReadIntInRange("Choose (1-" + items.Length + "): ", 1, items.Length);
        return items[choice - 1];
    }
}
