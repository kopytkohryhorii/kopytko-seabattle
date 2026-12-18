using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Players;

/// <summary>
/// Гравець-людина: ходи надходять від рівня взаємодії з користувачем.
/// </summary>
public class HumanPlayer : Player
{
    private readonly ITargetInput _input;

    public HumanPlayer(string name, Board board, ITargetInput input)
        : base(name, board)
    {
        _input = input ?? throw new ArgumentNullException(nameof(input));
    }

    public override Coordinate? ChooseTarget(ITargetBoard enemyBoard)
    {
        return _input.RequestTarget(enemyBoard);
    }
}
