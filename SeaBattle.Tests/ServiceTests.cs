using SeaBattle.Data;
using SeaBattle.Data.Entities;
using SeaBattle.Data.Repositories;
using SeaBattle.Data.Storage;
using SeaBattle.Logic.Game;
using SeaBattle.Logic.Models;
using SeaBattle.Logic.Services;

namespace SeaBattle.Tests;

public class ServiceTests
{
    private readonly UserRepository _users;
    private readonly GameRecordRepository _records;
    private readonly UserService _userService;
    private readonly GameService _gameService;

    public ServiceTests()
    {
        var context = new DataContext(new InMemoryStorage());
        _users = new UserRepository(context);
        _records = new GameRecordRepository(context);
        _userService = new UserService(_users, _records, new Sha256PasswordHasher());
        _gameService = new GameService(_users, _records, new RatingCalculator(),
            new FixedFleetPlacer(), new Random(1));
    }

    [Fact]
    public void Register_NewUser_SavesHashedPassword()
    {
        OperationResult<UserProfile> result = _userService.Register("player_1", "secret");

        Assert.True(result.IsSuccess);
        User saved = _users.GetByLogin("player_1")!;
        Assert.NotEqual("secret", saved.PasswordHash);
        Assert.Equal(User.InitialRating, saved.Rating);
    }

    [Fact]
    public void Register_DuplicateLogin_Fails()
    {
        _userService.Register("player", "1234");

        OperationResult<UserProfile> result = _userService.Register("PLAYER", "5678");

        Assert.False(result.IsSuccess);
    }

    [Theory]
    [InlineData("ab", "1234")]
    [InlineData("гравець", "1234")]
    [InlineData("player", "12")]
    public void Register_InvalidData_Fails(string login, string password)
    {
        Assert.False(_userService.Register(login, password).IsSuccess);
    }

    [Fact]
    public void Login_ChecksPassword()
    {
        _userService.Register("player", "1234");

        Assert.False(_userService.Login("player", "0000").IsSuccess);
        Assert.True(_userService.Login("player", "1234").IsSuccess);
        Assert.False(_userService.Login("nobody", "1234").IsSuccess);
    }

    [Fact]
    public void FinishGame_Surrender_UpdatesRatingAndHistory()
    {
        int userId = _userService.Register("player", "1234").Value!.Id;
        GameSession session = _gameService.StartGame(userId, Difficulty.Normal, new StubTargetInput());
        session.PlayTurn();

        GameSummary summary = _gameService.FinishGame(userId, session);

        Assert.Equal(GameOutcome.Surrender, summary.Outcome);
        Assert.Equal(User.InitialRating + RatingCalculator.SurrenderPoints, summary.NewRating);
        Assert.Single(_gameService.GetHistory(userId));
        Assert.Equal(1, _userService.GetProfile(userId).GamesPlayed);
    }

    [Fact]
    public void FinishGame_SameSessionTwice_Throws()
    {
        int userId = _userService.Register("player", "1234").Value!.Id;
        GameSession session = _gameService.StartGame(userId, Difficulty.Easy, new StubTargetInput());
        session.PlayTurn();
        _gameService.FinishGame(userId, session);

        Assert.Throws<InvalidOperationException>(() => _gameService.FinishGame(userId, session));
    }

    [Fact]
    public void ChangeRating_NeverBelowZero()
    {
        var user = new User("player", "hash", "salt");

        user.ChangeRating(-1000);

        Assert.Equal(0, user.Rating);
    }

    [Theory]
    [InlineData(GameOutcome.Win, Difficulty.Easy, 0.3, 20)]
    [InlineData(GameOutcome.Win, Difficulty.Normal, 0.6, 35)]
    [InlineData(GameOutcome.Loss, Difficulty.Easy, 0.6, -15)]
    [InlineData(GameOutcome.Loss, Difficulty.Normal, 0.1, -10)]
    [InlineData(GameOutcome.Surrender, Difficulty.Normal, 0.9, -20)]
    public void RatingCalculator_ReturnsExpectedChange(GameOutcome outcome, Difficulty difficulty,
        double accuracy, int expected)
    {
        Assert.Equal(expected, new RatingCalculator().Calculate(outcome, difficulty, accuracy));
    }

    [Fact]
    public void JsonFileStorage_SavesAndLoadsData()
    {
        string path = Path.Combine(Path.GetTempPath(), $"seabattle_test_{Guid.NewGuid():N}.json");
        try
        {
            var context = new DataContext(new JsonFileStorage(path));
            new UserRepository(context).Add(new User("player", "hash", "salt"));
            new GameRecordRepository(context).Add(
                new GameRecord(1, DateTime.Now, Difficulty.Normal, GameOutcome.Win, 50, 20, 30, 130));

            var reloaded = new DataContext(new JsonFileStorage(path));

            User user = Assert.Single(reloaded.Users);
            Assert.Equal("player", user.Login);
            Assert.Equal(1, user.Id);
            GameRecord record = Assert.Single(reloaded.GameRecords);
            Assert.Equal(GameOutcome.Win, record.Outcome);
            Assert.Equal(130, record.RatingAfter);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
