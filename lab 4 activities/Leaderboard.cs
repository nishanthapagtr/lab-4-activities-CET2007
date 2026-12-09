using System;
using System.Collections.Generic;
using static DateComparer;

/// <summary>
/// Business logic: sorting, ranking and searching. Every method returns a new list,
/// so the original order (file order) is never changed.
/// </summary>
public class Leaderboard
{
    private List<Player> players;

    public Leaderboard(List<Player> players)
    {
        this.players = players;
        AssignRanks();
    }

    public int Count
    {
        get { return players.Count; }
    }

    // ------------------------------------------------------------ Sorting
    public List<Player> SortByName()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort();                          // uses Player.CompareTo() (Task 1)
        return copy;
    }

    public List<Player> SortByPoints()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort(new PointsComparer());
        return copy;
    }

    public List<Player> SortByTier()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort(new TierComparer());        // Task 2
        return copy;
    }

    public List<Player> SortByDate()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort(new DateComparer());        // Task 2
        return copy;
    }

    // ------------------------------------------------------------ Task 3
    /// <summary>
    /// Gives every player a Rank from the points order. Equal points share a rank (1, 2, 3, 3, 5).
    /// </summary>
    private void AssignRanks()
    {
        List<Player> ranked = SortByPoints();
        for (int i = 0; i < ranked.Count; i++)
        {
            if (i > 0 && ranked[i].Points == ranked[i - 1].Points)
            {
                ranked[i].Rank = ranked[i - 1].Rank;
            }
            else
            {
                ranked[i].Rank = i + 1;
            }
        }
        // TODO (Task 3)
    }

    // ------------------------------------------------------------ Searching
    /// <summary>
    /// Linear search through the list in file order. Complete.
    /// </summary>
    public Player LinearSearchByName(string name, out int checks)
    {
        checks = 0;
        foreach (Player p in players)
        {
            checks++;
            if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                return p;
        }
        return null;
    }

    // ------------------------------------------------------------ Task 4
    /// <summary>
    /// Binary search by full name on a list sorted by name.
    /// </summary>
    public Player BinarySearchByName(string name, out int checks)
    {
        checks = 0;
        List<Player> sorted = SortByName();
        int left = 0;
        int right = sorted.Count - 1;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            checks++;
            int result = string.Compare(sorted[mid].Name, name, StringComparison.OrdinalIgnoreCase);

            if (result == 0)
                return sorted[mid];
            else if (result < 0)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return null;
    }


    // ------------------------------------------------------------ Task 5
    /// <summary>
    /// Every player whose name contains the text, ignoring capitals, sorted by name.
    /// </summary>
    public List<Player> SearchByPartialName(string text)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                result.Add(p);
            }
        }
        result.Sort();
        return result;
    }

    /// <summary>
    /// Every player whose LastMatch is from 'from' to 'to' (both included), newest first.
    /// </summary>
    public List<Player> FilterByDateRange(DateTime from, DateTime to)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.LastMatch.Date >= from.Date && p.LastMatch.Date <= to.Date)
            {
                result.Add(p);
            }
        }
        result.Sort(new DateComparer());
        return result;
    }

    // ------------------------------------------------------------ Filters (complete)
    public List<Player> FilterByTier(string tier)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Tier == tier)
                result.Add(p);
        }
        result.Sort(new PointsComparer());
        return result;
    }
    public List<Player> SortByWinsHighToLow()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort(new WinsHighToLowComparer());
        return copy;
    }

    public List<Player> SortByWinsLowToHigh()
    {
        List<Player> copy = new List<Player>(players);
        copy.Sort(new WinsLowToHighComparer());
        return copy;
    }


    public List<Player> FilterByPoints(int min, int max)
    {
        List<Player> result = new List<Player>();
        foreach (Player p in players)
        {
            if (p.Points >= min && p.Points <= max)
                result.Add(p);
        }
        result.Sort(new PointsComparer());
        return result;
    }
}
