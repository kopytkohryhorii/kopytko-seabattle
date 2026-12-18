namespace SeaBattle.Logic.Game;

/// <summary>
/// Алгоритм розстановки кораблів на полі.
/// </summary>
public interface IFleetPlacer
{
    void PlaceFleet(Board board, FleetConfiguration fleet);
}
