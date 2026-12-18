using SeaBattle.Data.Entities;
using SeaBattle.Data.Repositories;
using SeaBattle.Logic.Game;
using SeaBattle.Logic.Models;
using SeaBattle.Logic.Players;
using SeaBattle.Logic.Strategies;

namespace SeaBattle.Logic.Services;

/// <summary>
/// Створює партії, підбиває їхні підсумки, оновлює рейтинг та історію ігор.
/// </summary>
public class GameService : IGameService
{
    private readonly IUserRepository _users;
    private readonly IGameRecordRepository _records;
    private readonly IRatingCalculator _ratingCalculator;
    private readonly IFleetPlacer _fleetPlacer;
    private readonly Random _random;
    private readonly Dictionary<GameSession, Difficulty> _activeGames = new();

    public GameService(IUserRepository users, IGameRecordRepository records,
        IRatingCalculator ratingCalculator, IFleetPlacer fleetPlacer, Random random)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _records = records ?? throw new ArgumentNullException(nameof(records));
        _ratingCalculator = ratingCalculator ?? throw new ArgumentNullException(nameof(ratingCalculator));
        _fleetPlacer = fleetPlacer ?? throw new ArgumentNullException(nameof(fleetPlacer));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public GameSession StartGame(int userId, Difficulty difficulty, ITargetInput input)
    {
        User user = GetUser(userId);

        var human = new HumanPlayer(user.Login, new Board(), input);
        var computer = new ComputerPlayer("Комп'ютер", new Board(), CreateStrategy(difficulty));
        var session = new GameSession(human, computer, _fleetPlacer, FleetConfiguration.Classic);

        _activeGames[session] = difficulty;
        return session;
    }

    public GameSummary FinishGame(int userId, GameSession session)
    {
        ArgumentNullException.ThrowIfNull(session);

        if (!session.IsFinished)
        {
            throw new InvalidOperationException("Партію ще не завершено.");
        }

        if (!_activeGames.Remove(session, out Difficulty difficulty))
        {
            throw new InvalidOperationException("Ця партія не була розпочата через сервіс або вже збережена.");
        }

        User user = GetUser(userId);
        GameOutcome outcome = session.IsSurrendered
            ? GameOutcome.Surrender
            : ReferenceEquals(session.Winner, session.Human) ? GameOutcome.Win : GameOutcome.Loss;

        Player human = session.Human;
        int ratingBefore = user.Rating;
        user.ChangeRating(_ratingCalculator.Calculate(outcome, difficulty, human.Accuracy));
        int actualChange = user.Rating - ratingBefore;
        _users.Update(user);

        var record = new GameRecord(user.Id, DateTime.Now, difficulty, outcome,
            human.ShotsFired, human.Hits, actualChange, user.Rating);
        _records.Add(record);

        return new GameSummary(outcome, human.ShotsFired, human.Hits, actualChange, user.Rating);
    }

    public IReadOnlyList<GameHistoryItem> GetHistory(int userId)
    {
        return _records.GetByUserId(userId)
            .Select(r => new GameHistoryItem(r.PlayedAt, r.Difficulty, r.Outcome,
                r.ShotsFired, r.Hits, r.RatingChange, r.RatingAfter))
            .ToList();
    }

    /// <summary>
    /// Обирає стратегію комп'ютера відповідно до рівня складності.
    /// </summary>
    private IShotStrategy CreateStrategy(Difficulty difficulty)
    {
        return difficulty switch
        {
            Difficulty.Easy => new RandomShotStrategy(_random),
            Difficulty.Normal => new HuntShotStrategy(_random),
            _ => throw new ArgumentOutOfRangeException(nameof(difficulty))
        };
    }

    private User GetUser(int userId)
    {
        return _users.GetById(userId)
            ?? throw new InvalidOperationException($"Користувача з ідентифікатором {userId} не знайдено.");
    }
}
