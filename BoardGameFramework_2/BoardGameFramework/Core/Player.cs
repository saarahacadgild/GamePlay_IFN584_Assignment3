namespace BoardGameFramework.Core;

/// <summary>
/// Abstract player. Subclasses decide how to produce a move.
/// </summary>
public abstract class Player
{
    public string Name { get; set; }
    public string Symbol { get; set; }
    public PlayerType Type { get; protected set; }

    protected Player(string name, string symbol)
    {
        Name = name;
        Symbol = symbol;
    }
}

/// <summary>
/// A human player – the Game loop prompts them for input.
/// </summary>
public class HumanPlayer : Player
{
    public HumanPlayer(string name, string symbol) : base(name, symbol)
    {
        Type = PlayerType.Human;
    }
}

/// <summary>
/// A simple AI: tries to win immediately, otherwise picks a random valid move.
/// Strategy pattern – the game provides valid moves; computer selects one.
/// </summary>
public class ComputerPlayer : Player
{
    private readonly Random rng = new();

    public ComputerPlayer(string name, string symbol) : base(name, symbol)
    {
        Type = PlayerType.Computer;
        Name = name + " (CPU)";
    }

    /// <summary>
    /// Ask the game for valid moves. Try each to see if it wins; otherwise pick random.
    /// </summary>
    public Move ChooseMove(Game game)
    {
        var moves = game.GetValidMoves();
        if (moves.Count == 0)
            throw new InvalidOperationException("No valid moves available for computer.");

        // Try to find a winning move by simulating each move
        game.SimulationMode = true;
        foreach (var move in moves)
        {
            game.ApplyMove(move);             // switches player internally
            var result = game.CheckGameOver();
            game.UndoMove(move);              // undo board change
            game.UndoPlayerSwitch();          // restore player turn
            if (result.Status == GameStatus.Player1Wins || result.Status == GameStatus.Player2Wins)
            {
                game.SimulationMode = false;
                return move;
            }
        }
        game.SimulationMode = false;

        // Random move
        return moves[rng.Next(moves.Count)];
    }
}
