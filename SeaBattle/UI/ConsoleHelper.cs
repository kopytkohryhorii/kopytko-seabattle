using System.Text;

namespace SeaBattle.UI;

/// <summary>
/// Допоміжні методи для введення та виведення в консолі.
/// </summary>
public static class ConsoleHelper
{
    public static void ClearScreen()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }

    public static void WriteHeader(string title)
    {
        ClearScreen();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"=== {title} ===");
        Console.ResetColor();
        Console.WriteLine();
    }

    public static void WriteSuccess(string message) => WriteColored(message, ConsoleColor.Green);

    public static void WriteError(string message) => WriteColored(message, ConsoleColor.Red);

    public static void WriteInfo(string message) => WriteColored(message, ConsoleColor.Yellow);

    public static void WriteColored(string message, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return ReadLineOrThrow().Trim();
    }

    /// <summary>
    /// Зчитує пароль, замінюючи введені символи зірочками.
    /// </summary>
    public static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        if (Console.IsInputRedirected)
        {
            string line = ReadLineOrThrow();
            Console.WriteLine(new string('*', line.Length));
            return line;
        }

        var password = new StringBuilder();
        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
                Console.Write('*');
            }
        }
    }

    /// <summary>
    /// Зчитує номер пункту меню в заданих межах. Повторює запит, доки введення некоректне.
    /// </summary>
    public static int ReadMenuChoice(int min, int max)
    {
        while (true)
        {
            string input = ReadText("Оберіть дію: ");
            if (int.TryParse(input, out int choice) && choice >= min && choice <= max)
            {
                return choice;
            }

            WriteError($"Введіть число від {min} до {max}.");
        }
    }

    /// <summary>
    /// Зчитує рядок. Якщо вхідний потік закрито (наприклад, Ctrl+Z), повідомляє про це винятком,
    /// щоб програма коректно завершилася замість нескінченного очікування.
    /// </summary>
    private static string ReadLineOrThrow()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException("Вхідний потік закрито.");
    }

    public static void WaitForKey()
    {
        Console.WriteLine();
        Console.Write("Натисніть Enter, щоб продовжити...");
        ReadLineOrThrow();
        Console.WriteLine();
    }
}
