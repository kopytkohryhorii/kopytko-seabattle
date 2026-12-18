using SeaBattle.Logic.Players;

namespace SeaBattle.Logic.Game;

/// <summary>
/// Одна партія між користувачем та комп'ютером. Керує чергою ходів і визначає переможця.
/// </summary>
public class GameSession
{
    private readonly IFleetPlacer _fleetPlacer;
    private readonly FleetConfiguration _fleet;

    public GameSession(Player human, Player computer, IFleetPlacer fleetPlacer, FleetConfiguration fleet)
    {
        Human = human ?? throw new ArgumentNullException(nameof(human));
        Computer = computer ?? throw new ArgumentNullException(nameof(computer));
        _fleetPlacer = fleetPlacer ?? throw new ArgumentNullException(nameof(fleetPlacer));
        _fleet = fleet ?? throw new ArgumentNullException(nameof(fleet));

        _fleetPlacer.PlaceFleet(Human.Board, _fleet);
        _fleetPlacer.PlaceFleet(Computer.Board, _fleet);
        CurrentPlayer = Human;
    }

    public Player Human { get; }

    public Player Computer { get; }

    public Player CurrentPlayer { get; private set; }

    public Player? Winner { get; private set; }

    public bool IsFinished => Winner != null;

    public bool IsSurrendered { get; private set; }

    public bool HasStarted { get; private set; }

    /// <summary>
    /// Переставляє кораблі користувача. Дозволено лише до першого пострілу.
    /// </summary>
    public void RearrangeHumanFleet()
    {
        if (HasStarted)
        {
            throw new InvalidOperationException("Після початку гри кораблі переставляти не можна.");
        }

        _fleetPlacer.PlaceFleet(Human.Board, _fleet);
    }

    /// <summary>
    /// Виконує один постріл поточного гравця. Після влучання гравець стріляє ще раз,
    /// після промаху хід переходить до суперника.
    /// </summary>
    public TurnResult PlayTurn()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("Гру вже завершено.");
        }

        HasStarted = true;
        Player shooter = CurrentPlayer;
        Player opponent = GetOpponent(shooter);

        Coordinate? target = shooter.ChooseTarget(opponent.Board);
        if (target is null)
        {
            IsSurrendered = true;
            Winner = opponent;
            return new TurnResult(shooter, null, null);
        }

        ShotResult result = opponent.Board.ReceiveShot(target.Value);
        shooter.RegisterShot(result);

        if (opponent.Board.AllShipsSunk)
        {
            Winner = shooter;
        }
        else if (result == ShotResult.Miss)
        {
            CurrentPlayer = opponent;
        }

        return new TurnResult(shooter, target, result);
    }

    public Player GetOpponent(Player player)
    {
        if (ReferenceEquals(player, Human))
        {
            return Computer;
        }

        if (ReferenceEquals(player, Computer))
        {
            return Human;
        }

        throw new ArgumentException("Гравець не бере участі в цій партії.", nameof(player));
    }
}
