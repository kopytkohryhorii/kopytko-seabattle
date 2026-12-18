using SeaBattle.Logic.Models;

namespace SeaBattle.Logic.Services;

public interface IUserService
{
    OperationResult<UserProfile> Register(string login, string password);

    OperationResult<UserProfile> Login(string login, string password);

    UserProfile GetProfile(int userId);

    IReadOnlyList<UserProfile> GetLeaderboard(int count);
}
