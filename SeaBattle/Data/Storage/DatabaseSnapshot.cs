using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Storage;

/// <summary>
/// Повний вміст імітації бази даних, який зберігається або завантажується за один раз.
/// </summary>
public class DatabaseSnapshot
{
    public List<User> Users { get; set; } = new();

    public List<GameRecord> GameRecords { get; set; } = new();
}
