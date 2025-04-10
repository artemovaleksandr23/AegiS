using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS
{
    class DatabaseHelper
    {
        private static readonly string dbFilePath = "local.db";
        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFilePath))
            {
                using var connection = new SqliteConnection($"Data Source={dbFilePath}");
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    CREATE TABLE Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Email TEXT UNIQUE NOT NULL,
                        PasswordHash TEXT NOT NULL,
                        Salt TEXT NOT NULL
                    );
                ";
                command.ExecuteNonQuery();
            }
        }
        public static bool RegisterUser(string email, string password)
        {
            var salt = GenerateSalt();
            var hash = HashPassword(password, salt);

            try
            {
                using var connection = new SqliteConnection($"Data Source={dbFilePath}");
                connection.Open();

                var command = connection.CreateCommand();
                command.CommandText =
                @"
                    INSERT INTO Users (Email, PasswordHash, Salt)
                    VALUES ($email, $hash, $salt);
                ";
                command.Parameters.AddWithValue("$email", email);
                command.Parameters.AddWithValue("$hash", hash);
                command.Parameters.AddWithValue("$salt", salt);

                command.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false; // например, пользователь уже существует
            }
        }
        public static bool LoginUser(string email, string password)
        {
            using var connection = new SqliteConnection($"Data Source={dbFilePath}");
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"SELECT PasswordHash, Salt FROM Users WHERE Email = $email;";
            command.Parameters.AddWithValue("$email", email);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                string storedHash = reader.GetString(0);
                string storedSalt = reader.GetString(1);

                string inputHash = HashPassword(password, storedSalt);
                return inputHash == storedHash;
            }

            return false;
        }
        private static string GenerateSalt()
        {
            var bytes = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }
        private static string HashPassword(string password, string salt)
        {
            using var deriveBytes = new Rfc2898DeriveBytes(password, Convert.FromBase64String(salt), 100000, HashAlgorithmName.SHA256);
            return Convert.ToBase64String(deriveBytes.GetBytes(32));
        }
    }
}
