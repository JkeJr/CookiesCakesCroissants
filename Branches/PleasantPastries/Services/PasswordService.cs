using System;
using System.Security.Cryptography;

namespace OliveBranchBakes.Services
{
    public class PasswordService
    {
        public static void CreatePasswordHash(
            string password,
            out string passwordHash,
            out string passwordSalt)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            passwordSalt = Convert.ToBase64String(salt);
            passwordHash = Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(
            string password,
            string passwordHash,
            string passwordSalt)
        {
            byte[] salt = Convert.FromBase64String(passwordSalt);
            byte[] expectedHash = Convert.FromBase64String(passwordHash);

            byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32);

            return CryptographicOperations.FixedTimeEquals(
                actualHash,
                expectedHash);
        }
    }
}
