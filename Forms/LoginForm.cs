using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            chkShowPassword.CheckedChanged += (_, _) =>
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnLogin.Click += async (_, _) => await HandleLoginAsync();
        }

        private async Task HandleLoginAsync()
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || email == "" || password == "")
            {
                ShowError("Please enter username, email and password.");
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email address.");
                return;
            }

            SetBusy(true, "Checking credentials...");

            try
            {
                var user = await AuthenticateUserAsync(username, password);
                if (user == null)
                {
                    SetBusy(false);
                    ShowError("Invalid username or password.");
                    return;
                }

                lblStatus.ForeColor = Color.FromArgb(24, 90, 157);
                lblStatus.Text = "Credentials valid. Opening OTP verification...";

                // OTP usi email par jayega jo user ne likhi
                using (var otpForm = new OtpVerificationForm(
                    user.Value.UserId, email, user.Value.FullName, autoSendOnLoad: true))
                {
                    DialogResult result = otpForm.ShowDialog(this);

                    if (result != DialogResult.OK || !otpForm.IsOtpVerified)
                    {
                        SetBusy(false);
                        ShowError("OTP verification was cancelled or failed.");
                        return;
                    }
                }

                UserSession.UserID = user.Value.UserId;
                UserSession.Username = user.Value.Username;
                UserSession.FullName = user.Value.FullName;
                UserSession.Role = user.Value.Role;
                UserSession.Email = email;

                Hide();
                using (var dashboard = new DashboardForm())
                {
                    dashboard.ShowDialog();
                }

                // Logout => UserID 0 => login wapas. Dashboard ki X => app band.
                if (UserSession.UserID != 0)
                {
                    Close();
                    return;
                }

                txtPassword.Clear();
                lblStatus.Text = string.Empty;
                SetBusy(false);
                Show();
            }
            catch (Exception ex)
            {
                SetBusy(false);
                ShowError($"Login error: {ex.Message}");
            }
        }

        private static async Task<(int UserId, string Username, string FullName, string Role)?>
            AuthenticateUserAsync(string username, string password)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            await conn.OpenAsync();

            string sql = @"
                SELECT TOP 1 UserID, Username, FullName, Role, PasswordHash
                FROM Users
                WHERE Username = @Username AND IsActive = 1;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Username", username);

            using SqlDataReader reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return null;

            string storedHash = reader.IsDBNull(4) ? string.Empty : reader.GetString(4);
            string inputHash = Convert.ToHexString(
                SHA256.HashData(Encoding.UTF8.GetBytes(password)));

            if (!string.Equals(storedHash, inputHash, StringComparison.OrdinalIgnoreCase))
                return null;

            return (reader.GetInt32(0),
                    reader.GetString(1),
                    reader.IsDBNull(2) ? "Pharmacist" : reader.GetString(2),
                    reader.IsDBNull(3) ? "Pharmacist" : reader.GetString(3));
        }

        private static bool IsValidEmail(string email)
        {
            try { return new MailAddress(email).Address == email; }
            catch { return false; }
        }

        private void ShowError(string message)
        {
            lblStatus.ForeColor = Color.FromArgb(185, 28, 28);
            lblStatus.Text = message;
        }

        private void SetBusy(bool busy, string? statusText = null)
        {
            txtUsername.Enabled = !busy;
            txtEmail.Enabled = !busy;
            txtPassword.Enabled = !busy;
            chkShowPassword.Enabled = !busy;
            btnLogin.Enabled = !busy;
            if (statusText != null)
            {
                lblStatus.ForeColor = Color.FromArgb(24, 90, 157);
                lblStatus.Text = statusText;
            }
        }
    }
}