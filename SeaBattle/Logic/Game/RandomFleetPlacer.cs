namespace SeaBattle.Logic.Game;

/// <summary>
/// Розставляє кораблі у випадкових місцях з дотриманням правил.
/// </summary>
public class RandomFleetPlacer : IFleetPlacer
{
    private const int MaxAttemptsPerShip = 500;

    private readonly Random _random;

    public RandomFleetPlacer(Random random)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public void PlaceFleet(Board board, FleetConfiguration fleet)
    {
        ArgumentNullException.ThrowIfNull(board);
        ArgumentNullException.ThrowIfNull(fleet);

        // Якщо невдало поставлені кораблі не залишили місця для наступних, розстановка починається спочатку.
        while (true)
        {
            board.Clear();
            if (fleet.ShipSizes.All(size => TryPlaceShip(board, size)))
            {
                return;
            }
        }
    }

    private bool TryPlaceShip(Board board, int size)
    {
        for (int attempt = 0; attempt < MaxAttemptsPerShip; attempt++)
        {
            var orientation = _random.Next(2) == 0 ? Orientation.Horizontal : Orientation.Vertical;
            var start = new Coordinate(_random.Next(board.Size), _random.Next(board.Size));
            var ship = new Ship(start, size, orientation);

            if (board.CanPlaceShip(ship))
            {
                board.PlaceShip(ship);
                return true;
            }
        }

        return false;
    }
}
