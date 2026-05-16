using BoardGameFramework.Core;
using BoardGameFramework.IO;

namespace BoardGameFramework.Games;

/// <summary>
/// Factory that creates Game instances from user selections or saved snapshots.
/// Encapsulates all game-creation logic in one place (Factory pattern).
/// </summary>
public static class GameFactory
{
    /// <summary>
    /// Interactively prompt the user to select and configure a game.
    /// </summary>
    public static Game CreateFromUserInput()
    {
        Console.WriteLine("""

  ╔══════════════════════════════════════════╗
  ║         SELECT A GAME                    ║
  ╠══════════════════════════════════════════╣
  ║  1. Tic-Tac-Toe                          ║
  ║  2. Numerical Tic-Tac-Toe               ║
  ║  3. Notakto (Misère Tic-Tac-Toe)        ║
  ║  4. Gomoku (Five in a Row)              ║
  ║  5. Connect Four                         ║
  ╚══════════════════════════════════════════╝
""");
        int gameChoice = ReadInt("Enter game number (1–5): ", 1, 5);

        Console.WriteLine("""

  Game mode:
    1. Human vs Human
    2. Human vs Computer
    3. Computer vs Human
""");
        int modeChoice = ReadInt("Enter mode (1–3): ", 1, 3);
        var mode = modeChoice switch
        {
            1 => GameMode.HumanVsHuman,
            2 => GameMode.HumanVsComputer,
            3 => GameMode.ComputerVsHuman,
            _ => GameMode.HumanVsHuman
        };

        var (p1, p2) = CreatePlayers(mode, gameChoice);

        return gameChoice switch
        {
            1 => new TicTacToeGame(p1, p2, mode, 3),          // fixed: 3×3
            2 => new NumericalTicTacToeGame(p1, p2, mode, 3), // fixed: 3×3
            3 => new NotaktoGame(p1, p2, mode),                // fixed: 3×3, 3 boards
            4 => new GomokuGame(p1, p2, mode, 15),             // fixed: 15×15
            5 => new ConnectFourGame(p1, p2, mode),            // fixed: 6×7
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    /// <summary>
    /// Restore a game from a saved snapshot file.
    /// </summary>
    public static Game CreateFromSnapshot(GameSnapshot snap)
    {
        var mode = snap.Mode;
        snap.ExtraData.TryGetValue("P1Name", out var p1Name);
        snap.ExtraData.TryGetValue("P2Name", out var p2Name);
        snap.ExtraData.TryGetValue("P1Symbol", out var p1Sym);
        snap.ExtraData.TryGetValue("P2Symbol", out var p2Sym);

        p1Name ??= "Player 1";
        p2Name ??= "Player 2";
        p1Sym ??= "X";
        p2Sym ??= "O";

        var (p1, p2) = BuildPlayersFromMode(mode, p1Name, p2Name, p1Sym, p2Sym);

        Game game = snap.GameType switch
        {
            "TicTacToe" => new TicTacToeGame(p1, p2, mode,
                snap.ExtraData.TryGetValue("BoardSize", out var bs) ? int.Parse(bs) : 3),
            "NumericalTicTacToe" => new NumericalTicTacToeGame(p1, p2, mode,
                snap.ExtraData.TryGetValue("BoardSize", out var bs2) ? int.Parse(bs2) : 3),
            "Notakto" => new NotaktoGame(p1, p2, mode),
            "Gomoku" => new GomokuGame(p1, p2, mode,
                snap.ExtraData.TryGetValue("BoardSize", out var bs3) ? int.Parse(bs3) : 15),
            "ConnectFour" => new ConnectFourGame(p1, p2, mode),
            _ => throw new InvalidDataException($"Unknown game type: {snap.GameType}")
        };

        game.RestoreSnapshot(snap);
        return game;
    }

    // ── Private helpers ───────────────────────────────────────────────────────

    private static (Player p1, Player p2) CreatePlayers(GameMode mode, int gameChoice)
    {
        // Assign default symbols per game
        string sym1 = "X", sym2 = "O";
        if (gameChoice == 2) { sym1 = "P1"; sym2 = "P2"; }

        Console.Write($"\n  Player 1 name (default 'Player 1'): ");
        string? n1 = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(n1)) n1 = "Player 1";

        Player p1 = mode == GameMode.ComputerVsHuman
            ? new ComputerPlayer(n1, sym1)
            : new HumanPlayer(n1, sym1);

        string? n2;
        if (mode == GameMode.HumanVsHuman)
        {
            Console.Write($"  Player 2 name (default 'Player 2'): ");
            n2 = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(n2)) n2 = "Player 2";
            return (p1, new HumanPlayer(n2, sym2));
        }

        Console.Write($"  Computer name (default 'Computer'): ");
        n2 = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(n2)) n2 = "Computer";

        Player p2 = mode == GameMode.HumanVsComputer
            ? new ComputerPlayer(n2, sym2)
            : new HumanPlayer(n2, sym2);

        return (p1, p2);
    }

    private static (Player p1, Player p2) BuildPlayersFromMode(
        GameMode mode, string n1, string n2, string s1, string s2)
    {
        Player p1 = mode == GameMode.ComputerVsHuman
            ? new ComputerPlayer(n1, s1) : new HumanPlayer(n1, s1);
        Player p2 = mode == GameMode.HumanVsComputer
            ? new ComputerPlayer(n2, s2) : new HumanPlayer(n2, s2);
        return (p1, p2);
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine()?.Trim(), out int v) && v >= min && v <= max)
                return v;
            Console.WriteLine($"  Please enter a number between {min} and {max}.");
        }
    }
}
