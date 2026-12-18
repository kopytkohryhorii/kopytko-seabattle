namespace SeaBattle.Logic.Game;

/// <summary>
/// Ігрове поле 10×10 з кораблями одного гравця.
/// </summary>
public class Board : ITargetBoard
{
    public const int DefaultSize = 10;

    private readonly CellState[,] _cells;
    private readonly List<Ship> _ships = new();

    public Board(int size = DefaultSize)
    {
        if (size < 5)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Поле не може бути меншим за 5×5.");
        }

        Size = size;
        _cells = new CellState[size, size];
    }

    public int Size { get; }

    public IReadOnlyList<Ship> Ships => _ships;

    public bool AllShipsSunk => _ships.Count > 0 && _ships.All(s => s.IsSunk);

    public int ShipsAfloat => _ships.Count(s => !s.IsSunk);

    public CellState GetState(Coordinate coordinate)
    {
        EnsureInside(coordinate);
        return _cells[coordinate.Row, coordinate.Column];
    }

    public CellState GetVisibleState(Coordinate coordinate)
    {
        CellState state = GetState(coordinate);
        return state == CellState.Ship ? CellState.Empty : state;
    }

    /// <summary>
    /// Перевіряє, чи можна поставити корабель: він не виходить за межі поля
    /// і не торкається інших кораблів навіть кутами.
    /// </summary>
    public bool CanPlaceShip(Ship ship)
    {
        ArgumentNullException.ThrowIfNull(ship);

        foreach (Coordinate cell in ship.Cells)
        {
            if (!cell.IsInside(Size) || _cells[cell.Row, cell.Column] != CellState.Empty)
            {
                return false;
            }

            foreach (Coordinate neighbour in cell.GetSurrounding())
            {
                if (neighbour.IsInside(Size) && _cells[neighbour.Row, neighbour.Column] == CellState.Ship)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void PlaceShip(Ship ship)
    {
        if (!CanPlaceShip(ship))
        {
            throw new InvalidOperationException("Корабель не можна розмістити в цьому місці.");
        }

        _ships.Add(ship);
        foreach (Coordinate cell in ship.Cells)
        {
            _cells[cell.Row, cell.Column] = CellState.Ship;
        }
    }

    public void Clear()
    {
        _ships.Clear();
        Array.Clear(_cells);
    }

    /// <summary>
    /// Обробляє постріл суперника по клітинці.
    /// </summary>
    public ShotResult ReceiveShot(Coordinate coordinate)
    {
        EnsureInside(coordinate);

        switch (_cells[coordinate.Row, coordinate.Column])
        {
            case CellState.Empty:
                _cells[coordinate.Row, coordinate.Column] = CellState.Miss;
                return ShotResult.Miss;

            case CellState.Ship:
                Ship ship = _ships.First(s => s.Occupies(coordinate));
                ship.RegisterHit(coordinate);
                if (!ship.IsSunk)
                {
                    _cells[coordinate.Row, coordinate.Column] = CellState.Hit;
                    return ShotResult.Hit;
                }

                MarkSunk(ship);
                return ShotResult.Sunk;

            default:
                return ShotResult.AlreadyShot;
        }
    }

    /// <summary>
    /// Позначає потоплений корабель, а клітинки навколо нього як промахи,
    /// оскільки за правилами там не може бути інших кораблів.
    /// </summary>
    private void MarkSunk(Ship ship)
    {
        foreach (Coordinate cell in ship.Cells)
        {
            _cells[cell.Row, cell.Column] = CellState.Sunk;
        }

        foreach (Coordinate neighbour in ship.Cells.SelectMany(c => c.GetSurrounding()))
        {
            if (neighbour.IsInside(Size) && _cells[neighbour.Row, neighbour.Column] == CellState.Empty)
            {
                _cells[neighbour.Row, neighbour.Column] = CellState.Miss;
            }
        }
    }

    private void EnsureInside(Coordinate coordinate)
    {
        if (!coordinate.IsInside(Size))
        {
            throw new ArgumentOutOfRangeException(nameof(coordinate), $"Клітинка {coordinate} поза межами поля.");
        }
    }
}
