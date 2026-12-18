namespace SeaBattle.Logic.Models;

/// <summary>
/// Дані про користувача, які передаються на рівень інтерфейсу. Пароль сюди не потрапляє.
/// </summary>
public record UserProfile(int Id, string Login, int Rating, int GamesPlayed, int Wins)
{
    public double WinRate => GamesPlayed == 0 ? 0 : (double)Wins / GamesPlayed;
}
