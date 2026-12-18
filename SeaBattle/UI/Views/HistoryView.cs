using SeaBattle.Data.Entities;
using SeaBattle.Logic.Models;
using SeaBattle.Logic.Services;

namespace SeaBattle.UI.Views;

/// <summary>
/// Екран історії ігор користувача.
/// </summary>
public class HistoryView : ViewBase
{
    private readonly IGameService _gameService;

    public HistoryView(IGameService gameService)
    {
        _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
    }

    protected override string Title => "Історія ігор";

    public void Show(int userId)
    {
        DrawHeader();

        IReadOnlyList<GameHistoryItem> history = _gameService.GetHistory(userId);
        if (history.Count == 0)
        {
            Console.WriteLine("Ви ще не зіграли жодної партії.");
            ConsoleHelper.WaitForKey();
            return;
        }

        Console.WriteLine($"{"Дата",-17} {"Складність",-11} {"Результат",-10} {"Постріли",9} {"Влучання",9} {"Рейтинг",12}");
        Console.WriteLine(new string('-', 73));

        foreach (GameHistoryItem item in history)
        {
            string rating = $"{item.RatingChange:+0;-0;0} ({item.RatingAfter})";
            Console.WriteLine($"{item.PlayedAt,-17:dd.MM.yyyy HH:mm} {DifficultyName(item.Difficulty),-11} " +
                              $"{OutcomeName(item.Outcome),-10} {item.ShotsFired,9} {item.Hits,9} {rating,12}");
        }

        ConsoleHelper.WaitForKey();
    }

    public static string DifficultyName(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => "Легка",
        Difficulty.Normal => "Звичайна",
        _ => difficulty.ToString()
    };

    public static string OutcomeName(GameOutcome outcome) => outcome switch
    {
        GameOutcome.Win => "Перемога",
        GameOutcome.Loss => "Поразка",
        GameOutcome.Surrender => "Здача",
        _ => outcome.ToString()
    };
}
