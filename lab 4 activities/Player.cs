using System;
using System.Text.Json.Serialization;

/// <summary>
/// One player's Sky Runner Cup results.
/// </summary>
public class Player : IComparable<Player>
{
    /// <summary>Tiers from highest to lowest.</summary>
    public static readonly string[] TierOrder = { "Platinum", "Gold", "Silver", "Bronze" };

    public string Tag { get; set; }
    public string Name { get; set; }
    public string Tier { get; set; }
    public int Points { get; set; }
    public int Wins { get; set; }
    public DateTime LastMatch { get; set; }

    /// <summary>
    /// Leaderboard position. Worked out from Points when the app starts, so it is not saved.
    /// </summary>
    [JsonIgnore]
    public int Rank { get; set; }

    // Empty constructor: the JSON deserializer needs this one
    public Player() { }

    public Player(string tag, string name, string tier, int points, int wins, DateTime lastMatch)
    {
        Tag = tag;
        Name = name;
        Tier = tier;
        Points = points;
        Wins = wins;
        LastMatch = lastMatch;
    }

    // ------------------------------------------------------------ Task 1
    /// <summary>
    /// Default order used by List&lt;Player&gt;.Sort(): by Name, A to Z, ignoring capital letters.
    /// </summary>
    public int CompareTo(Player other)
    {
        if (other == null) return 1;
        return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
}
