using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(DataContext context)
        : base(context)
    {
    }

    public User? GetByLogin(string login)
    {
        return Table.FirstOrDefault(u => string.Equals(u.Login, login, StringComparison.OrdinalIgnoreCase));
    }

    public override void Add(User entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (GetByLogin(entity.Login) != null)
        {
            throw new InvalidOperationException($"Користувач з логіном {entity.Login} вже існує.");
        }

        base.Add(entity);
    }
}
