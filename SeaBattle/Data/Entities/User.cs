using System.Text.Json.Serialization;

namespace SeaBattle.Data.Entities;

/// <summary>
/// Зареєстрований користувач системи.
/// </summary>
public class User : EntityBase
{
    public const int InitialRating = 100;

    public User(string login, string passwordHash, string salt)
        : this(0, login, passwordHash, salt, InitialRating, DateTime.Now)
    {
    }

    [JsonConstructor]
    public User(int id, string login, string passwordHash, string salt, int rating, DateTime registeredAt)
        : base(id)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логін не може бути порожнім.", nameof(login));
        }

        Login = login;
        PasswordHash = passwordHash;
        Salt = salt;
        Rating = rating;
        RegisteredAt = registeredAt;
    }

    public string Login { get; }

    public string PasswordHash { get; }

    public string Salt { get; }

    public int Rating { get; private set; }

    public DateTime RegisteredAt { get; }

    /// <summary>
    /// Змінює рейтинг на вказану величину. Рейтинг не може стати від'ємним.
    /// </summary>
    public void ChangeRating(int delta)
    {
        Rating = Math.Max(0, Rating + delta);
    }
}
