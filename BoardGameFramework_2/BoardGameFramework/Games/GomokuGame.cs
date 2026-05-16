using BoardGameFramework.Core;

namespace BoardGameFramework.Games;

/// <summary>
/// Gomoku (Five in a Row) on an n×n board (default 15×15).
/// Win by placing 5 consecutive pieces in any direction.
/// </summary>
public class GomokuGame : Game
{
    private readonly StandardBoard board;
    private readonly int boardSize;

    public override string GameName => $"Gomoku / Five in a Row ({boardSize}×{boardSize})";

    public GomokuGame(Player p1, Player p2, GameMode mode, int size = 15)
        : base(p1, p2, mode)
    {
        boardSize = size;
        board = new StandardBoard(size, size);
    }

    protected override void OnGameStart()
    {
        Console.WriteLine($"\n  {GameName} started!");
        Console.WriteLine($"  {players[0].Name} = {players[0].Symbol},  {players[1].Name} = {players[1].Symbol}");
        Console.WriteLine("  Enter moves as: <row> <col>  e.g. '8 8' for the center.");
        Console.WriteLine("  Columns are labeled A–O, rows are 1–15.\n");
    }

    public override void DisplayBoard()
    {
        Console.WriteLine();
        // Column labels
        Console.Write("    ");
        for (int c = 0; c < boardSize; c++)
            Console.Write($" {(char)('A' + c)}");
        Console.WriteLine();

        for (int r = 0; r < boardSize; r++)
        {
            Console.Write($"{r + 1,3} ");
            for (int c = 0; c < boardSize; c++)
            {
                string sym = board.GetCell(r, c).Symbol;
                Console.Write($" {sym}");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    protected override bool TryParseAndApplyMove(string input)
    {
        // Accept "row col" or "row letter" e.g. "8 8" or "8 H"
        var parts = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("  Usage: <row> <col>  e.g. '8 8' or '8 H'");
            return false;
        }

        if (!int.TryParse(parts[0], out int row))
        {
            Console.WriteLine("  Invalid row number.");
            return false;
        }
        row--;

        int col;
        if (int.TryParse(parts[1], out col)) col--;
        else if (parts[1].Length == 1 && char.IsLetter(parts[1][0]))
            col = char.ToUpper(parts[1][0]) - 'A';
        else
        {
            Console.WriteLine("  Invalid column. Use a number or letter (A–O).");
            return false;
        }

        if (!board.IsValidPosition(row, col))
        {
            Console.WriteLine($"  Position out of bounds (1–{boardSize} for row and col).");
            return false;
        }
        if (!board.IsCellEmpty(row, col))
        {
            Console.WriteLine("  Cell already occupied.");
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
        foreach (var p in players)
        {
            var (wins, reason) = WinChecker.CheckConsecutive(board, p.Symbol, 5);
            if (wins)
                return p == players[0]
                    ? GameResult.Player1Wins($"{p.Name} formed 5 in a row! ({reason})")
                    : GameResult.Player2Wins($"{p.Name} formed 5 in a row! ({reason})");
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
        Console.WriteLine("  Format: <row> <col>  e.g. '8 8' or '8 H'");
        Console.WriteLine("  Rows are 1–15, Columns are 1–15 or A–O.\n");
    }

    protected override GameSnapshot BuildSnapshot()
    {
        var snap = new GameSnapshot
        {
            GameType = "Gomoku",
            Mode = Mode,
            CurrentPlayerIndex = currentPlayerIndex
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
        {
            var parts = ms.Split(':');
            var vals = parts[1].Split(',');
            undoStack.Push(new SymbolMove(int.Parse(vals[0]), int.Parse(vals[1]), vals[2]));
        }
    }
}
