namespace BoardGameFramework.Core;

public enum GameStatus { InProgress, Player1Wins, Player2Wins, Draw }
public enum PlayerType { Human, Computer }
public enum GameMode { HumanVsHuman, HumanVsComputer, ComputerVsHuman }

/// <summary>
/// Holds the result of a game once it ends.
/// </summary>
public class GameResult
{
    public GameStatus Status { get; set; }
    public string Message { get; set; } = string.Empty;

    public static GameResult InProgress() => new() { Status = GameStatus.InProgress };
    public static GameResult Player1Wins(string msg = "") => new() { Status = GameStatus.Player1Wins, Message = msg };
    public static GameResult Player2Wins(string msg = "") => new() { Status = GameStatus.Player2Wins, Message = msg };
    public static GameResult Draw(string msg = "Board full - it's a draw!") => new() { Status = GameStatus.Draw, Message = msg };

    public bool IsOver => Status != GameStatus.InProgress;
}

/// <summary>
/// Snapshot of game state used for undo/redo and save/load.
/// </summary>
public class GameSnapshot
{
    public string GameType { get; set; } = string.Empty;
    public GameMode Mode { get; set; }
    public int CurrentPlayerIndex { get; set; }
    public List<string> BoardData { get; set; } = new();
    public List<string> MoveHistory { get; set; } = new();
    public Dictionary<string, string> ExtraData { get; set; } = new();
}
