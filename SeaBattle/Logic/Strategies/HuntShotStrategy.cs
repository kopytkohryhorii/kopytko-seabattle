using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Strategies;

/// <summary>
/// Звичайний рівень: після влучання добиває пошкоджений корабель,
/// а в режимі пошуку стріляє в шаховому порядку.
/// </summary>
public class HuntShotStrategy : RandomShotStrategy
{
    public HuntShotStrategy(Random random)
        : base(random)
    {
    }

    public override Coordinate ChooseTarget(ITargetBoard enemyBoard)
    {
        ArgumentNullException.ThrowIfNull(enemyBoard);

        List<Coordinate> targets = GetFinishingTargets(enemyBoard);
        if (targets.Count > 0)
        {
            return PickRandom(targets);
        }

        // Найменший корабель займає дві клітинки, тому для пошуку достатньо половини поля.
        List<Coordinate> unexplored = GetUnexploredCells(enemyBoard).ToList();
        List<Coordinate> checkerboard = unexplored.Where(c => (c.Row + c.Column) % 2 == 0).ToList();
        return PickRandom(checkerboard.Count > 0 ? checkerboard : unexplored);
    }

    /// <summary>
    /// Шукає клітинки для добивання пошкодженого, але ще не потопленого корабля.
    /// </summary>
    private static List<Coordinate> GetFinishingTargets(ITargetBoard board)
    {
        List<Coordinate> hits = new();
        for (int row = 0; row < board.Size; row++)
        {
            for (int column = 0; column < board.Size; column++)
            {
                var cell = new Coordinate(row, column);
                if (board.GetVisibleState(cell) == CellState.Hit)
                {
                    hits.Add(cell);
                }
            }
        }

        if (hits.Count == 0)
        {
            return new List<Coordinate>();
        }

        IEnumerable<Coordinate> candidates;
        bool sameRow = hits.Count > 1 && hits.All(h => h.Row == hits[0].Row);
        bool sameColumn = hits.Count > 1 && hits.All(h => h.Column == hits[0].Column);

        if (sameRow)
        {
            // Кілька влучань в одному рядку: корабель горизонтальний, продовжуємо лінію з обох кінців.
            int row = hits[0].Row;
            candidates = new[]
            {
                new Coordinate(row, hits.Min(h => h.Column) - 1),
                new Coordinate(row, hits.Max(h => h.Column) + 1)
            };
        }
        else if (sameColumn)
        {
            int column = hits[0].Column;
            candidates = new[]
            {
                new Coordinate(hits.Min(h => h.Row) - 1, column),
                new Coordinate(hits.Max(h => h.Row) + 1, column)
            };
        }
        else
        {
            candidates = hits.SelectMany(h => h.GetOrthogonalNeighbours());
        }

        return candidates
            .Where(c => c.IsInside(board.Size) && board.GetVisibleState(c) == CellState.Empty)
            .Distinct()
            .ToList();
    }
}
