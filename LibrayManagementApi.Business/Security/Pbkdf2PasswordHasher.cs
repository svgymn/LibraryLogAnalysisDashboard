using System.Security.Cryptography;

namespace LibrayManagementApi.Business.Security
{
    /// <summary>
    /// .NET'in kendi PBKDF2 uygulamasıyla şifre hash'ler (ek paket gerekmez).
    /// Saklanan biçim: PBKDF2$iterasyon$tuz(Base64)$hash(Base64)
    /// </summary>
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);
            return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        public bool Verify(string password, string storedHash)
        {
            var parts = storedHash.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out var iterations))
                return false;

            byte[] salt, expected;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expected = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);

            // Sabit sürede karşılaştırma: zamanlama saldırılarına karşı.
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }

        public bool IsHashed(string value) => value.StartsWith(Prefix + "$", StringComparison.Ordinal);
    }
}
