using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SmartPharmacySystem.Data
{
    public static class DatabaseHelper
    {
        // All 4 members ONLY edit Server=... here if their SQL Server name is different
        // Common values: "localhost", "localhost\\SQLEXPRESS", or "(localdb)\\MSSQLLocalDB"
        public static string ConnectionString { get; } =
            @"Server=desktop-ts6iqho;Database=SmartPharmacyDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Matches SQL Server: CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2)
        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }
    }

    // Stores who is currently logged in so all 4 members' forms can read UserID & Role
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string FullName { get; set; } = string.Empty;
        public static string Username { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;
        public static string Email { get; set; } = string.Empty;

        public static bool IsAdmin => Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

        public static void Clear()
        {
            UserID = 0;
            FullName = string.Empty;
            Username = string.Empty;
            Role = string.Empty;
            Email = string.Empty;
        }
    }
}