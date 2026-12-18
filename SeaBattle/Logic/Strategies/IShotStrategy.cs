using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Strategies;

/// <summary>
/// Алгоритм вибору клітинки для пострілу комп'ютера.
/// </summary>
public interface IShotStrategy
{
    Coordinate ChooseTarget(ITargetBoard enemyBoard);
}
