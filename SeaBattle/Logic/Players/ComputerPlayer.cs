using SeaBattle.Logic.Game;
using SeaBattle.Logic.Strategies;

namespace SeaBattle.Logic.Players;

/// <summary>
/// Комп'ютерний суперник. Спосіб вибору клітинки задається стратегією.
/// </summary>
public class ComputerPlayer : Player
{
    private readonly IShotStrategy _strategy;

    public ComputerPlayer(string name, Board board, IShotStrategy strategy)
        : base(name, board)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public override Coordinate? ChooseTarget(ITargetBoard enemyBoard)
    {
        return _strategy.ChooseTarget(enemyBoard);
    }
}
