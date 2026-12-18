using SeaBattle.Logic.Models;
using SeaBattle.Logic.Services;

namespace SeaBattle.UI.Views;

/// <summary>
/// Екран реєстрації та входу.
/// </summary>
public class AuthView : ViewBase
{
    private readonly IUserService _userService;

    public AuthView(IUserService userService)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
    }

    protected override string Title => "Морський бій";

    /// <summary>
    /// Повертає профіль користувача після успішного входу або null, якщо обрано вихід з програми.
    /// </summary>
    public UserProfile? Run()
    {
        while (true)
        {
            DrawHeader();
            Console.WriteLine("1. Реєстрація");
            Console.WriteLine("2. Вхід");
            Console.WriteLine("0. Вихід");
            Console.WriteLine();

            int choice = ConsoleHelper.ReadMenuChoice(0, 2);
            if (choice == 0)
            {
                return null;
            }

            Console.WriteLine();
            string login = ConsoleHelper.ReadText("Логін: ");
            string password = ConsoleHelper.ReadPassword("Пароль: ");

            OperationResult<UserProfile> result = choice == 1
                ? _userService.Register(login, password)
                : _userService.Login(login, password);

            if (result.IsSuccess && result.Value != null)
            {
                ConsoleHelper.WriteSuccess(result.Message);
                ConsoleHelper.WaitForKey();
                return result.Value;
            }

            ConsoleHelper.WriteError(result.Message);
            ConsoleHelper.WaitForKey();
        }
    }
}
