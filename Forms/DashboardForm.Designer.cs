namespace SmartPharmacySystem.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Button btnRefresh = null!;
        private Button btnBatchRecall = null!;
        private Button btnLogout = null!;

        private Label lblTotalStockVal = null!;
        private Label lblLowStockVal = null!;
        private Label lblExpiringVal = null!;
        private Label lblTotalSalesVal = null!;

        private DataGridView dgvAlerts = null!;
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
            Text = "Smart Pharmacy Management System - Dashboard";
            Size = new Size(1020, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            // Top Header Panel
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(24, 90, 157),
                Padding = new Padding(16, 0, 16, 0)
            };

            lblTitle = new Label
            {
                Text = "Smart Pharmacy Dashboard",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 18)
            };

            lblUserInfo = new Label
            {
                Text = "Logged in: Pharmacist",
                ForeColor = Color.FromArgb(220, 235, 250),
                Font = new Font("Segoe UI", 10),
                AutoSize = true,
                Location = new Point(340, 25)
            };

            btnRefresh = new Button
            {
                Text = "Refresh",
                Size = new Size(85, 34),
                Location = new Point(660, 18),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(24, 90, 157),
                FlatStyle = FlatStyle.Flat
            };

            btnBatchRecall = new Button
            {
                Text = "Batch Recall",
                Size = new Size(110, 34),
                Location = new Point(755, 18),
                BackColor = Color.FromArgb(217, 119, 6),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnLogout = new Button
            {
                Text = "Logout",
                Size = new Size(90, 34),
                Location = new Point(875, 18),
                BackColor = Color.FromArgb(185, 28, 28),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            pnlHeader.Controls.AddRange(new Control[]
            {
                lblTitle, lblUserInfo, btnRefresh, btnBatchRecall, btnLogout
            });

            // 4 KPI Cards
            var card1 = CreateKpiCard("Total Stock Units", out lblTotalStockVal, Color.FromArgb(2, 132, 199), 20);
            var card2 = CreateKpiCard("Low Stock Alerts", out lblLowStockVal, Color.FromArgb(217, 119, 6), 265);
            var card3 = CreateKpiCard("Expiring (30 Days)", out lblExpiringVal, Color.FromArgb(185, 28, 28), 510);
            var card4 = CreateKpiCard("Total Sales", out lblTotalSalesVal, Color.FromArgb(21, 128, 61), 755);

            var lblGridHeading = new Label
            {
                Text = "Stock & Expiry Alerts Overview",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 225),
                AutoSize = true
            };

            dgvAlerts = new DataGridView
            {
                Location = new Point(20, 255),
                Size = new Size(965, 305),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            lblStatus = new Label
            {
                Text = "Ready",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(20, 572),
                Size = new Size(965, 25)
            };

            Controls.AddRange(new Control[]
            {
                pnlHeader, card1, card2, card3, card4,
                lblGridHeading, dgvAlerts, lblStatus
            });
        }

        private static Panel CreateKpiCard(string title, out Label valueLabel, Color accentColor, int xPos)
        {
            var panel = new Panel
            {
                Location = new Point(xPos, 92),
                Size = new Size(225, 115),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = accentColor
            };

            var lblTitleCard = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(12, 16),
                Size = new Size(200, 24)
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(12, 48),
                Size = new Size(200, 45)
            };

            panel.Controls.AddRange(new Control[] { stripe, lblTitleCard, valueLabel });
            return panel;
        }
    }
}