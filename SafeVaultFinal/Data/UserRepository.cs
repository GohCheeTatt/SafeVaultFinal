using System.Data;
using Microsoft.Data.Sqlite;
using SafeVaultFinal.Models;

namespace SafeVaultFinal.Data
{
    public class UserRepository
    {
        private readonly SqliteConnection _conn;

        public UserRepository(string connectionString)
        {
            _conn = new SqliteConnection(connectionString);
            _conn.Open();

            using var cmd = _conn.CreateCommand();
            cmd.CommandText =
            @"
            CREATE TABLE IF NOT EXISTS Users (
                UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL,
                Email TEXT NOT NULL,
                PasswordHash TEXT NOT NULL,
                Role TEXT NOT NULL
            );";
            cmd.ExecuteNonQuery();
        }

        public void InsertUser(AuthUser user)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Users (Username, Email, PasswordHash, Role)
                VALUES (@u, @e, @p, @r);";

            cmd.Parameters.AddWithValue("@u", user.Username);
            cmd.Parameters.AddWithValue("@e", user.Email);
            cmd.Parameters.AddWithValue("@p", user.PasswordHash);
            cmd.Parameters.AddWithValue("@r", user.Role);

            cmd.ExecuteNonQuery();
        }

        public AuthUser GetUser(string username)
        {
            using var cmd = _conn.CreateCommand();
            cmd.CommandText =
                @"SELECT UserID, Username, Email, PasswordHash, Role
                  FROM Users WHERE Username = @u;";

            cmd.Parameters.AddWithValue("@u", username);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new AuthUser
            {
                UserID = reader.GetInt32(0),
                Username = reader.GetString(1),
                Email = reader.GetString(2),
                PasswordHash = reader.GetString(3),
                Role = reader.GetString(4)
            };
        }
    }
}
