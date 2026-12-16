using System.Security.Cryptography;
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
        private readonly string _senderName = "Smart Pharmacy System";
        private readonly string _senderEmail;
        private readonly string _appPassword;

        private const int OtpExpiryMinutes = 5;
        private const int MaxFailedAttempts = 5;

        public OtpService()
        {
            _senderEmail = GetEnvValue("PHARMACY_GMAIL", "your-email@gmail.com");
            _appPassword = GetEnvValue("PHARMACY_GMAIL_APP_PASSWORD", "xxxx xxxx xxxx xxxx");
        }

        /// <summary>
        /// Generates a 6-digit OTP, saves it in MSSQL, and sends it to the user's Gmail.
        /// </summary>
        public async Task<(bool Success, string Message)> SendOtpAsync(int userId, string recipientEmail, string fullName = "Pharmacist")
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                return (false, "No email address is registered for this user.");

            string otpCode = GenerateSixDigitOtp();
            DateTime expiresAt = DateTime.UtcNow.AddMinutes(OtpExpiryMinutes);

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    await conn.OpenAsync();

                    // 1. Mark any previous unused OTPs for this user as used
                    string invalidateSql = @"
                        UPDATE OtpVerifications
                        SET IsUsed = 1
                        WHERE UserID = @UserID AND IsUsed = 0;";

                    using (SqlCommand cmdInvalidate = new SqlCommand(invalidateSql, conn))
                    {
                        cmdInvalidate.Parameters.AddWithValue("@UserID", userId);
                        await cmdInvalidate.ExecuteNonQueryAsync();
                    }

                    // 2. Insert new OTP record
                    string insertSql = @"
                        INSERT INTO OtpVerifications (UserID, Email, OtpCode, ExpiresAt, IsUsed, FailedAttempts, CreatedAt)
                        VALUES (@UserID, @Email, @OtpCode, @ExpiresAt, 0, 0, SYSUTCDATETIME());";

                    using (SqlCommand cmdInsert = new SqlCommand(insertSql, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@UserID", userId);
                        cmdInsert.Parameters.AddWithValue("@Email", recipientEmail.Trim());
                        cmdInsert.Parameters.AddWithValue("@OtpCode", otpCode);
                        cmdInsert.Parameters.AddWithValue("@ExpiresAt", expiresAt);
                        await cmdInsert.ExecuteNonQueryAsync();
                    }
                }

                // 3. Send OTP email via Gmail SMTP
                await SendEmailAsync(recipientEmail.Trim(), fullName, otpCode);

                return (true, $"A 6-digit OTP has been sent to {recipientEmail}.");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to send OTP: {ex.Message}");
            }
        }

        /// <summary>
        /// Verifies the 6-digit OTP entered by the user.
        /// </summary>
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

                    // Get the latest active OTP for this user
                    string selectSql = @"
                        SELECT TOP 1 OtpID, OtpCode, ExpiresAt, IsUsed, FailedAttempts
                        FROM OtpVerifications
                        WHERE UserID = @UserID AND IsUsed = 0
                        ORDER BY CreatedAt DESC;";

                    int otpId;
                    string storedCode;
                    DateTime expiresAt;
                    int failedAttempts;

                    using (SqlCommand cmdSelect = new SqlCommand(selectSql, conn))
                    {
                        cmdSelect.Parameters.AddWithValue("@UserID", userId);
                        using (SqlDataReader reader = await cmdSelect.ExecuteReaderAsync())
                        {
                            if (!await reader.ReadAsync())
                                return (false, "No active OTP found. Please request a new OTP.");

                            otpId = reader.GetInt32(0);
                            storedCode = reader.GetString(1);
                            expiresAt = reader.GetDateTime(2);
                            failedAttempts = reader.GetInt32(4);
                        }
                    }

                    // Check max attempts
                    if (failedAttempts >= MaxFailedAttempts)
                    {
                        await MarkOtpUsedAsync(conn, otpId);
                        return (false, "Too many wrong attempts. Please request a new OTP.");
                    }

                    // Check expiration (UTC)
                    if (DateTime.UtcNow > expiresAt)
                    {
                        await MarkOtpUsedAsync(conn, otpId);
                        return (false, "OTP has expired. Please request a new OTP.");
                    }

                    // Check code match
                    if (!string.Equals(storedCode, enteredOtp, StringComparison.Ordinal))
                    {
                        string failSql = @"
                            UPDATE OtpVerifications
                            SET FailedAttempts = FailedAttempts + 1
                            WHERE OtpID = @OtpID;";

                        using (SqlCommand cmdFail = new SqlCommand(failSql, conn))
                        {
                            cmdFail.Parameters.AddWithValue("@OtpID", otpId);
                            await cmdFail.ExecuteNonQueryAsync();
                        }

                        int remaining = MaxFailedAttempts - (failedAttempts + 1);
                        return (false, remaining > 0
                            ? $"Invalid OTP. {remaining} attempt(s) remaining."
                            : "Too many wrong attempts. Please request a new OTP.");
                    }

                    // Valid OTP -> mark as used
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
            string sql = "UPDATE OtpVerifications SET IsUsed = 1 WHERE OtpID = @OtpID;";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@OtpID", otpId);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static string GenerateSixDigitOtp()
        {
            int number = RandomNumberGenerator.GetInt32(100000, 1000000);
            return number.ToString();
        }

        private async Task SendEmailAsync(string toEmail, string fullName, string otpCode)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_senderName, _senderEmail));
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

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(_senderEmail, _appPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        private static string GetEnvValue(string key, string fallback)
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

            return Environment.GetEnvironmentVariable(key) ?? fallback;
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
            {
                if (File.Exists(path))
                    return path;
            }

            return null;
        }
    }
}