using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Strategies;

/// <summary>
/// Легкий рівень: постріл у випадкову клітинку, куди ще не стріляли.
/// </summary>
public class RandomShotStrategy : IShotStrategy
{
    public RandomShotStrategy(Random random)
    {
        Random = random ?? throw new ArgumentNullException(nameof(random));
    }

    protected Random Random { get; }

    public virtual Coordinate ChooseTarget(ITargetBoard enemyBoard)
    {
        ArgumentNullException.ThrowIfNull(enemyBoard);
        return PickRandom(GetUnexploredCells(enemyBoard).ToList());
    }

    protected static IEnumerable<Coordinate> GetUnexploredCells(ITargetBoard board)
    {
        for (int row = 0; row < board.Size; row++)
        {
            for (int column = 0; column < board.Size; column++)
            {
                var cell = new Coordinate(row, column);
                if (board.GetVisibleState(cell) == CellState.Empty)
                {
                    yield return cell;
                }
            }
        }
    }

    protected Coordinate PickRandom(IReadOnlyList<Coordinate> cells)
    {
        if (cells.Count == 0)
        {
            throw new InvalidOperationException("На полі не залишилося клітинок для пострілу.");
        }

        return cells[Random.Next(cells.Count)];
    }
}
