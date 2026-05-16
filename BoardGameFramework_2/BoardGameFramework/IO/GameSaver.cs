using System.Text.Json;
using BoardGameFramework.Core;

namespace BoardGameFramework.IO;

/// <summary>
/// Interface for game persistence (Strategy pattern).
/// </summary>
public interface IGameSaver
{
    void Save(GameSnapshot snapshot, string filePath);
    GameSnapshot Load(string filePath);
}

/// <summary>
/// Factory that produces the correct saver based on format.
/// </summary>
public static class GameSaverFactory
{
    public static IGameSaver Create(bool useJson) =>
        useJson ? new JsonGameSaver() : new TextGameSaver();

    public static IGameSaver CreateFromPath(string path) =>
        path.EndsWith(".json") ? new JsonGameSaver() : new TextGameSaver();
}

/// <summary>
/// Saves/loads game state as plain text.
/// Boards are serialized with '§' as row-separator to avoid multi-line issues.
/// </summary>
public class TextGameSaver : IGameSaver
{
    public void Save(GameSnapshot snap, string path)
    {
        using var w = new StreamWriter(path);
        w.WriteLine($"GameType={snap.GameType}");
        w.WriteLine($"Mode={snap.Mode}");
        w.WriteLine($"CurrentPlayer={snap.CurrentPlayerIndex}");
        w.WriteLine($"BoardCount={snap.BoardData.Count}");
        for (int i = 0; i < snap.BoardData.Count; i++)
        {
            // Replace real newlines with § for single-line storage
            string oneLine = snap.BoardData[i].Replace("\r\n", "§").Replace("\n", "§");
            w.WriteLine($"Board{i}={oneLine}");
        }
        w.WriteLine($"MoveCount={snap.MoveHistory.Count}");
        foreach (var m in snap.MoveHistory)
            w.WriteLine($"Move={m}");
        foreach (var kv in snap.ExtraData)
            w.WriteLine($"Extra:{kv.Key}={kv.Value}");
    }

    public GameSnapshot Load(string path)
    {
        var snap = new GameSnapshot();
        foreach (var raw in File.ReadAllLines(path))
        {
            if (raw.StartsWith("GameType=")) snap.GameType = raw[9..];
            else if (raw.StartsWith("Mode=")) snap.Mode = Enum.Parse<GameMode>(raw[5..]);
            else if (raw.StartsWith("CurrentPlayer=")) snap.CurrentPlayerIndex = int.Parse(raw[14..]);
            else if (raw.Length > 5 && raw.StartsWith("Board") && char.IsDigit(raw[5]) && raw.Contains("="))
            {
                int eq = raw.IndexOf('=');
                // Restore newlines from § separator
                string boardData = raw[(eq + 1)..].Replace("§", "\n");
                snap.BoardData.Add(boardData);
            }
            else if (raw.StartsWith("Move=")) snap.MoveHistory.Add(raw[5..]);
            else if (raw.StartsWith("Extra:"))
            {
                int eq = raw.IndexOf('=');
                snap.ExtraData[raw[6..eq]] = raw[(eq + 1)..];
            }
        }
        return snap;
    }
}

/// <summary>
/// Saves/loads game state as JSON.
/// </summary>
public class JsonGameSaver : IGameSaver
{
    private static readonly JsonSerializerOptions opts = new() { WriteIndented = true };

    public void Save(GameSnapshot snap, string path)
    {
        var json = JsonSerializer.Serialize(snap, opts);
        File.WriteAllText(path, json);
    }

    public GameSnapshot Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<GameSnapshot>(json, opts)
               ?? throw new InvalidDataException("Failed to deserialize save file.");
    }
}
