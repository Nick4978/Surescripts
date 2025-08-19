using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;
using Surescript.AuthServer.Interfaces;

namespace Surescript.AuthServer.Services
{
    public class Argon2TokenHasher : ITokenHasher
    {
        public string Hash(string value)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(value))
            {
                Salt = salt,
                DegreeOfParallelism = 2,
                MemorySize = 65536,
                Iterations = 4
            };

            var hash = argon2.GetBytes(32);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public bool Verify(string value, string stored)
        {
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;
            var salt = Convert.FromBase64String(parts[0]);
            var storedHash = Convert.FromBase64String(parts[1]);

            var argon2 = new Argon2id(Encoding.UTF8.GetBytes(value))
            {
                Salt = salt,
                DegreeOfParallelism = 2,
                MemorySize = 65536,
                Iterations = 4
            };

            var computed = argon2.GetBytes(32);
            return CryptographicOperations.FixedTimeEquals(computed, storedHash);
        }
    }
}
