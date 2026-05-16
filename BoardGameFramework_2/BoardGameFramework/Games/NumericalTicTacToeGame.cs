using BoardGameFramework.Core;

namespace BoardGameFramework.Games;

/// <summary>
/// Numerical Tic-Tac-Toe. P1 plays odd numbers, P2 plays even numbers.
/// Win by completing a line that sums to n(n²+1)/2.
/// </summary>
public class NumericalTicTacToeGame : Game
{
    private readonly StandardBoard board;
    private readonly int boardSize;
    private readonly int winSum;
    private readonly HashSet<int> usedNumbers = new();
    private readonly HashSet<int> p1Numbers; // odd
    private readonly HashSet<int> p2Numbers; // even

    public override string GameName => $"Numerical Tic-Tac-Toe ({boardSize}×{boardSize}, sum={winSum})";

    public NumericalTicTacToeGame(Player p1, Player p2, GameMode mode, int size = 3)
        : base(p1, p2, mode)
    {
        boardSize = size;
        int n2 = size * size;
        winSum = size * (n2 + 1) / 2;
        board = new StandardBoard(size, size);
        p1Numbers = new HashSet<int>(Enumerable.Range(1, n2).Where(x => x % 2 == 1));
        p2Numbers = new HashSet<int>(Enumerable.Range(1, n2).Where(x => x % 2 == 0));
    }

    private HashSet<int> CurrentNumbers => currentPlayerIndex == 0 ? p1Numbers : p2Numbers;

    protected override void OnGameStart()
    {
        Console.WriteLine($"\n  {GameName} started!");
        Console.WriteLine($"  {players[0].Name} plays ODD numbers:  {string.Join(", ", p1Numbers.OrderBy(x => x))}");
        Console.WriteLine($"  {players[1].Name} plays EVEN numbers: {string.Join(", ", p2Numbers.OrderBy(x => x))}");
        Console.WriteLine($"  Win by making any line sum to {winSum}.\n");
    }

    public override void DisplayBoard()
    {
        Console.WriteLine();
        board.Display();
        var available = CurrentNumbers.Except(usedNumbers).OrderBy(x => x);
        Console.WriteLine($"\n  Your numbers ({CurrentPlayer.Name}): {string.Join(", ", available)}");
    }

    protected override bool TryParseAndApplyMove(string input)
    {
        // Format: "number row col" or "number cell"
        var parts = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2)
        {
            Console.WriteLine("  Usage: <number> <cell>  e.g. '5 1'  or  <number> <row> <col>");
            return false;
        }
        if (!int.TryParse(parts[0], out int number))
        {
            Console.WriteLine("  Invalid number.");
            return false;
        }
        if (!CurrentNumbers.Contains(number))
        {
            Console.WriteLine($"  Number {number} is not in your set.");
            return false;
        }
        if (usedNumbers.Contains(number))
        {
            Console.WriteLine($"  Number {number} has already been used.");
            return false;
        }

        int row, col;
        if (parts.Length == 2)
        {
            if (!int.TryParse(parts[1], out int cell) || cell < 1 || cell > boardSize * boardSize)
            {
                Console.WriteLine($"  Invalid cell. Enter 1–{boardSize * boardSize}.");
                return false;
            }
            row = (cell - 1) / boardSize;
            col = (cell - 1) % boardSize;
        }
        else
        {
            if (!int.TryParse(parts[1], out row) || !int.TryParse(parts[2], out col))
            {
                Console.WriteLine("  Invalid row/col.");
                return false;
            }
            row--; col--;
        }

        if (!board.IsValidPosition(row, col) || !board.IsCellEmpty(row, col))
        {
            Console.WriteLine("  Invalid or occupied cell.");
            return false;
        }

        var move = new NumberMove(row, col, number);
        ApplyMove(move);
        return true;
    }

    public override void ApplyMove(Move move)
    {
        if (move is NumberMove nm)
        {
            board.SetCell(nm.Row, nm.Col, nm.Number.ToString(), nm.Number);
            usedNumbers.Add(nm.Number);
            RecordMove(move);
            SwitchPlayer();
        }
    }

    public override void UndoMove(Move move)
    {
        if (move is NumberMove nm)
        {
            board.SetCell(nm.Row, nm.Col, ".");
            usedNumbers.Remove(nm.Number);
        }
    }

    public override GameResult CheckGameOver()
    {
        var (wins, line) = WinChecker.CheckSum(board, winSum, boardSize);
        if (wins)
        {
            // The player who placed the last tile was the previous player
            var winner = players[(currentPlayerIndex + 1) % 2];
            string lineStr = string.Join(" + ", line) + $" = {winSum}";
            return winner == players[0]
                ? GameResult.Player1Wins($"{winner.Name} completed a line: {lineStr}")
                : GameResult.Player2Wins($"{winner.Name} completed a line: {lineStr}");
        }
        if (board.IsFull()) return GameResult.Draw();
        return GameResult.InProgress();
    }

    public override List<Move> GetValidMoves()
    {
        var moves = new List<Move>();
        var available = CurrentNumbers.Except(usedNumbers).ToList();
        for (int r = 0; r < boardSize; r++)
            for (int c = 0; c < boardSize; c++)
                if (board.IsCellEmpty(r, c))
                    foreach (var n in available)
                        moves.Add(new NumberMove(r, c, n));
        return moves;
    }

    protected override void ShowGameSpecificHelp()
    {
        Console.WriteLine($"  Format: <number> <cell>  e.g. '5 1' places 5 in cell 1 (top-left).");
        Console.WriteLine($"  Or: <number> <row> <col>  e.g. '5 1 1'\n");
    }

    protected override GameSnapshot BuildSnapshot()
    {
        var snap = new GameSnapshot
        {
            GameType = "NumericalTicTacToe",
            Mode = Mode,
            CurrentPlayerIndex = currentPlayerIndex
        };
        snap.BoardData.Add(board.Serialize());
        snap.ExtraData["BoardSize"] = boardSize.ToString();
        snap.ExtraData["UsedNumbers"] = string.Join(",", usedNumbers);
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
        usedNumbers.Clear();
        if (snap.ExtraData.TryGetValue("UsedNumbers", out var used) && !string.IsNullOrEmpty(used))
            foreach (var s in used.Split(','))
                if (int.TryParse(s, out int n)) usedNumbers.Add(n);
        undoStack.Clear(); redoStack.Clear();
        foreach (var ms in snap.MoveHistory)
        {
            var parts = ms.Split(':');
            var vals = parts[1].Split(',');
            undoStack.Push(new NumberMove(int.Parse(vals[0]), int.Parse(vals[1]), int.Parse(vals[2])));
        }
    }
}
