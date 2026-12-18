using SeaBattle.Data.Entities;
using SeaBattle.Logic.Game;
using SeaBattle.Logic.Models;
using SeaBattle.Logic.Players;
using SeaBattle.Logic.Services;

namespace SeaBattle.UI.Views;

/// <summary>
/// Екран гри. Реалізує ITargetInput, тому саме він передає ходи користувача в ігрову логіку.
/// </summary>
public class GameView : ViewBase, ITargetInput
{
    private const int MaxLogLines = 6;

    private readonly IGameService _gameService;
    private readonly BoardRenderer _renderer;
    private readonly List<string> _log = new();
    private GameSession? _session;

    public GameView(IGameService gameService, BoardRenderer renderer)
    {
        _gameService = gameService ?? throw new ArgumentNullException(nameof(gameService));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    protected override string Title => "Морський бій";

    public void Play(UserProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        Difficulty? difficulty = AskDifficulty();
        if (difficulty is null)
        {
            return;
        }

        _log.Clear();
        _session = _gameService.StartGame(profile.Id, difficulty.Value, this);
        PrepareFleet(_session);

        while (!_session.IsFinished)
        {
            TurnResult turn = _session.PlayTurn();
            AddToLog(Describe(turn));
        }

        GameSummary summary = _gameService.FinishGame(profile.Id, _session);
        ShowSummary(_session, summary);
        _session = null;
    }

    /// <summary>
    /// Викликається ігровою логікою, коли настає хід користувача.
    /// </summary>
    public Coordinate? RequestTarget(ITargetBoard enemyBoard)
    {
        ArgumentNullException.ThrowIfNull(enemyBoard);

        while (true)
        {
            DrawBoards(revealEnemy: false);
            string input = ConsoleHelper.ReadText("Ваш постріл (наприклад, B7) або Q, щоб здатися: ");

            if (input.Equals("Q", StringComparison.OrdinalIgnoreCase))
            {
                string confirm = ConsoleHelper.ReadText("Ви справді хочете здатися? Введіть Y для підтвердження: ");
                if (confirm.Equals("Y", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                continue;
            }

            if (!Coordinate.TryParse(input, enemyBoard.Size, out Coordinate target))
            {
                AddToLog($"Некоректна клітинка «{input}». Введіть літеру A–J і число 1–10.");
                continue;
            }

            if (enemyBoard.GetVisibleState(target) != CellState.Empty)
            {
                AddToLog($"У клітинку {target} ви вже стріляли або там не може бути корабля.");
                continue;
            }

            return target;
        }
    }

    private Difficulty? AskDifficulty()
    {
        DrawHeader();
        Console.WriteLine("Оберіть рівень складності:");
        Console.WriteLine("1. Легкий (комп'ютер стріляє випадково)");
        Console.WriteLine("2. Звичайний (комп'ютер добиває пошкоджені кораблі)");
        Console.WriteLine("0. Назад");
        Console.WriteLine();

        return ConsoleHelper.ReadMenuChoice(0, 2) switch
        {
            1 => Difficulty.Easy,
            2 => Difficulty.Normal,
            _ => null
        };
    }

    private void PrepareFleet(GameSession session)
    {
        while (true)
        {
            DrawBoards(revealEnemy: false);
            string input = ConsoleHelper.ReadText("Enter — почати гру, R — переставити кораблі: ");
            if (!input.Equals("R", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            session.RearrangeHumanFleet();
        }
    }

    private void DrawBoards(bool revealEnemy)
    {
        if (_session == null)
        {
            return;
        }

        DrawHeader();
        _renderer.Render(_session.Human.Board, _session.Computer.Board, revealEnemy);
        Console.WriteLine();
        foreach (string line in _log)
        {
            Console.WriteLine(line);
        }

        Console.WriteLine();
    }

    private void ShowSummary(GameSession session, GameSummary summary)
    {
        DrawBoards(revealEnemy: true);

        string outcome = summary.Outcome switch
        {
            GameOutcome.Win => "Ви перемогли!",
            GameOutcome.Loss => "Ви програли.",
            _ => "Ви здалися."
        };

        if (summary.Outcome == GameOutcome.Win)
        {
            ConsoleHelper.WriteSuccess(outcome);
        }
        else
        {
            ConsoleHelper.WriteError(outcome);
        }

        Console.WriteLine($"Пострілів: {summary.ShotsFired}, влучань: {summary.Hits}, " +
                          $"точність: {session.Human.Accuracy:P0}");
        Console.WriteLine($"Зміна рейтингу: {summary.RatingChange:+0;-0;0}. Новий рейтинг: {summary.NewRating}");
        ConsoleHelper.WaitForKey();
    }

    private string Describe(TurnResult turn)
    {
        string who = turn.Shooter is HumanPlayer ? "Ви" : turn.Shooter.Name;
        if (turn.IsSurrender)
        {
            return $"{who}: здача.";
        }

        string result = turn.Result switch
        {
            ShotResult.Miss => "промах",
            ShotResult.Hit => "влучання",
            ShotResult.Sunk => "корабель потоплено",
            _ => "повторний постріл"
        };

        return $"{who} → {turn.Target}: {result}";
    }

    private void AddToLog(string message)
    {
        _log.Add(message);
        if (_log.Count > MaxLogLines)
        {
            _log.RemoveAt(0);
        }
    }
}
