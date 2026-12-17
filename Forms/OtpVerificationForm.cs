using SmartPharmacySystem.Services;

namespace SmartPharmacySystem.Forms
{
    public class OtpVerificationForm : Form
    {
        private readonly int _userId;
        private readonly string _email;
        private readonly string _fullName;
        private readonly OtpService _otpService = new();

        private Label lblInfo = null!;
        private TextBox txtOtp = null!;
        private Button btnVerify = null!;
        private Button btnResend = null!;
        private Label lblStatus = null!;

        public bool IsOtpVerified { get; private set; }

        public OtpVerificationForm(int userId, string email, string fullName = "Pharmacist", bool autoSendOnLoad = true)
        {
            _userId = userId;
            _email = email;
            _fullName = fullName;

            BuildUi();

            if (autoSendOnLoad)
            {
                Shown += async (_, _) => await SendOtpAsync();
            }
        }

        private void BuildUi()
        {
            Text = "Pharmacist OTP Verification";
            Size = new Size(400, 230);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            lblInfo = new Label
            {
                Text = $"Enter the 6-digit OTP sent to:\n{_email}",
                Location = new Point(25, 20),
                Size = new Size(340, 40)
            };

            txtOtp = new TextBox
            {
                Location = new Point(25, 68),
                Size = new Size(160, 28),
                MaxLength = 6,
                Font = new Font("Segoe UI", 12)
            };

            btnVerify = new Button
            {
                Text = "Verify OTP",
                Location = new Point(195, 68),
                Size = new Size(170, 30)
            };
            btnVerify.Click += async (_, _) => await VerifyOtpAsync();

            btnResend = new Button
            {
                Text = "Resend OTP",
                Location = new Point(25, 110),
                Size = new Size(120, 28)
            };
            btnResend.Click += async (_, _) => await SendOtpAsync();

            lblStatus = new Label
            {
                Text = "",
                Location = new Point(25, 148),
                Size = new Size(340, 35)
            };
            StartPosition = FormStartPosition.CenterScreen;   // CenterParent ki jagah (test mein parent nahi hota)
            AcceptButton = btnVerify;                          // Enter dabane se verify ho
            txtOtp.KeyPress += (_, e) =>                       // sirf digits allow
                e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);

            Controls.AddRange(new Control[] { lblInfo, txtOtp, btnVerify, btnResend, lblStatus });
        }

        private async Task SendOtpAsync()
        {
            SetBusy(true, "Sending OTP...");
            var result = await _otpService.SendOtpAsync(_userId, _email, _fullName);
            lblStatus.Text = result.Message;
            SetBusy(false);
        }

        private async Task VerifyOtpAsync()
        {
            SetBusy(true, "Verifying...");
            var result = await _otpService.VerifyOtpAsync(_userId, txtOtp.Text);
            lblStatus.Text = result.Message;

            if (result.IsValid)
            {
                IsOtpVerified = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy, string? statusText = null)
        {
            btnVerify.Enabled = !busy;
            btnResend.Enabled = !busy;
            txtOtp.Enabled = !busy;
            if (statusText != null) lblStatus.Text = statusText;
        }
    }
}