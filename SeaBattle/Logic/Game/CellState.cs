namespace SeaBattle.Logic.Game;

/// <summary>
/// Стан клітинки ігрового поля.
/// </summary>
public enum CellState
{
    Empty,
    Ship,
    Miss,
    Hit,
    Sunk
}
