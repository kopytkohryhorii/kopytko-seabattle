namespace SeaBattle.Data.Storage;

/// <summary>
/// Сховище, яке тримає дані лише в оперативній пам'яті. Використовується в тестах.
/// </summary>
public class InMemoryStorage : IDataStorage
{
    private DatabaseSnapshot _snapshot = new();

    public DatabaseSnapshot Load()
    {
        return _snapshot;
    }

    public void Save(DatabaseSnapshot snapshot)
    {
        _snapshot = snapshot;
    }
}
