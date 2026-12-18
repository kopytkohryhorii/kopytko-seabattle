namespace SeaBattle.Logic.Game;

/// <summary>
/// Склад флоту: розміри кораблів, які потрібно розставити на полі.
/// </summary>
public class FleetConfiguration
{
    public FleetConfiguration(IEnumerable<int> shipSizes)
    {
        ArgumentNullException.ThrowIfNull(shipSizes);

        ShipSizes = shipSizes.OrderByDescending(s => s).ToList();
        if (ShipSizes.Count == 0 || ShipSizes.Any(s => s <= 0))
        {
            throw new ArgumentException("Флот має містити хоча б один корабель додатного розміру.", nameof(shipSizes));
        }
    }

    public IReadOnlyList<int> ShipSizes { get; }

    /// <summary>
    /// Класичний флот: один чотирипалубний, два трипалубні, три двопалубні та чотири однопалубні кораблі.
    /// </summary>
    public static FleetConfiguration Classic { get; } = new(new[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 });
}
