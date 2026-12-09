using System;
using System.Collections.Generic;

/// <summary>
/// Highest points first. Players with the same points are sorted by name, A to Z.
/// This one is complete: use it as your pattern for Task 2.
/// </summary>
public class PointsComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = b.Points.CompareTo(a.Points);   // b before a = highest first
        if (result != 0)
            return result;
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }
}

// ------------------------------------------------------------ Task 2
/// <summary>
/// Platinum first, then Gold, Silver, Bronze. Same tier: highest points first, then name A to Z.
/// </summary>
public class TierComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int tierA = Array.IndexOf(Player.TierOrder, a.Tier);
        int tierB = Array.IndexOf(Player.TierOrder, b.Tier);

        int result = tierA.CompareTo(tierB); // Platinum (0) before Bronze (3)
        if (result != 0)
            return result;

        result = b.Points.CompareTo(a.Points); // Highest points first
        if (result != 0)
            return result;

        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase); // Name A-Z
    }
}

/// <summary>
/// Most recent LastMatch first. Same date: name A to Z.
/// </summary>
public class DateComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = b.LastMatch.CompareTo(a.LastMatch); // Newest date first
        if (result != 0)
            return result;

        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase); // Name A-Z
    }
    public class WinsHighToLowComparer : IComparer<Player>
    {
        public int Compare(Player a, Player b)
        {
            int result = b.Wins.CompareTo(a.Wins); // b before a = highest wins first
            if (result != 0)
                return result;

            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        }
    }

    public class WinsLowToHighComparer : IComparer<Player>
    {
        public int Compare(Player a, Player b)
        {
            int result = a.Wins.CompareTo(b.Wins); // a before b = lowest wins first
            if (result != 0)
                return result;

            return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
        }
    }

}
