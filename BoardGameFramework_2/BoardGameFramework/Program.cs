using BoardGameFramework.Core;
using BoardGameFramework.Games;
using BoardGameFramework.IO;

/// <summary>
/// Entry point. Displays the main menu and orchestrates game creation/loading.
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        ShowWelcomeBanner();

        bool keepPlaying = true;
        while (keepPlaying)
        {
            keepPlaying = RunMainMenu();
        }

        Console.WriteLine("\n  Thank you for playing! Goodbye.\n");
    }

    static void ShowWelcomeBanner()
    {
        Console.WriteLine("""

  ╔══════════════════════════════════════════════════════╗
  ║         TWO-PLAYER BOARD GAME FRAMEWORK              ║
  ║   Tic-Tac-Toe · Numerical TTT · Notakto              ║
  ║   Gomoku · Connect Four                              ║
  ╚══════════════════════════════════════════════════════╝
""");
    }

    static bool RunMainMenu()
    {
        Console.WriteLine("""
  MAIN MENU
  ─────────────────────────────────
  1. Start a new game
  2. Load a saved game
  3. Exit
""");
        Console.Write("  Your choice: ");
        string? choice = Console.ReadLine()?.Trim();

        switch (choice)
        {
            case "1":
                PlayNewGame();
                return AskPlayAgain();

            case "2":
                if (TryLoadAndPlayGame())
                    return AskPlayAgain();
                return true;

            case "3":
                return false;

            default:
                Console.WriteLine("  Invalid choice. Please enter 1, 2, or 3.\n");
                return true;
        }
    }

    static void PlayNewGame()
    {
        try
        {
            var game = GameFactory.CreateFromUserInput();
            game.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n  Error during game: {ex.Message}");
        }
    }

    static bool TryLoadAndPlayGame()
    {
        Console.Write("  Enter save file path (e.g. mygame.txt or mygame.json): ");
        string? path = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(path) || !File.Exists(path))
        {
            Console.WriteLine("  File not found.\n");
            return false;
        }

        try
        {
            var saver = GameSaverFactory.CreateFromPath(path);
            var snapshot = saver.Load(path);
            var game = GameFactory.CreateFromSnapshot(snapshot);
            Console.WriteLine($"  Game loaded from '{path}'.");
            game.Play();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Failed to load game: {ex.Message}\n");
            return false;
        }
    }

    static bool AskPlayAgain()
    {
        Console.Write("\n  Play again? (y/n): ");
        string? ans = Console.ReadLine()?.Trim().ToLower();
        Console.WriteLine();
        return ans == "y" || ans == "yes";
    }
}
