using System.Text;
using SeaBattle.Data;
using SeaBattle.Data.Repositories;
using SeaBattle.Data.Storage;
using SeaBattle.Logic.Game;
using SeaBattle.Logic.Services;
using SeaBattle.UI;
using SeaBattle.UI.Views;

namespace SeaBattle;

public static class Program
{
    private const string DatabaseFileName = "seabattle_db.json";

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Рівень роботи з даними.
        string databasePath = Path.Combine(AppContext.BaseDirectory, DatabaseFileName);
        var context = new DataContext(new JsonFileStorage(databasePath));
        IUserRepository userRepository = new UserRepository(context);
        IGameRecordRepository gameRecordRepository = new GameRecordRepository(context);

        // Рівень основної логіки.
        var random = new Random();
        IUserService userService = new UserService(userRepository, gameRecordRepository, new Sha256PasswordHasher());
        IGameService gameService = new GameService(userRepository, gameRecordRepository,
            new RatingCalculator(), new RandomFleetPlacer(random), random);

        // Рівень взаємодії з користувачем.
        var app = new ConsoleApp(
            userService,
            new AuthView(userService),
            new MainMenuView(),
            new GameView(gameService, new BoardRenderer()),
            new LeaderboardView(userService),
            new HistoryView(gameService));

        try
        {
            app.Run();
        }
        catch (EndOfStreamException)
        {
            // Користувач закрив вхідний потік: просто завершуємо роботу.
        }

        Console.WriteLine();
        Console.WriteLine("До побачення!");
    }
}
