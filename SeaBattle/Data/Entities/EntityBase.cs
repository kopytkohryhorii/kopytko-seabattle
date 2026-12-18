namespace SeaBattle.Data.Entities;

/// <summary>
/// Базовий клас для всіх сутностей, що зберігаються в імітації бази даних.
/// </summary>
public abstract class EntityBase
{
    protected EntityBase(int id)
    {
        Id = id;
    }

    public int Id { get; private set; }

    /// <summary>
    /// Ідентифікатор призначає тільки репозиторій під час додавання запису.
    /// </summary>
    internal void AssignId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Ідентифікатор має бути додатним.");
        }

        Id = id;
    }
}
