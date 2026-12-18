namespace SeaBattle.Logic.Game;

/// <summary>
/// Корабель, що займає кілька клітинок поля в один ряд.
/// </summary>
public class Ship
{
    private readonly List<Coordinate> _cells;
    private readonly HashSet<Coordinate> _hitCells = new();

    public Ship(Coordinate start, int size, Orientation orientation)
    {
        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Розмір корабля має бути додатним.");
        }

        Size = size;
        Orientation = orientation;
        _cells = new List<Coordinate>(size);
        for (int i = 0; i < size; i++)
        {
            _cells.Add(orientation == Orientation.Horizontal
                ? new Coordinate(start.Row, start.Column + i)
                : new Coordinate(start.Row + i, start.Column));
        }
    }

    public int Size { get; }

    public Orientation Orientation { get; }

    public IReadOnlyList<Coordinate> Cells => _cells;

    public bool IsSunk => _hitCells.Count == Size;

    public bool Occupies(Coordinate coordinate)
    {
        return _cells.Contains(coordinate);
    }

    /// <summary>
    /// Фіксує влучання в клітинку корабля.
    /// </summary>
    public void RegisterHit(Coordinate coordinate)
    {
        if (!Occupies(coordinate))
        {
            throw new ArgumentException("Корабель не займає цю клітинку.", nameof(coordinate));
        }

        _hitCells.Add(coordinate);
    }
}
