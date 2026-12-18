using SeaBattle.Logic.Models;
using SeaBattle.Logic.Services;

namespace SeaBattle.UI.Views;

/// <summary>
/// Екран з рейтингом поточного користувача та таблицею найкращих гравців.
/// </summary>
public class LeaderboardView : ViewBase
{
    private const int TopCount = 10;

    private readonly IUserService _userService;

    public LeaderboardView(IUserService userService)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }

    protected override string Title => "Рейтинг гравців";

    public void Show(int userId)
    {
        DrawHeader();

        UserProfile me = _userService.GetProfile(userId);
        Console.WriteLine($"Ваш рейтинг: {me.Rating}");
        Console.WriteLine($"Зіграно партій: {me.GamesPlayed}, перемог: {me.Wins} ({me.WinRate:P0})");
        Console.WriteLine();

        Console.WriteLine($"{"Місце",-6} {"Логін",-20} {"Рейтинг",8} {"Ігор",6} {"Перемог",8}");
        Console.WriteLine(new string('-', 52));

        IReadOnlyList<UserProfile> leaders = _userService.GetLeaderboard(TopCount);
        for (int i = 0; i < leaders.Count; i++)
        {
            UserProfile p = leaders[i];
            string line = $"{i + 1,-6} {p.Login,-20} {p.Rating,8} {p.GamesPlayed,6} {p.Wins,8}";
            if (p.Id == userId)
            {
                ConsoleHelper.WriteInfo(line);
            }
            else
            {
                Console.WriteLine(line);
            }
        }

        ConsoleHelper.WaitForKey();
    }
}
