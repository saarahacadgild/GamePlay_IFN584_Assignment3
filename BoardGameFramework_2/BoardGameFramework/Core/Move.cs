namespace BoardGameFramework.Core;

/// <summary>
/// Abstract base for all moves. Captures everything needed to apply/undo a move.
/// </summary>
public abstract class Move
{
    public int Row { get; set; }
    public int Col { get; set; }

    protected Move(int row, int col)
    {
        Row = row;
        Col = col;
    }

    public abstract string Serialize();
    public abstract override string ToString();
}

/// <summary>
/// A move placing a symbol (X/O) at a position.
/// </summary>
public class SymbolMove : Move
{
    public string Symbol { get; set; }

    public SymbolMove(int row, int col, string symbol) : base(row, col)
    {
        Symbol = symbol;
    }

    public override string Serialize() => $"Symbol:{Row},{Col},{Symbol}";
    public override string ToString() => $"Symbol '{Symbol}' at ({Row + 1},{Col + 1})";
}

/// <summary>
/// A move placing a number at a position (Numerical Tic-Tac-Toe).
/// </summary>
public class NumberMove : Move
{
    public int Number { get; set; }

    public NumberMove(int row, int col, int number) : base(row, col)
    {
        Number = number;
    }

    public override string Serialize() => $"Number:{Row},{Col},{Number}";
    public override string ToString() => $"Number {Number} at ({Row + 1},{Col + 1})";
}

/// <summary>
/// A move that also records the board index (for multi-board games like Notakto).
/// </summary>
public class MultiboardMove : Move
{
    public int BoardIndex { get; set; }
    public string Symbol { get; set; }

    public MultiboardMove(int boardIndex, int row, int col, string symbol) : base(row, col)
    {
        BoardIndex = boardIndex;
        Symbol = symbol;
    }

    public override string Serialize() => $"Multiboard:{BoardIndex},{Row},{Col},{Symbol}";
    public override string ToString() => $"'{Symbol}' at Board {BoardIndex + 1}, ({Row + 1},{Col + 1})";
}

/// <summary>
/// A move for column-drop games (Connect Four). Gravity determines the row.
/// </summary>
public class DropMove : Move
{
    public string Symbol { get; set; }

    public DropMove(int row, int col, string symbol) : base(row, col)
    {
        Symbol = symbol;
    }

    public override string Serialize() => $"Drop:{Row},{Col},{Symbol}";
    public override string ToString() => $"Drop '{Symbol}' in column {Col + 1} (row {Row + 1})";
}
