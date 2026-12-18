using SeaBattle.Logic.Models;
using SeaBattle.Logic.Services;
using SeaBattle.UI.Views;

namespace SeaBattle.UI;

/// <summary>
/// Точка керування рівнем взаємодії з користувачем: перемикає екрани програми.
/// </summary>
public class ConsoleApp
{
    private readonly IUserService _userService;
    private readonly AuthView _authView;
    private readonly MainMenuView _mainMenuView;
    private readonly GameView _gameView;
    private readonly LeaderboardView _leaderboardView;
    private readonly HistoryView _historyView;

    public ConsoleApp(IUserService userService, AuthView authView, MainMenuView mainMenuView, GameView gameView,
        LeaderboardView leaderboardView, HistoryView historyView)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _authView = authView ?? throw new ArgumentNullException(nameof(authView));
        _mainMenuView = mainMenuView ?? throw new ArgumentNullException(nameof(mainMenuView));
        _gameView = gameView ?? throw new ArgumentNullException(nameof(gameView));
        _leaderboardView = leaderboardView ?? throw new ArgumentNullException(nameof(leaderboardView));
        _historyView = historyView ?? throw new ArgumentNullException(nameof(historyView));
    }

    public void Run()
    {
        while (true)
        {
            UserProfile? profile = _authView.Run();
            if (profile == null)
            {
                return;
            }

            if (!RunUserSession(profile.Id))
            {
                return;
            }
        }
    }

    /// <summary>
    /// Головне меню користувача. Повертає false, якщо потрібно завершити програму.
    /// </summary>
    private bool RunUserSession(int userId)
    {
        while (true)
        {
            // Профіль читається заново, щоб у меню завжди був актуальний рейтинг.
            UserProfile profile = _userService.GetProfile(userId);

            switch (_mainMenuView.Run(profile))
            {
                case MainMenuChoice.Play:
                    _gameView.Play(profile);
                    break;
                case MainMenuChoice.Rating:
                    _leaderboardView.Show(userId);
                    break;
                case MainMenuChoice.History:
                    _historyView.Show(userId);
                    break;
                case MainMenuChoice.Logout:
                    return true;
                default:
                    return false;
            }
        }
    }
}
