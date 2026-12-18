namespace SeaBattle.Data.Storage;

/// <summary>
/// Спосіб фізичного збереження даних.
/// </summary>
public interface IDataStorage
{
    DatabaseSnapshot Load();

    void Save(DatabaseSnapshot snapshot);
}
