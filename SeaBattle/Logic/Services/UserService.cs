using System.Text.RegularExpressions;
using SeaBattle.Data.Entities;
using SeaBattle.Data.Repositories;
using SeaBattle.Logic.Models;

namespace SeaBattle.Logic.Services;

/// <summary>
/// Реєстрація, вхід і дані профілю користувача.
/// </summary>
public class UserService : IUserService
{
    public const int MinPasswordLength = 4;

    private static readonly Regex LoginPattern = new("^[A-Za-z0-9_]{3,20}$");

    private readonly IUserRepository _users;
    private readonly IGameRecordRepository _records;
    private readonly IPasswordHasher _hasher;

    public UserService(IUserRepository users, IGameRecordRepository records, IPasswordHasher hasher)
    {
        _users = users ?? throw new ArgumentNullException(nameof(users));
        _records = records ?? throw new ArgumentNullException(nameof(records));
        _hasher = hasher ?? throw new ArgumentNullException(nameof(hasher));
    }

    public OperationResult<UserProfile> Register(string login, string password)
    {
        login = login?.Trim() ?? string.Empty;

        if (!LoginPattern.IsMatch(login))
        {
            return OperationResult<UserProfile>.Failure(
                "Логін має містити від 3 до 20 латинських літер, цифр або знаків «_».");
        }

        if (string.IsNullOrEmpty(password) || password.Length < MinPasswordLength)
        {
            return OperationResult<UserProfile>.Failure(
                $"Пароль має містити щонайменше {MinPasswordLength} символи.");
        }

        if (_users.GetByLogin(login) != null)
        {
            return OperationResult<UserProfile>.Failure("Користувач з таким логіном вже існує.");
        }

        string salt = _hasher.GenerateSalt();
        var user = new User(login, _hasher.Hash(password, salt), salt);
        _users.Add(user);

        return OperationResult<UserProfile>.Success(ToProfile(user), "Реєстрація пройшла успішно.");
    }

    public OperationResult<UserProfile> Login(string login, string password)
    {
        User? user = _users.GetByLogin(login?.Trim() ?? string.Empty);

        // Однакове повідомлення для обох випадків не підказує, чи існує такий логін.
        if (user == null || _hasher.Hash(password ?? string.Empty, user.Salt) != user.PasswordHash)
        {
            return OperationResult<UserProfile>.Failure("Неправильний логін або пароль.");
        }

        return OperationResult<UserProfile>.Success(ToProfile(user), $"Вітаємо, {user.Login}!");
    }

    public UserProfile GetProfile(int userId)
    {
        User user = _users.GetById(userId)
            ?? throw new InvalidOperationException($"Користувача з ідентифікатором {userId} не знайдено.");
        return ToProfile(user);
    }

    public IReadOnlyList<UserProfile> GetLeaderboard(int count)
    {
        return _users.GetAll()
            .OrderByDescending(u => u.Rating)
            .ThenBy(u => u.Login)
            .Take(count)
            .Select(ToProfile)
            .ToList();
    }

    private UserProfile ToProfile(User user)
    {
        IReadOnlyList<GameRecord> games = _records.GetByUserId(user.Id);
        int wins = games.Count(g => g.Outcome == GameOutcome.Win);
        return new UserProfile(user.Id, user.Login, user.Rating, games.Count, wins);
    }
}
