namespace SeaBattle.Logic.Game;

/// <summary>
/// Координата клітинки поля: стовпець (A–J) і рядок (1–10).
/// </summary>
public readonly record struct Coordinate(int Row, int Column)
{
    public const string ColumnLetters = "ABCDEFGHIJ";

    public bool IsInside(int size)
    {
        return Row >= 0 && Row < size && Column >= 0 && Column < size;
    }

    /// <summary>
    /// Повертає сусідні клітинки, включно з діагональними.
    /// </summary>
    public IEnumerable<Coordinate> GetSurrounding()
    {
        for (int dr = -1; dr <= 1; dr++)
        {
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr != 0 || dc != 0)
                {
                    yield return new Coordinate(Row + dr, Column + dc);
                }
            }
        }
    }

    /// <summary>
    /// Повертає чотири сусідні клітинки по горизонталі та вертикалі.
    /// </summary>
    public IEnumerable<Coordinate> GetOrthogonalNeighbours()
    {
        yield return new Coordinate(Row - 1, Column);
        yield return new Coordinate(Row + 1, Column);
        yield return new Coordinate(Row, Column - 1);
        yield return new Coordinate(Row, Column + 1);
    }

    /// <summary>
    /// Перетворює текст на зразок «B7» на координату.
    /// </summary>
    public static bool TryParse(string? text, int size, out Coordinate coordinate)
    {
        coordinate = default;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string value = text.Trim().ToUpperInvariant();
        if (value.Length < 2)
        {
            return false;
        }

        int column = ColumnLetters.IndexOf(value[0]);
        if (column < 0 || !int.TryParse(value.AsSpan(1), out int rowNumber))
        {
            return false;
        }

        coordinate = new Coordinate(rowNumber - 1, column);
        return coordinate.IsInside(size);
    }

    public override string ToString()
    {
        return $"{ColumnLetters[Column]}{Row + 1}";
    }
}
