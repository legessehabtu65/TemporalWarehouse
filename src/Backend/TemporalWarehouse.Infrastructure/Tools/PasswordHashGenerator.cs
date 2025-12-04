using System.Security.Cryptography;
using System.Text;

namespace TemporalWarehouse.Infrastructure.Tools;

public static class PasswordHashGenerator
{
    public static string GenerateHash(string password)
    {
        const int SaltSize = 16;
        const int HashSize = 32;
        const int Iterations = 100000;

        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        var hashBytes = new byte[SaltSize + HashSize];
        Array.Copy(salt, 0, hashBytes, 0, SaltSize);
        Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

        return Convert.ToBase64String(hashBytes);
    }
}

