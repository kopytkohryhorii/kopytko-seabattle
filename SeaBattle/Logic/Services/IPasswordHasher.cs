namespace SeaBattle.Logic.Services;

public interface IPasswordHasher
{
    string GenerateSalt();

    string Hash(string password, string salt);
}
