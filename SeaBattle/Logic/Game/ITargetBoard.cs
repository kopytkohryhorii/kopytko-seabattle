namespace SeaBattle.Logic.Game;

/// <summary>
/// Поле суперника так, як його бачить гравець: без розташування неушкоджених кораблів.
/// </summary>
public interface ITargetBoard
{
    int Size { get; }

    /// <summary>
    /// Повертає стан клітинки, приховуючи кораблі, у які ще не влучили.
    /// </summary>
    CellState GetVisibleState(Coordinate coordinate);
}
