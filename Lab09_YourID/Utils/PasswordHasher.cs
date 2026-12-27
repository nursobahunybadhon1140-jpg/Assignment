using System;
using System.Text;
using System.Security.Cryptography;

namespace ShopEase
{
    static class PasswordHasher
    {
        // Matches the SHA-256 sample accounts in Appendix A.
        public static string Hash(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] digest = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(digest).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
