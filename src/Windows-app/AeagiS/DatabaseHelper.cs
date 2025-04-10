using Microsoft.Data.Sqlite;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace AeagiS
{
    public static class DatabaseHelper
    {
        private static string _connectionString;
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 100;

        public static void InitializeDatabase(string connectionString)
        {
            _connectionString = connectionString;

            ExecuteWithRetry(() =>
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Email TEXT UNIQUE NOT NULL,
                        PasswordHash TEXT NOT NULL,
                        Salt TEXT NOT NULL
                    )";
                command.ExecuteNonQuery();
            });
        }

        public static bool RegisterUser(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return false;

            var salt = GenerateSalt();
            var hash = HashPassword(password, salt);

            return ExecuteWithRetry(() =>
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                using var transaction = connection.BeginTransaction();
                try
                {
                    using var command = connection.CreateCommand();
                    command.CommandText = @"
                        INSERT INTO Users (Email, PasswordHash, Salt)
                        VALUES ($email, $hash, $salt)";
                    command.Parameters.AddWithValue("$email", email.Trim());
                    command.Parameters.AddWithValue("$hash", hash);
                    command.Parameters.AddWithValue("$salt", salt);

                    command.ExecuteNonQuery();
                    transaction.Commit();
                    return true;
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE constraint
                {
                    transaction.Rollback();
                    return false;
                }
            });
        }

        public static bool LoginUser(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return false;

            return ExecuteWithRetry(() =>
            {
                using var connection = new SqliteConnection(_connectionString);
                connection.Open();

                using var command = connection.CreateCommand();
                command.CommandText = "SELECT PasswordHash, Salt FROM Users WHERE Email = $email";
                command.Parameters.AddWithValue("$email", email.Trim());

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var storedHash = reader.GetString(0);
                    var storedSalt = reader.GetString(1);
                    var inputHash = HashPassword(password, storedSalt);

                    return SecureCompare(inputHash, storedHash);
                }
                return false;
            });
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
            using var deriveBytes = new Rfc2898DeriveBytes(
                password,
                Convert.FromBase64String(salt),
                100000,
                HashAlgorithmName.SHA256);
            return Convert.ToBase64String(deriveBytes.GetBytes(32));
        }

        private static bool SecureCompare(string a, string b)
        {
            if (a.Length != b.Length) return false;
            var result = 0;
            for (int i = 0; i < a.Length; i++)
                result |= a[i] ^ b[i];
            return result == 0;
        }

        private static void ExecuteWithRetry(Action action)
        {
            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 5 && attempt < MaxRetries - 1)
                {
                    Thread.Sleep(RetryDelayMs * (attempt + 1));
                }
            }
            throw new SqliteException("Database operation failed after retries", 5);
        }

        private static T ExecuteWithRetry<T>(Func<T> func)
        {
            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    return func();
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 5 && attempt < MaxRetries - 1)
                {
                    Thread.Sleep(RetryDelayMs * (attempt + 1));
                }
            }
            throw new SqliteException("Database operation failed after retries", 5);
        }
    }
}