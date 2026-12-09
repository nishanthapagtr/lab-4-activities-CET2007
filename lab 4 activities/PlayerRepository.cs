using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

/// <summary>
/// Persistence layer: saves and loads players as JSON.
/// </summary>
public class PlayerRepository
{
    private string filePath;

    public PlayerRepository(string filePath)
    {
        this.filePath = filePath;
    }

    public void Save(List<Player> players)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(filePath, JsonSerializer.Serialize(players, options));
        Logger.GetInstance().Log("Saved " + players.Count + " players to " + filePath);
    }

    public List<Player> Load()
    {
        try
        {
            string json = File.ReadAllText(filePath);
            List<Player> players = JsonSerializer.Deserialize<List<Player>>(json);
            if (players == null)
                players = new List<Player>();
            Logger.GetInstance().Log("Loaded " + players.Count + " players from " + filePath);
            return players;
        }
        catch (FileNotFoundException)
        {
            Logger.GetInstance().Log(filePath + " not found. Starting with an empty list.");
            return new List<Player>();
        }
        catch (JsonException ex)
        {
            Logger.GetInstance().Log("Malformed JSON in " + filePath + ": " + ex.Message);
            return new List<Player>();
        }
    }
}
