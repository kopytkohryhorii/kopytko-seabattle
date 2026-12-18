using SeaBattle.Logic.Game;
using SeaBattle.Logic.Players;

namespace SeaBattle.Tests;

/// <summary>
/// Розставляє кораблі в заздалегідь відомих місцях, щоб результати тестів були передбачуваними.
/// Кожен корабель стоїть на окремому парному рядку, починаючи з першого стовпця.
/// </summary>
public class FixedFleetPlacer : IFleetPlacer
{
    public void PlaceFleet(Board board, FleetConfiguration fleet)
    {
        board.Clear();
        int row = 0;
        int column = 0;
        foreach (int size in fleet.ShipSizes)
        {
            if (column + size > board.Size)
            {
                row += 2;
                column = 0;
            }

            board.PlaceShip(new Ship(new Coordinate(row, column), size, Orientation.Horizontal));
            column += size + 1;
        }
    }
}

/// <summary>
/// Гравець, який стріляє за наперед заданим списком клітинок.
/// </summary>
public class ScriptedPlayer : Player
{
    private readonly Queue<Coordinate?> _targets;

    public ScriptedPlayer(string name, IEnumerable<Coordinate?> targets)
        : base(name, new Board())
    {
        _targets = new Queue<Coordinate?>(targets);
    }

    public override Coordinate? ChooseTarget(ITargetBoard enemyBoard)
    {
        return _targets.Dequeue();
    }
}

/// <summary>
/// Імітація введення користувача для тестів сервісу.
/// </summary>
public class StubTargetInput : ITargetInput
{
    public Coordinate? RequestTarget(ITargetBoard enemyBoard) => null;
}
