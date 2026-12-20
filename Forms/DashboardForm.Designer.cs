namespace SmartPharmacySystem.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlHeader = null!;
        private Panel pnlHeaderRight = null!;
        private Panel pnlSidebar = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel tlpCards = null!;

        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Button btnRefresh = null!;
        private Button btnBatchRecall = null!;
        private Button btnLogout = null!;

        private Button btnNavDashboard = null!;
        private Button btnNavInventory = null!;
        private Button btnNavSales = null!;
        private Button btnNavWastePrediction = null!;
        private Button btnNavSuppliers = null!;
        private Button btnNavManagePurchases = null!;
        private Button btnNavPurchaseHistory = null!;
        private Button btnNavBatchRecall = null!;
        private Button btnNavReports = null!;
        private Button btnNavUsers = null!;

        private Label lblTotalStockVal = null!;
        private Label lblLowStockVal = null!;
        private Label lblExpiringVal = null!;
        private Label lblTotalSalesVal = null!;

        private Label lblGridHeading = null!;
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
            Text = "SAHA Care Pharmacy - Dashboard";
            Size = new Size(1280, 720);
            MinimumSize = new Size(1050, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.FromArgb(13, 106, 86),
                Padding = new Padding(20, 0, 20, 0)
            };

            lblTitle = new Label
            {
                Text = "SAHA Care Pharmacy",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 18)
            };

            lblUserInfo = new Label
            {
                Text = "Logged in: Pharmacist",
                ForeColor = Color.FromArgb(209, 250, 229),
                Font = new Font("Segoe UI", 9.5f),
                AutoSize = true,
                Location = new Point(275, 25)
            };

            pnlHeaderRight = new Panel
            {
                Dock = DockStyle.Right,
                Width = 330,
                BackColor = Color.Transparent
            };

            btnRefresh = CreateHeaderButton("Refresh", 92, 10, Color.White, Color.FromArgb(13, 106, 86));
            btnBatchRecall = CreateHeaderButton("Batch Recall", 110, 112, Color.FromArgb(217, 119, 6), Color.White);
            btnLogout = CreateHeaderButton("Logout", 92, 232, Color.FromArgb(185, 28, 28), Color.White);

            pnlHeaderRight.Controls.AddRange(new Control[] { btnRefresh, btnBatchRecall, btnLogout });
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, lblUserInfo, pnlHeaderRight });

            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(10, 16, 10, 16)
            };

            btnNavDashboard = CreateNavButton("Dashboard", 16, true);
            btnNavInventory = CreateNavButton("Medicines & Inventory", 62, false);
            btnNavSales = CreateNavButton("Sales & Billing", 108, false);
            btnNavWastePrediction = CreateNavButton("Waste Prediction", 154, false);
            btnNavSuppliers = CreateNavButton("Suppliers & Purchases", 200, false);
            btnNavManagePurchases = CreateNavButton("Manage Purchases", 246, false);
            btnNavPurchaseHistory = CreateNavButton("Report History", 292, false);
            btnNavBatchRecall = CreateNavButton("Batch Recall", 338, false);
            btnNavReports = CreateNavButton("Reports", 384, false);
            btnNavUsers = CreateNavButton("User Management", 430, false);

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnNavDashboard, btnNavInventory, btnNavSales, btnNavWastePrediction,
                btnNavSuppliers,btnNavManagePurchases, btnNavPurchaseHistory, btnNavBatchRecall, btnNavReports, btnNavUsers
            });

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(241, 245, 249),
                Padding = new Padding(20, 18, 20, 12)
            };

            tlpCards = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 140,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++)
                tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpCards.Controls.Add(CreateKpiCard("Total Stock Units", out lblTotalStockVal, Color.FromArgb(13, 106, 86)), 0, 0);
            tlpCards.Controls.Add(CreateKpiCard("Low Stock Alerts", out lblLowStockVal, Color.FromArgb(217, 119, 6)), 1, 0);
            tlpCards.Controls.Add(CreateKpiCard("Expiring (30 Days)", out lblExpiringVal, Color.FromArgb(185, 28, 28)), 2, 0);
            tlpCards.Controls.Add(CreateKpiCard("Total Sales", out lblTotalSalesVal, Color.FromArgb(30, 64, 175)), 3, 0);

            lblGridHeading = new Label
            {
                Text = "Stock & Expiry Alerts Overview",
                Dock = DockStyle.Top,
                Height = 42,
                Padding = new Padding(2, 12, 0, 4),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59)
            };

            lblStatus = new Label
            {
                Text = "Ready",
                Dock = DockStyle.Bottom,
                Height = 28,
                Padding = new Padding(2, 8, 0, 0),
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            dgvAlerts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            dgvAlerts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgvAlerts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAlerts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvAlerts.ColumnHeadersHeight = 36;
            dgvAlerts.RowTemplate.Height = 30;
            dgvAlerts.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            pnlContent.Controls.Add(dgvAlerts);
            pnlContent.Controls.Add(lblStatus);
            pnlContent.Controls.Add(lblGridHeading);
            pnlContent.Controls.Add(tlpCards);

            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlHeader);
        }

        private static Button CreateHeaderButton(string text, int width, int left, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                Location = new Point(left, 17),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Button CreateNavButton(string text, int top, bool isActive)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(10, top),
                Size = new Size(200, 38),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Font = new Font("Segoe UI", 9.5f, isActive ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.White,
                BackColor = isActive ? Color.FromArgb(13, 106, 86) : Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Panel CreateKpiCard(string title, out Label valueLabel, Color accentColor)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 14, 0),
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
                Location = new Point(14, 18),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = "0",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(14, 56),
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] { stripe, lblTitleCard, valueLabel });
            return panel;
        }
    }
}