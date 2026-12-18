using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

public class GameRecordRepository : Repository<GameRecord>, IGameRecordRepository
{
    public GameRecordRepository(DataContext context)
        : base(context)
    {
    }

    public IReadOnlyList<GameRecord> GetByUserId(int userId)
    {
        return Table
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.PlayedAt)
            .ThenByDescending(r => r.Id)
            .ToList();
    }
}
