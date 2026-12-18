using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

public interface IGameRecordRepository : IRepository<GameRecord>
{
    IReadOnlyList<GameRecord> GetByUserId(int userId);
}
