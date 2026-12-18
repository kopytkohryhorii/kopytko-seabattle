using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Players;

/// <summary>
/// Джерело ходів користувача. Реалізується на рівні інтерфейсу, тому логіка гри не залежить від консолі.
/// </summary>
public interface ITargetInput
{
    /// <summary>
    /// Повертає обрану клітинку або null, якщо користувач вирішив здатися.
    /// </summary>
    Coordinate? RequestTarget(ITargetBoard enemyBoard);
}
