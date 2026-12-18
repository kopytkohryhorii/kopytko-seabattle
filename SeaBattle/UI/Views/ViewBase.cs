namespace SeaBattle.UI.Views;

/// <summary>
/// Базовий клас екрана консольного інтерфейсу.
/// </summary>
public abstract class ViewBase
{
    /// <summary>
    /// Заголовок, який показується у верхній частині екрана.
    /// </summary>
    protected abstract string Title { get; }

    protected void DrawHeader()
    {
        ConsoleHelper.WriteHeader(Title);
    }
}
