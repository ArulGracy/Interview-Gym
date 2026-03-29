using System.Security.Cryptography;
using System.Text;

namespace ProIdentity.Shared.Helpers
{
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            using var sha = SHA256.Create();

            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);

            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string input, string storedHash)
        {
            return Hash(input) == storedHash;
        }
    }
}
