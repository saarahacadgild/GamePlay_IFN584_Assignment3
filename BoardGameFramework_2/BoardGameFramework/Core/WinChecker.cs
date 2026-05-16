namespace BoardGameFramework.Core;

/// <summary>
/// Stateless utility for checking win conditions on a Board.
/// Used by multiple games (Strategy-like helper).
/// </summary>
public static class WinChecker
{
    /// <summary>
    /// Check if a symbol appears N times consecutively in any row, column, or diagonal.
    /// </summary>
    public static (bool wins, string reason) CheckConsecutive(Board board, string symbol, int inARow)
    {
        int rows = board.Rows;
        int cols = board.Cols;

        // Horizontal
        for (int r = 0; r < rows; r++)
            for (int c = 0; c <= cols - inARow; c++)
            {
                bool ok = true;
                for (int k = 0; k < inARow; k++)
                    if (board.GetCell(r, c + k).Symbol != symbol) { ok = false; break; }
                if (ok) return (true, $"Row {r + 1}, cols {c + 1}–{c + inARow}");
            }

        // Vertical
        for (int c = 0; c < cols; c++)
            for (int r = 0; r <= rows - inARow; r++)
            {
                bool ok = true;
                for (int k = 0; k < inARow; k++)
                    if (board.GetCell(r + k, c).Symbol != symbol) { ok = false; break; }
                if (ok) return (true, $"Col {c + 1}, rows {r + 1}–{r + inARow}");
            }

        // Diagonal ↘
        for (int r = 0; r <= rows - inARow; r++)
            for (int c = 0; c <= cols - inARow; c++)
            {
                bool ok = true;
                for (int k = 0; k < inARow; k++)
                    if (board.GetCell(r + k, c + k).Symbol != symbol) { ok = false; break; }
                if (ok) return (true, $"Diagonal ↘ from ({r + 1},{c + 1})");
            }

        // Diagonal ↙
        for (int r = 0; r <= rows - inARow; r++)
            for (int c = inARow - 1; c < cols; c++)
            {
                bool ok = true;
                for (int k = 0; k < inARow; k++)
                    if (board.GetCell(r + k, c - k).Symbol != symbol) { ok = false; break; }
                if (ok) return (true, $"Diagonal ↙ from ({r + 1},{c + 1})");
            }

        return (false, string.Empty);
    }

    /// <summary>
    /// Check if any line of <inARow> cells sums to <target> (for Numerical TTT).
    /// </summary>
    public static (bool wins, int[] line) CheckSum(Board board, int target, int inARow)
    {
        int rows = board.Rows;
        int cols = board.Cols;

        // Horizontal
        for (int r = 0; r < rows; r++)
            for (int c = 0; c <= cols - inARow; c++)
            {
                var cells = Enumerable.Range(0, inARow).Select(k => board.GetCell(r, c + k)).ToArray();
                if (cells.All(x => !x.IsEmpty) && cells.Sum(x => x.NumericValue) == target)
                    return (true, cells.Select(x => x.NumericValue).ToArray());
            }

        // Vertical
        for (int c = 0; c < cols; c++)
            for (int r = 0; r <= rows - inARow; r++)
            {
                var cells = Enumerable.Range(0, inARow).Select(k => board.GetCell(r + k, c)).ToArray();
                if (cells.All(x => !x.IsEmpty) && cells.Sum(x => x.NumericValue) == target)
                    return (true, cells.Select(x => x.NumericValue).ToArray());
            }

        // Diagonal ↘
        for (int r = 0; r <= rows - inARow; r++)
            for (int c = 0; c <= cols - inARow; c++)
            {
                var cells = Enumerable.Range(0, inARow).Select(k => board.GetCell(r + k, c + k)).ToArray();
                if (cells.All(x => !x.IsEmpty) && cells.Sum(x => x.NumericValue) == target)
                    return (true, cells.Select(x => x.NumericValue).ToArray());
            }

        // Diagonal ↙
        for (int r = 0; r <= rows - inARow; r++)
            for (int c = inARow - 1; c < cols; c++)
            {
                var cells = Enumerable.Range(0, inARow).Select(k => board.GetCell(r + k, c - k)).ToArray();
                if (cells.All(x => !x.IsEmpty) && cells.Sum(x => x.NumericValue) == target)
                    return (true, cells.Select(x => x.NumericValue).ToArray());
            }

        return (false, Array.Empty<int>());
    }
}
