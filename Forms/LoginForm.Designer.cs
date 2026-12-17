namespace SmartPharmacySystem.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlLeft = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;

        private Label lblLoginHeading = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Label lblStatus = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Smart Pharmacy Management System - Login";
            Size = new Size(760, 500);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);

            pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = Color.FromArgb(24, 90, 157)
            };

            lblBrandTitle = new Label
            {
                Text = "Smart\nPharmacy\nSystem",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Location = new Point(28, 80),
                Size = new Size(210, 130)
            };

            lblBrandSubtitle = new Label
            {
                Text = "Secure Pharmacist Login\nwith Email OTP Verification",
                ForeColor = Color.FromArgb(219, 234, 254),
                Font = new Font("Segoe UI", 10),
                Location = new Point(28, 225),
                Size = new Size(210, 50)
            };

            pnlLeft.Controls.AddRange(new Control[] { lblBrandTitle, lblBrandSubtitle });

            lblLoginHeading = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(305, 25),
                AutoSize = true
            };

            lblUsername = MakeLabel("Username", 85);
            txtUsername = MakeTextBox(110, false);

            lblEmail = MakeLabel("Email (OTP will be sent here)", 160);
            txtEmail = MakeTextBox(185, false);

            lblPassword = MakeLabel("Password", 235);
            txtPassword = MakeTextBox(260, true);

            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(305, 302),
                AutoSize = true
            };

            btnLogin = new Button
            {
                Text = "Login and Send OTP",
                Location = new Point(305, 340),
                Size = new Size(395, 42),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(24, 90, 157),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(185, 28, 28),
                Location = new Point(305, 392),
                Size = new Size(395, 45)
            };

            AcceptButton = btnLogin;

            Controls.AddRange(new Control[]
            {
                pnlLeft, lblLoginHeading,
                lblUsername, txtUsername,
                lblEmail, txtEmail,
                lblPassword, txtPassword,
                chkShowPassword, btnLogin, lblStatus
            });
        }

        private static Label MakeLabel(string text, int y) => new Label
        {
            Text = text,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Location = new Point(305, y),
            AutoSize = true
        };

        private static TextBox MakeTextBox(int y, bool password) => new TextBox
        {
            Location = new Point(305, y),
            Size = new Size(395, 34),
            Font = new Font("Segoe UI", 11),
            UseSystemPasswordChar = password
        };
    }
}