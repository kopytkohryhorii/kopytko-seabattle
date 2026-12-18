using SeaBattle.Data.Entities;
using SeaBattle.Data.Storage;

namespace SeaBattle.Data;

/// <summary>
/// Імітація бази даних: містить таблиці користувачів та історії ігор.
/// </summary>
public class DataContext
{
    private readonly IDataStorage _storage;
    private readonly DatabaseSnapshot _snapshot;

    public DataContext(IDataStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _snapshot = _storage.Load();
    }

    public List<User> Users => _snapshot.Users;

    public List<GameRecord> GameRecords => _snapshot.GameRecords;

    /// <summary>
    /// Повертає таблицю для вказаного типу сутності.
    /// </summary>
    public List<TEntity> Set<TEntity>() where TEntity : EntityBase
    {
        if (typeof(TEntity) == typeof(User))
        {
            return (List<TEntity>)(object)Users;
        }

        if (typeof(TEntity) == typeof(GameRecord))
        {
            return (List<TEntity>)(object)GameRecords;
        }

        throw new InvalidOperationException($"Таблиця для типу {typeof(TEntity).Name} не існує.");
    }

    public void SaveChanges()
    {
        _storage.Save(_snapshot);
    }
}
