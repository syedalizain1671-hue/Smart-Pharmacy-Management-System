using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SmartPharmacySystem.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString
        {
            get
            {
                string server = GetConfigValue("DB_SERVER", @"localhost\SQLEXPRESS");
                string database = GetConfigValue("DB_NAME", "SmartPharmacyDB");

                return $"Server={server};Database={database};Integrated Security=True;TrustServerCertificate=True;";
            }
        }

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

        private static string GetConfigValue(string key, string fallback)
        {
            string? envPath = FindEnvFile();
            if (envPath != null)
            {
                foreach (var rawLine in File.ReadAllLines(envPath))
                {
                    var line = rawLine.Trim();
                    if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#"))
                        continue;

                    var idx = line.IndexOf('=');
                    if (idx <= 0)
                        continue;

                    var k = line[..idx].Trim();
                    var v = line[(idx + 1)..].Trim().Trim('"').Trim('\'');
                    if (k.Equals(key, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(v))
                        return v;
                }
            }

            return Environment.GetEnvironmentVariable(key) ?? fallback;
        }

        private static string? FindEnvFile()
        {
            string[] candidates =
            {
                Path.Combine(AppContext.BaseDirectory, ".env"),
                Path.Combine(Directory.GetCurrentDirectory(), ".env"),
                SafeCombine(AppContext.BaseDirectory, "..", "..", "..", ".env"),
                SafeCombine(AppContext.BaseDirectory, "..", "..", "..", "..", ".env")
            };

            foreach (var path in candidates)
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                    return path;
            }

            return null;
        }

        private static string SafeCombine(params string[] parts)
        {
            try
            {
                return Path.GetFullPath(Path.Combine(parts));
            }
            catch
            {
                return string.Empty;
            }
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