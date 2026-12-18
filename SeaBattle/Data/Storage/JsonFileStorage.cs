using System.Text.Json;

namespace SeaBattle.Data.Storage;

/// <summary>
/// Сховище, яке записує дані у JSON-файл, щоб вони не зникали після закриття програми.
/// </summary>
public class JsonFileStorage : IDataStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonFileStorage(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));
        }

        _filePath = filePath;
    }

    public DatabaseSnapshot Load()
    {
        if (!File.Exists(_filePath))
        {
            return new DatabaseSnapshot();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<DatabaseSnapshot>(json, Options) ?? new DatabaseSnapshot();
        }
        catch (JsonException)
        {
            // Пошкоджений файл не повинен зупиняти програму: починаємо з порожньої бази.
            return new DatabaseSnapshot();
        }
    }

    public void Save(DatabaseSnapshot snapshot)
    {
        string json = JsonSerializer.Serialize(snapshot, Options);
        File.WriteAllText(_filePath, json);
    }
}
