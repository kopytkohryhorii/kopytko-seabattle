using SeaBattle.Data.Entities;

namespace SeaBattle.Data.Repositories;

public interface IUserRepository : IRepository<User>
{
    User? GetByLogin(string login);
}
