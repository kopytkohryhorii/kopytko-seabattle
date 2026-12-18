using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

/// <summary>
/// Базова реалізація репозиторію, спільна для всіх таблиць.
/// </summary>
public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : EntityBase
{
    protected Repository(DataContext context)
    {
        Context = context ?? throw new ArgumentNullException(nameof(context));
    }

    protected DataContext Context { get; }

    protected List<TEntity> Table => Context.Set<TEntity>();

    public virtual void Add(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        int nextId = Table.Count == 0 ? 1 : Table.Max(e => e.Id) + 1;
        entity.AssignId(nextId);
        Table.Add(entity);
        Context.SaveChanges();
    }

    public TEntity? GetById(int id)
    {
        return Table.FirstOrDefault(e => e.Id == id);
    }

    public IReadOnlyList<TEntity> GetAll()
    {
        return Table.ToList();
    }

    public virtual void Update(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        int index = Table.FindIndex(e => e.Id == entity.Id);
        if (index < 0)
        {
            throw new InvalidOperationException($"Запис з ідентифікатором {entity.Id} не знайдено.");
        }

        Table[index] = entity;
        Context.SaveChanges();
    }
}
