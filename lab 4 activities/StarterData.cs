using System;
using System.Collections.Generic;

/// <summary>
/// Results used the first time the app runs (when results.json does not exist yet).
/// </summary>
public static class StarterData
{
    public static List<Player> CreatePlayers()
    {
        List<Player> list = new List<Player>();
        list.Add(new Player("SkyFox_7", "Sita Gurung", "Gold", 1480, 11, new DateTime(2026, 12, 5)));
        list.Add(new Player("PokharaPro", "Aarav Karki", "Platinum", 1720, 15, new DateTime(2026, 12, 7)));
        list.Add(new Player("MayaRuns", "Maya Thapa", "Silver", 1150, 7, new DateTime(2026, 11, 28)));
        list.Add(new Player("Kiran_K", "Kiran Khadka", "Bronze", 820, 4, new DateTime(2026, 11, 20)));
        list.Add(new Player("RamThapa_01", "Ram Thapa", "Gold", 1480, 12, new DateTime(2026, 12, 3)));
        list.Add(new Player("Anisha_B", "Anisha Bhandari", "Platinum", 1655, 14, new DateTime(2026, 12, 6)));
        list.Add(new Player("Rohan_X", "Rohan Shrestha", "Silver", 1420, 8, new DateTime(2026, 12, 1)));
        list.Add(new Player("PriyaP", "Priya Poudel", "Bronze", 760, 3, new DateTime(2026, 11, 15)));
        list.Add(new Player("BikashGo", "Bikash Gautam", "Gold", 1395, 10, new DateTime(2026, 12, 7)));
        list.Add(new Player("SitaR", "Sita Rai", "Silver", 1150, 6, new DateTime(2026, 12, 2)));
        list.Add(new Player("Nabin_99", "Nabin Adhikari", "Bronze", 1160, 5, new DateTime(2026, 11, 25)));
        list.Add(new Player("Asmita_L", "Asmita Lama", "Platinum", 1350, 13, new DateTime(2026, 11, 30)));
        return list;
    }
}
