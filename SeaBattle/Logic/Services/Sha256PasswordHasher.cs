using System.Security.Cryptography;
using System.Text;

namespace SeaBattle.Logic.Services;

/// <summary>
/// Обчислює хеш пароля з сіллю, щоб у базі не зберігався пароль у відкритому вигляді.
/// </summary>
public class Sha256PasswordHasher : IPasswordHasher
{
    public string GenerateSalt()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
    }

    public string Hash(string password, string salt)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
        return Convert.ToHexString(bytes);
    }
}
