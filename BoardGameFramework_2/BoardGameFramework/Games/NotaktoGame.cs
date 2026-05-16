using BoardGameFramework.Core;

namespace BoardGameFramework.Games;

/// <summary>
/// Notakto: both players place X on 3 boards of 3×3.
/// A board is "dead" once it has a 3-in-a-row.
/// Game ends when all boards are dead; the player who made the last move LOSES.
/// </summary>
public class NotaktoGame : Game
{
    private const int BoardCount = 3;
    private const int BoardSize = 3;
    private readonly StandardBoard[] boards;
    private readonly bool[] boardDead;

    public override string GameName => "Notakto (Misère Tic-Tac-Toe)";

    public NotaktoGame(Player p1, Player p2, GameMode mode) : base(p1, p2, mode)
    {
        boards = new StandardBoard[BoardCount];
        boardDead = new bool[BoardCount];
        for (int i = 0; i < BoardCount; i++)
            boards[i] = new StandardBoard(BoardSize, BoardSize);
    }

    protected override void OnGameStart()
    {
        Console.WriteLine($"\n  {GameName} started!");
        Console.WriteLine("  Both players place X. Whoever completes 3-in-a-row on the last board LOSES.");
        Console.WriteLine("  Format: <board> <cell>  e.g. '1 5' places X in center of board 1.\n");
    }

    public override void DisplayBoard()
    {
        Console.WriteLine();
        for (int b = 0; b < BoardCount; b++)
        {
            string status = boardDead[b] ? " [DEAD]" : "";
            Console.WriteLine($"  ── Board {b + 1}{status} ──");
            boards[b].Display();
            Console.WriteLine();
        }
    }

    protected override bool TryParseAndApplyMove(string input)
    {
        var parts = input.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2 ||
            !int.TryParse(parts[0], out int boardIdx) ||
            !int.TryParse(parts[1], out int cell))
        {
            Console.WriteLine("  Usage: <board 1-3> <cell 1-9>");
            return false;
        }
        boardIdx--;
        if (boardIdx < 0 || boardIdx >= BoardCount)
        {
            Console.WriteLine("  Board must be 1, 2, or 3.");
            return false;
        }
        if (boardDead[boardIdx])
        {
            Console.WriteLine($"  Board {boardIdx + 1} is dead. Choose another.");
            return false;
        }
        if (cell < 1 || cell > 9)
        {
            Console.WriteLine("  Cell must be 1–9.");
            return false;
        }
        int row = (cell - 1) / BoardSize;
        int col = (cell - 1) % BoardSize;
        if (!boards[boardIdx].IsCellEmpty(row, col))
        {
            Console.WriteLine("  Cell already occupied.");
            return false;
        }
        var move = new MultiboardMove(boardIdx, row, col, "X");
        ApplyMove(move);
        return true;
    }

    public override void ApplyMove(Move move)
    {
        if (move is MultiboardMove mm)
        {
            boards[mm.BoardIndex].SetCell(mm.Row, mm.Col, "X");
            // Check if this board is now dead
            var (wins, _) = WinChecker.CheckConsecutive(boards[mm.BoardIndex], "X", 3);
            if (wins) boardDead[mm.BoardIndex] = true;
            RecordMove(move);
            SwitchPlayer();
        }
    }

    public override void UndoMove(Move move)
    {
        if (move is MultiboardMove mm)
        {
            boards[mm.BoardIndex].SetCell(mm.Row, mm.Col, ".");
            // Recompute dead status
            var (wins, _) = WinChecker.CheckConsecutive(boards[mm.BoardIndex], "X", 3);
            boardDead[mm.BoardIndex] = wins;
        }
    }

    public override GameResult CheckGameOver()
    {
        if (boardDead.All(d => d))
        {
            // The player who just moved (previous player) made the last move → they lose
            var loser = players[(currentPlayerIndex + 1) % 2];
            var winner = players[currentPlayerIndex];
            return loser == players[0]
                ? GameResult.Player2Wins($"{loser.Name} completed the last line — {winner.Name} wins!")
                : GameResult.Player1Wins($"{loser.Name} completed the last line — {winner.Name} wins!");
        }
        return GameResult.InProgress();
    }

    public override List<Move> GetValidMoves()
    {
        var moves = new List<Move>();
        for (int b = 0; b < BoardCount; b++)
        {
            if (boardDead[b]) continue;
            for (int r = 0; r < BoardSize; r++)
                for (int c = 0; c < BoardSize; c++)
                    if (boards[b].IsCellEmpty(r, c))
                        moves.Add(new MultiboardMove(b, r, c, "X"));
        }
        return moves;
    }

    protected override void ShowGameSpecificHelp()
    {
        Console.WriteLine("  Format: <board 1–3> <cell 1–9>");
        Console.WriteLine("  Example: '2 5' places X in center of board 2.");
        Console.WriteLine("  Avoid completing a 3-in-a-row on the last active board!\n");
    }

    protected override GameSnapshot BuildSnapshot()
    {
        var snap = new GameSnapshot
        {
            GameType = "Notakto",
            Mode = Mode,
            CurrentPlayerIndex = currentPlayerIndex
        };
        for (int b = 0; b < BoardCount; b++)
            snap.BoardData.Add(boards[b].Serialize());
        snap.ExtraData["DeadBoards"] = string.Join(",", boardDead.Select(d => d ? "1" : "0"));
        snap.ExtraData["P1Name"] = players[0].Name;
        snap.ExtraData["P2Name"] = players[1].Name;
        foreach (var m in undoStack.Reverse())
            snap.MoveHistory.Add(m.Serialize());
        return snap;
    }

    public override void RestoreSnapshot(GameSnapshot snap)
    {
        currentPlayerIndex = snap.CurrentPlayerIndex;
        for (int b = 0; b < BoardCount && b < snap.BoardData.Count; b++)
            boards[b].Deserialize(snap.BoardData[b]);
        if (snap.ExtraData.TryGetValue("DeadBoards", out var dead))
        {
            var parts = dead.Split(',');
            for (int i = 0; i < BoardCount && i < parts.Length; i++)
                boardDead[i] = parts[i] == "1";
        }
        undoStack.Clear(); redoStack.Clear();
        foreach (var ms in snap.MoveHistory)
        {
            var parts = ms.Split(':')[1].Split(',');
            undoStack.Push(new MultiboardMove(int.Parse(parts[0]), int.Parse(parts[1]), int.Parse(parts[2]), parts[3]));
        }
    }
}
