using BoardGameFramework.Core;

namespace BoardGameFramework.Games;

/// <summary>
/// Connect Four: drop tokens into a 6×7 grid. Gravity applies.
/// Win by forming 4 in a row horizontally, vertically, or diagonally.
/// </summary>
public class ConnectFourGame : Game
{
    private const int Rows = 6;
    private const int Cols = 7;
    private readonly StandardBoard board;

    public override string GameName => "Connect Four (6×7)";

    public ConnectFourGame(Player p1, Player p2, GameMode mode) : base(p1, p2, mode)
    {
        board = new StandardBoard(Rows, Cols);
    }

    protected override void OnGameStart()
    {
        Console.WriteLine($"\n  {GameName} started!");
        Console.WriteLine($"  {players[0].Name} = {players[0].Symbol},  {players[1].Name} = {players[1].Symbol}");
        Console.WriteLine("  Tokens fall to the lowest available row.");
        Console.WriteLine("  Enter a column number (1–7) to drop your token.\n");
    }

    public override void DisplayBoard()
    {
        Console.WriteLine();
        Console.WriteLine("  1   2   3   4   5   6   7");
        Console.WriteLine(" ┌───┬───┬───┬───┬───┬───┬───┐");
        for (int r = Rows - 1; r >= 0; r--)
        {
            Console.Write(" │");
            for (int c = 0; c < Cols; c++)
            {
                string sym = board.GetCell(r, c).Symbol;
                Console.Write($" {sym} │");
            }
            Console.WriteLine();
            if (r > 0)
                Console.WriteLine(" ├───┼───┼───┼───┼───┼───┼───┤");
        }
        Console.WriteLine(" └───┴───┴───┴───┴───┴───┴───┘");
        Console.WriteLine("  1   2   3   4   5   6   7");
        Console.WriteLine();
    }

    protected override bool TryParseAndApplyMove(string input)
    {
        if (!int.TryParse(input, out int col) || col < 1 || col > Cols)
        {
            Console.WriteLine($"  Invalid input. Enter a column number 1–{Cols}.");
            return false;
        }
        col--;
        int row = FindDropRow(col);
        if (row < 0)
        {
            Console.WriteLine("  Column is full. Choose another.");
            return false;
        }
        var move = new DropMove(row, col, CurrentPlayer.Symbol);
        ApplyMove(move);
        return true;
    }

    private int FindDropRow(int col)
    {
        for (int r = 0; r < Rows; r++)
            if (board.IsCellEmpty(r, col)) return r;
        return -1;
    }

    public override void ApplyMove(Move move)
    {
        if (move is DropMove dm)
        {
            board.SetCell(dm.Row, dm.Col, dm.Symbol);
            RecordMove(move);
            SwitchPlayer();
        }
    }

    public override void UndoMove(Move move)
    {
        if (move is DropMove dm)
            board.SetCell(dm.Row, dm.Col, ".");
    }

    public override GameResult CheckGameOver()
    {
        foreach (var p in players)
        {
            var (wins, reason) = WinChecker.CheckConsecutive(board, p.Symbol, 4);
            if (wins)
                return p == players[0]
                    ? GameResult.Player1Wins($"{p.Name} connected 4! ({reason})")
                    : GameResult.Player2Wins($"{p.Name} connected 4! ({reason})");
        }
        if (board.IsFull()) return GameResult.Draw();
        return GameResult.InProgress();
    }

    public override List<Move> GetValidMoves()
    {
        var moves = new List<Move>();
        for (int c = 0; c < Cols; c++)
        {
            int r = FindDropRow(c);
            if (r >= 0)
                moves.Add(new DropMove(r, c, CurrentPlayer.Symbol));
        }
        return moves;
    }

    protected override void ShowGameSpecificHelp()
    {
        Console.WriteLine("  Enter a column number 1–7 to drop your token.");
        Console.WriteLine("  Tokens fall to the lowest empty row in that column.\n");
    }

    protected override GameSnapshot BuildSnapshot()
    {
        var snap = new GameSnapshot
        {
            GameType = "ConnectFour",
            Mode = Mode,
            CurrentPlayerIndex = currentPlayerIndex
        };
        snap.BoardData.Add(board.Serialize());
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
            undoStack.Push(new DropMove(int.Parse(vals[0]), int.Parse(vals[1]), vals[2]));
        }
    }
}
