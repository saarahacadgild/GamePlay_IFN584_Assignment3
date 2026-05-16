using BoardGameFramework.Core;
using BoardGameFramework.IO;

namespace BoardGameFramework.Games;

/// <summary>
/// Classic Tic-Tac-Toe on an n×n board. Win by placing n-in-a-row.
/// </summary>
public class TicTacToeGame : Game
{
    private readonly StandardBoard board;
    private readonly int boardSize;
    private readonly int winLength; // always == boardSize for classic TTT

    public override string GameName => $"Tic-Tac-Toe ({boardSize}×{boardSize})";

    public TicTacToeGame(Player p1, Player p2, GameMode mode, int size = 3)
        : base(p1, p2, mode)
    {
        boardSize = size;
        winLength = size;
        board = new StandardBoard(size, size);
    }

    protected override void OnGameStart()
    {
        Console.WriteLine($"\n  {GameName} started!");
        Console.WriteLine($"  {players[0].Name} = {players[0].Symbol},  {players[1].Name} = {players[1].Symbol}");
        Console.WriteLine($"  Enter a cell number (1–{boardSize * boardSize}) to place your piece.\n");
    }

    public override void DisplayBoard()
    {
        Console.WriteLine();
        // Number guide above board
        Console.WriteLine("  Cell numbering:");
        for (int r = 0; r < boardSize; r++)
        {
            Console.Write("  ");
            for (int c = 0; c < boardSize; c++)
            {
                if (c > 0) Console.Write(" | ");
                int num = r * boardSize + c + 1;
                Console.Write($"{num,2}");
            }
            Console.WriteLine();
            if (r < boardSize - 1)
            {
                Console.Write("  ---");
                for (int c = 1; c < boardSize; c++) Console.Write("+----");
                Console.WriteLine();
            }
        }
        Console.WriteLine("\n  Board:");
        board.Display();
    }

    protected override bool TryParseAndApplyMove(string input)
    {
        if (!int.TryParse(input, out int cell) || cell < 1 || cell > boardSize * boardSize)
        {
            Console.WriteLine($"  Invalid input. Enter a number 1–{boardSize * boardSize}.");
            return false;
        }
        int row = (cell - 1) / boardSize;
        int col = (cell - 1) % boardSize;
        if (!board.IsCellEmpty(row, col))
        {
            Console.WriteLine("  Cell already occupied. Choose another.");
            return false;
        }
        var move = new SymbolMove(row, col, CurrentPlayer.Symbol);
        ApplyMove(move);
        return true;
    }

    public override void ApplyMove(Move move)
    {
        if (move is SymbolMove sm)
        {
            board.SetCell(sm.Row, sm.Col, sm.Symbol);
            RecordMove(move);
            SwitchPlayer();
        }
    }

    public override void UndoMove(Move move)
    {
        if (move is SymbolMove sm)
            board.SetCell(sm.Row, sm.Col, ".");
    }

    public override GameResult CheckGameOver()
    {
        // Check each player
        foreach (var p in players)
        {
            var (wins, reason) = WinChecker.CheckConsecutive(board, p.Symbol, winLength);
            if (wins)
            {
                return p == players[0]
                    ? GameResult.Player1Wins($"{p.Name} formed {winLength}-in-a-row! ({reason})")
                    : GameResult.Player2Wins($"{p.Name} formed {winLength}-in-a-row! ({reason})");
            }
        }
        if (board.IsFull()) return GameResult.Draw();
        return GameResult.InProgress();
    }

    public override List<Move> GetValidMoves()
    {
        var moves = new List<Move>();
        for (int r = 0; r < boardSize; r++)
            for (int c = 0; c < boardSize; c++)
                if (board.IsCellEmpty(r, c))
                    moves.Add(new SymbolMove(r, c, CurrentPlayer.Symbol));
        return moves;
    }

    protected override void ShowGameSpecificHelp()
    {
        Console.WriteLine($"  Enter a cell number 1–{boardSize * boardSize} to place your {CurrentPlayer.Symbol}.");
        Console.WriteLine($"  Example: '5' places in the center cell.\n");
    }

    protected override GameSnapshot BuildSnapshot()
    {
        var snap = new GameSnapshot
        {
            GameType = "TicTacToe",
            Mode = Mode,
            CurrentPlayerIndex = currentPlayerIndex,
        };
        snap.BoardData.Add(board.Serialize());
        snap.ExtraData["BoardSize"] = boardSize.ToString();
        snap.ExtraData["P1Symbol"] = players[0].Symbol;
        snap.ExtraData["P2Symbol"] = players[1].Symbol;
        snap.ExtraData["P1Name"] = players[0].Name;
        snap.ExtraData["P2Name"] = players[1].Name;
        foreach (var m in undoStack.Reverse())
            snap.MoveHistory.Add(m.Serialize());
        return snap;
    }

    public override void RestoreSnapshot(GameSnapshot snap)
    {
        currentPlayerIndex = snap.CurrentPlayerIndex;
        board.Deserialize(snap.BoardData[0]);
        undoStack.Clear(); redoStack.Clear();
        foreach (var ms in snap.MoveHistory)
            undoStack.Push(ParseMove(ms));
    }

    private static Move ParseMove(string s)
    {
        var parts = s.Split(':');
        var vals = parts[1].Split(',');
        return new SymbolMove(int.Parse(vals[0]), int.Parse(vals[1]), vals[2]);
    }
}
