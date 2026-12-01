using System;
using System.Security.Cryptography;

namespace TicariOtomasyon
{
    // Stored format: PBKDF2$sha256$<iterations>$<salt b64>$<hash b64>.
    // Values without the "PBKDF2$" prefix are legacy plain-text passwords and are
    // accepted once, then upgraded to a hash after a successful login.
    static class PasswordHasher
    {
        const string Prefix = "PBKDF2$sha256$";
        const int Iterations = 100000;
        const int SaltSize = 16;
        const int HashSize = 32;

        public static string Hash(string password)
        {
            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
            return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(Derive(password, salt, Iterations));
        }

        public static bool IsHashed(string stored)
        {
            return stored != null && stored.StartsWith(Prefix, StringComparison.Ordinal);
        }

        public static bool Verify(string password, string stored)
        {
            if (password == null || stored == null) return false;
            if (!IsHashed(stored))
                return FixedTimeEquals(Derive(password, new byte[SaltSize], 1000), Derive(stored.TrimEnd(), new byte[SaltSize], 1000));

            var parts = stored.TrimEnd().Split('$');
            int iterations;
            if (parts.Length != 5 || !int.TryParse(parts[2], out iterations) || iterations < 1) return false;
            try
            {
                var salt = Convert.FromBase64String(parts[3]);
                var expected = Convert.FromBase64String(parts[4]);
                return FixedTimeEquals(Derive(password, salt, iterations), expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return kdf.GetBytes(HashSize);
        }

        static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}
