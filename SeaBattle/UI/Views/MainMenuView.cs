using SeaBattle.Logic.Models;

namespace SeaBattle.UI.Views;

public enum MainMenuChoice
{
    Exit = 0,
    Play = 1,
    Rating = 2,
    History = 3,
    Logout = 4
}

/// <summary>
/// Головне меню авторизованого користувача.
/// </summary>
public class MainMenuView : ViewBase
{
    protected override string Title => "Головне меню";

    public MainMenuChoice Run(UserProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        DrawHeader();
        Console.WriteLine($"Користувач: {profile.Login}");
        Console.WriteLine($"Рейтинг: {profile.Rating}");
        Console.WriteLine();
        Console.WriteLine("1. Нова гра");
        Console.WriteLine("2. Рейтинг гравців");
        Console.WriteLine("3. Історія ігор");
        Console.WriteLine("4. Змінити користувача");
        Console.WriteLine("0. Вихід");
        Console.WriteLine();

        return (MainMenuChoice)ConsoleHelper.ReadMenuChoice(0, 4);
    }
}
