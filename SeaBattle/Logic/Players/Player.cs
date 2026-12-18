using SeaBattle.Logic.Game;

namespace SeaBattle.Logic.Players;

/// <summary>
/// Базовий клас учасника партії. Похідні класи визначають, як обирається клітинка для пострілу.
/// </summary>
public abstract class Player
{
    protected Player(string name, Board board)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ім'я гравця не може бути порожнім.", nameof(name));
        }

        Name = name;
        Board = board ?? throw new ArgumentNullException(nameof(board));
    }

    public string Name { get; }

    public Board Board { get; }

    public int ShotsFired { get; private set; }

    public int Hits { get; private set; }

    public double Accuracy => ShotsFired == 0 ? 0 : (double)Hits / ShotsFired;

    /// <summary>
    /// Обирає клітинку на полі суперника. Значення null означає, що гравець здається.
    /// </summary>
    public abstract Coordinate? ChooseTarget(ITargetBoard enemyBoard);

    /// <summary>
    /// Оновлює статистику пострілів гравця.
    /// </summary>
    public void RegisterShot(ShotResult result)
    {
        if (result == ShotResult.AlreadyShot)
        {
            return;
        }

        ShotsFired++;
        if (result is ShotResult.Hit or ShotResult.Sunk)
        {
            Hits++;
        }
    }
}
