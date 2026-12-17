using System.Security.Cryptography;
using System.Text;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Data.SqlClient;
using MimeKit;
using SmartPharmacySystem.Data;
using MailKit;

namespace SmartPharmacySystem.Services
{
    public class OtpService
    {
        private const string SenderName = "Smart Pharmacy System";
        private const int OtpExpiryMinutes = 5;
        private const int MaxFailedAttempts = 5;

        public async Task<(bool Success, string Message)> SendOtpAsync(int userId, string recipientEmail, string fullName = "Pharmacist")
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                return (false, "Please enter an email address.");

            string otpCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE OtpVerifications SET IsUsed = 1 WHERE UserID = @UserID AND IsUsed = 0;", conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        await cmd.ExecuteNonQueryAsync();
                    }

                    string insertSql = @"
                        INSERT INTO OtpVerifications (UserID, Email, OtpCode, ExpiresAt, IsUsed, FailedAttempts, CreatedAt)
                        VALUES (@UserID, @Email, @OtpCode, @ExpiresAt, 0, 0, SYSUTCDATETIME());";

                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@Email", recipientEmail.Trim());
                        cmd.Parameters.AddWithValue("@OtpCode", HashOtp(otpCode));
                        cmd.Parameters.AddWithValue("@ExpiresAt", expiresAt);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }

                await SendEmailAsync(recipientEmail.Trim(), fullName, otpCode);
                return (true, $"A 6-digit OTP has been sent to {recipientEmail}.");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to send OTP: {ex.Message}");
            }
        }

        public async Task<(bool IsValid, string Message)> VerifyOtpAsync(int userId, string enteredOtp)
        {
            if (string.IsNullOrWhiteSpace(enteredOtp))
                return (false, "Please enter the 6-digit OTP.");

            enteredOtp = enteredOtp.Trim();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    string selectSql = @"
                        SELECT TOP 1 OtpID, OtpCode, ExpiresAt, FailedAttempts
                        FROM OtpVerifications
                        WHERE UserID = @UserID AND IsUsed = 0
                        ORDER BY CreatedAt DESC;";

                    int otpId;
                    string storedCode;
                    DateTime expiresAt;
                    int failedAttempts;

                    using (SqlCommand cmd = new SqlCommand(selectSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (!await reader.ReadAsync())
                                return (false, "No active OTP found. Please request a new OTP.");

                            otpId = reader.GetInt32(0);
                            storedCode = reader.GetString(1);
                            expiresAt = reader.GetDateTime(2);
                            failedAttempts = reader.GetInt32(3);
                        }
                    }

                    if (failedAttempts >= MaxFailedAttempts)
                    {
                        await MarkOtpUsedAsync(conn, otpId);
                        return (false, "Too many wrong attempts. Please request a new OTP.");
                    }

                    if (DateTime.UtcNow > expiresAt)
                    {
                        await MarkOtpUsedAsync(conn, otpId);
                        return (false, "OTP has expired. Please request a new OTP.");
                    }

                    if (!string.Equals(storedCode, HashOtp(enteredOtp), StringComparison.OrdinalIgnoreCase))
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE OtpVerifications SET FailedAttempts = FailedAttempts + 1 WHERE OtpID = @OtpID;", conn))
                        {
                            cmd.Parameters.AddWithValue("@OtpID", otpId);
                            await cmd.ExecuteNonQueryAsync();
                        }

                        int remaining = MaxFailedAttempts - (failedAttempts + 1);
                        return (false, remaining > 0
                            ? $"Invalid OTP. {remaining} attempt(s) remaining."
                            : "Too many wrong attempts. Please request a new OTP.");
                    }

                    await MarkOtpUsedAsync(conn, otpId);
                    return (true, "OTP verified successfully.");
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error verifying OTP: {ex.Message}");
            }
        }

        private static async Task MarkOtpUsedAsync(SqlConnection conn, int otpId)
        {
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE OtpVerifications SET IsUsed = 1 WHERE OtpID = @OtpID;", conn))
            {
                cmd.Parameters.AddWithValue("@OtpID", otpId);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static string HashOtp(string otp) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(otp)));

        private static async Task SendEmailAsync(string toEmail, string fullName, string otpCode)
        {
            string senderEmail = GetEnvValue("PHARMACY_GMAIL");
            string appPassword = GetEnvValue("PHARMACY_GMAIL_APP_PASSWORD");

            if (string.IsNullOrWhiteSpace(senderEmail) || string.IsNullOrWhiteSpace(appPassword))
                throw new InvalidOperationException("PHARMACY_GMAIL or PHARMACY_GMAIL_APP_PASSWORD is missing in .env.");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(SenderName, senderEmail));
            message.To.Add(new MailboxAddress(fullName, toEmail));
            message.Subject = "Smart Pharmacy System - Your Login OTP";
            message.Body = new TextPart("plain")
            {
                Text =
$@"Hello {fullName},

Your One-Time Password (OTP) for Smart Pharmacy Management System is:

    {otpCode}

This code will expire in {OtpExpiryMinutes} minutes. Do not share this code with anyone.

Regards,
Smart Pharmacy System"
            };

            using var client = new SmtpClient();
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(senderEmail, appPassword);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        private static string GetEnvValue(string key)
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
                    if (k.Equals(key, StringComparison.OrdinalIgnoreCase))
                        return v;
                }
            }

            return Environment.GetEnvironmentVariable(key) ?? string.Empty;
        }

        private static string? FindEnvFile()
        {
            string[] candidates =
            {
                Path.Combine(AppContext.BaseDirectory, ".env"),
                Path.Combine(Directory.GetCurrentDirectory(), ".env"),
                Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".env"))
            };

            foreach (var path in candidates)
                if (File.Exists(path))
                    return path;

            return null;
        }
    }
}