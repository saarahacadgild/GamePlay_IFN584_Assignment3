namespace BoardGameFramework.Core;

/// <summary>
/// Abstract base class for all two-player board games.
/// Implements Template Method pattern for game flow.
/// Manages undo/redo history, turn management, and save/load hooks.
/// </summary>
public abstract class Game
{
    // Players
    protected Player[] players = new Player[2];
    protected int currentPlayerIndex = 0;

    // Undo/Redo stacks (Command pattern)
    protected Stack<Move> undoStack = new();
    protected Stack<Move> redoStack = new();

    // Game metadata
    public GameMode Mode { get; protected set; }
    public abstract string GameName { get; }

    public Player CurrentPlayer => players[currentPlayerIndex];

    protected Game(Player player1, Player player2, GameMode mode)
    {
        players[0] = player1;
        players[1] = player2;
        Mode = mode;
    }

    // ── Template Method: main game loop ──────────────────────────────────────

    /// <summary>
    /// Runs the full game loop. Template Method pattern.
    /// </summary>
    public void Play()
    {
        OnGameStart();

        while (true)
        {
            DisplayBoard();
            var result = CheckGameOver();
            if (result.IsOver)
            {
                AnnounceResult(result);
                return;
            }

            Console.WriteLine($"\n{CurrentPlayer.Name}'s turn ({CurrentPlayer.Symbol})");

            if (CurrentPlayer is ComputerPlayer computer)
            {
                var move = computer.ChooseMove(this);
                ApplyMove(move);
                Console.WriteLine($"  → Computer plays: {move}");
            }
            else
            {
                bool turnComplete = false;
                while (!turnComplete)
                {
                    Console.Write("Enter move (or 'help', 'save', 'undo', 'redo'): ");
                    string? raw = Console.ReadLine();
                    if (raw == null) { Console.WriteLine(); Environment.Exit(0); }
                    raw = raw.Trim();
                    string input = raw.ToLower();
                    turnComplete = HandleHumanInput(input, raw);
                }
            }
        }
    }

    private bool HandleHumanInput(string lower, string original)
    {
        switch (lower)
        {
            case "help": ShowHelp(); return false;
            case "save": SaveGame(); return false;
            case "undo":
                if (!Undo()) Console.WriteLine("  Nothing to undo.");
                return true; // exit input loop; main loop will restart with correct player
            case "redo":
                if (!Redo()) Console.WriteLine("  Nothing to redo.");
                return true; // exit input loop; main loop will restart with correct player
            case "quit":
            case "exit":
                Console.WriteLine("Quitting game. Goodbye!");
                Environment.Exit(0);
                return false;
            default:
                return TryParseAndApplyMove(original);
        }
    }

    // ── Abstract hooks (must implement in each game) ──────────────────────────

    public abstract GameResult CheckGameOver();
    protected abstract bool TryParseAndApplyMove(string input);
    protected abstract void OnGameStart();
    public abstract void DisplayBoard();
    public abstract List<Move> GetValidMoves();
    public abstract void ApplyMove(Move move);
    public abstract void UndoMove(Move move);

    // ── Undo / Redo ────────────────────────────────────────────────────────────

    public bool Undo()
    {
        if (undoStack.Count == 0) return false;
        var move = undoStack.Pop();
        UndoMove(move);
        redoStack.Push(move);
        SwitchPlayer(); // ApplyMove advanced the turn; reverse it
        Console.WriteLine($"  Undone: {move}");
        DisplayBoard();
        return true;
    }

    public bool Redo()
    {
        if (redoStack.Count == 0) return false;
        var move = redoStack.Pop();
        ApplyMove(move);
        Console.WriteLine($"  Redone: {move}");
        DisplayBoard();
        return true;
    }

    /// <summary>When true, ApplyMove will not record to the undo stack (used for AI look-ahead).</summary>
    public bool SimulationMode { get; set; } = false;

    protected void RecordMove(Move move)
    {
        if (SimulationMode) return;
        undoStack.Push(move);
        redoStack.Clear(); // new move invalidates redo history
    }

    protected void SwitchPlayer() => currentPlayerIndex = (currentPlayerIndex + 1) % 2;

    /// <summary>
    /// Reverses a player switch — used by ComputerPlayer after simulating a move.
    /// </summary>
    public void UndoPlayerSwitch() => currentPlayerIndex = (currentPlayerIndex + 1) % 2;

    // ── Save / Load ────────────────────────────────────────────────────────────

    private void SaveGame()
    {
        Console.Write("Enter filename (without extension): ");
        string name = Console.ReadLine()?.Trim() ?? "savegame";
        Console.Write("Format: (1) txt  (2) json [default: 1]: ");
        string fmt = Console.ReadLine()?.Trim() ?? "1";
        bool useJson = fmt == "2";
        string path = name + (useJson ? ".json" : ".txt");

        var snapshot = BuildSnapshot();
        var saver = IO.GameSaverFactory.Create(useJson);
        saver.Save(snapshot, path);
        Console.WriteLine($"  Game saved to '{path}'.");
    }

    protected abstract GameSnapshot BuildSnapshot();
    public abstract void RestoreSnapshot(GameSnapshot snap);

    // ── Announcements ──────────────────────────────────────────────────────────

    private void AnnounceResult(GameResult result)
    {
        DisplayBoard();
        Console.WriteLine("\n══════════════════════════════");
        Console.WriteLine(result.Status switch
        {
            GameStatus.Player1Wins => $"🎉  {players[0].Name} WINS!",
            GameStatus.Player2Wins => $"🎉  {players[1].Name} WINS!",
            GameStatus.Draw        => "🤝  It's a DRAW!",
            _                      => ""
        });
        if (!string.IsNullOrEmpty(result.Message))
            Console.WriteLine($"    {result.Message}");
        Console.WriteLine("══════════════════════════════\n");
    }

    protected virtual void ShowHelp()
    {
        Console.WriteLine("""

  ╔══════════════════════════════════════╗
  ║           HELP MENU                  ║
  ╠══════════════════════════════════════╣
  ║  help  → Show this menu              ║
  ║  save  → Save current game           ║
  ║  undo  → Undo last move              ║
  ║  redo  → Redo last undone move       ║
  ║  quit  → Exit the game               ║
  ╚══════════════════════════════════════╝
""");
        ShowGameSpecificHelp();
    }

    protected virtual void ShowGameSpecificHelp() { }
}
