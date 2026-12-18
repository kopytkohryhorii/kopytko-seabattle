using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

/// <summary>
/// Загальні операції доступу до даних для будь-якої сутності.
/// </summary>
public interface IRepository<TEntity> where TEntity : EntityBase
{
    void Add(TEntity entity);

    TEntity? GetById(int id);

    IReadOnlyList<TEntity> GetAll();

    void Update(TEntity entity);
}
