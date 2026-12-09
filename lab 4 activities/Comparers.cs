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
        return 0;   // TODO (Task 2)
    }
}

/// <summary>
/// Most recent LastMatch first. Same date: name A to Z.
/// </summary>
public class DateComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        return 0;   // TODO (Task 2)
    }
}
