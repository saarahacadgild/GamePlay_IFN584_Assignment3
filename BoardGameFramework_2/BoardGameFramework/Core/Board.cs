namespace BoardGameFramework.Core;

/// <summary>
/// Represents the state of a single cell on a board.
/// </summary>
public class Cell
{
    public string Symbol { get; set; } = ".";
    public int NumericValue { get; set; } = 0;
    public bool IsEmpty => Symbol == ".";

    public Cell Clone() => new Cell { Symbol = Symbol, NumericValue = NumericValue };
    public override string ToString() => Symbol;
}

/// <summary>
/// Abstract base class for all game boards.
/// Provides a 2D grid and common operations.
/// </summary>
public abstract class Board
{
    protected Cell[,] grid;
    public int Rows { get; protected set; }
    public int Cols { get; protected set; }

    protected Board(int rows, int cols)
    {
        Rows = rows;
        Cols = cols;
        grid = new Cell[rows, cols];
        InitializeGrid();
    }

    protected void InitializeGrid()
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                grid[r, c] = new Cell();
    }

    public Cell GetCell(int row, int col) => grid[row, col];

    public void SetCell(int row, int col, string symbol, int numericValue = 0)
    {
        grid[row, col].Symbol = symbol;
        grid[row, col].NumericValue = numericValue;
    }

    public bool IsValidPosition(int row, int col) =>
        row >= 0 && row < Rows && col >= 0 && col < Cols;

    public bool IsCellEmpty(int row, int col) => grid[row, col].IsEmpty;

    public bool IsFull()
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                if (grid[r, c].IsEmpty) return false;
        return true;
    }

    public abstract Board Clone();

    public abstract void Display();

    /// <summary>
    /// Serialize the board to a string for saving.
    /// </summary>
    public virtual string Serialize()
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"{Rows},{Cols}");
        for (int r = 0; r < Rows; r++)
        {
            var cells = new List<string>();
            for (int c = 0; c < Cols; c++)
                cells.Add($"{grid[r, c].Symbol}:{grid[r, c].NumericValue}");
            sb.AppendLine(string.Join("|", cells));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Deserialize board state from a string.
    /// </summary>
    public virtual void Deserialize(string data)
    {
        var lines = data.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        int lineIdx = 1; // skip dimensions line
        for (int r = 0; r < Rows && lineIdx < lines.Length; r++, lineIdx++)
        {
            var cells = lines[lineIdx].Split('|');
            for (int c = 0; c < Cols && c < cells.Length; c++)
            {
                var parts = cells[c].Split(':');
                grid[r, c].Symbol = parts[0];
                grid[r, c].NumericValue = parts.Length > 1 ? int.Parse(parts[1]) : 0;
            }
        }
    }
}

/// <summary>
/// Standard single rectangular board used by most games.
/// </summary>
public class StandardBoard : Board
{
    public StandardBoard(int rows, int cols) : base(rows, cols) { }

    public override Board Clone()
    {
        var clone = new StandardBoard(Rows, Cols);
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                clone.grid[r, c] = grid[r, c].Clone();
        return clone;
    }

    public override void Display()
    {
        // Column headers for larger boards
        if (Cols > 9)
        {
            Console.Write("    ");
            for (int c = 0; c < Cols; c++)
                Console.Write($"{(char)('A' + c),3}");
            Console.WriteLine();
        }

        for (int r = 0; r < Rows; r++)
        {
            if (Cols > 9)
                Console.Write($"{r + 1,3} ");
            
            for (int c = 0; c < Cols; c++)
            {
                string sym = grid[r, c].Symbol;
                if (Cols <= 9)
                {
                    if (c > 0) Console.Write(" | ");
                    Console.Write($"{sym,2}");
                }
                else
                {
                    Console.Write($"{sym,3}");
                }
            }
            Console.WriteLine();

            // Row separator for small boards
            if (Cols <= 9 && r < Rows - 1)
            {
                Console.Write("---");
                for (int c = 1; c < Cols; c++) Console.Write("+----");
                Console.WriteLine();
            }
        }
    }
}
