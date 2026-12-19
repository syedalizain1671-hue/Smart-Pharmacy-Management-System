namespace SmartPharmacySystem.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlHeader = null!;
        private Label lblTitle = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private Button btnRefresh = null!;
        private Button btnExportCsv = null!;
        private Button btnPrint = null!;

        private TableLayoutPanel tlpKpis = null!;
        private Label lblRevenueVal = null!;
        private Label lblOrdersVal = null!;
        private Label lblAlertsVal = null!;
        private Label lblRecallsVal = null!;

        private TabControl tabReports = null!;
        private TabPage tabSales = null!;
        private TabPage tabInventory = null!;
        private TabPage tabRecall = null!;

        private DataGridView dgvSales = null!;
        private DataGridView dgvInventory = null!;
        private DataGridView dgvRecall = null!;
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
            Text = "SAHA Care Pharmacy - Reports & Analytics";
            Size = new Size(1280, 740);
            MinimumSize = new Size(1020, 620);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            // Header (Emerald/Teal brand bar)
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(13, 106, 86),
                Padding = new Padding(18, 0, 18, 0)
            };

            lblTitle = new Label
            {
                Text = "SAHA Care Reports",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 20)
            };

            var flowFilters = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 690,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 17, 0, 0),
                BackColor = Color.Transparent
            };

            btnPrint = CreateActionButton("Print Report", 110, Color.FromArgb(15, 23, 42), Color.White);
            btnExportCsv = CreateActionButton("Export CSV", 110, Color.White, Color.FromArgb(13, 106, 86));
            btnRefresh = CreateActionButton("Refresh", 95, Color.FromArgb(30, 64, 175), Color.White);

            dtpTo = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 115,
                Margin = new Padding(6, 5, 12, 0)
            };
            var lblTo = new Label
            {
                Text = "To:",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(8, 9, 2, 0)
            };

            dtpFrom = new DateTimePicker
            {
                Format = DateTimePickerFormat.Short,
                Width = 115,
                Margin = new Padding(6, 5, 6, 0)
            };
            var lblFrom = new Label
            {
                Text = "From:",
                ForeColor = Color.White,
                AutoSize = true,
                Margin = new Padding(8, 9, 2, 0)
            };

            flowFilters.Controls.AddRange(new Control[]
            {
                btnPrint, btnExportCsv, btnRefresh, dtpTo, lblTo, dtpFrom, lblFrom
            });

            pnlHeader.Controls.AddRange(new Control[] { lblTitle, flowFilters });

            // KPI Strip
            tlpKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 128,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(16, 14, 16, 8),
                BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++)
                tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tlpKpis.Controls.Add(CreateKpiCard("Revenue (PKR)", out lblRevenueVal, Color.FromArgb(13, 106, 86)), 0, 0);
            tlpKpis.Controls.Add(CreateKpiCard("Invoices / Sales", out lblOrdersVal, Color.FromArgb(30, 64, 175)), 1, 0);
            tlpKpis.Controls.Add(CreateKpiCard("Stock / Expiry Alerts", out lblAlertsVal, Color.FromArgb(217, 119, 6)), 2, 0);
            tlpKpis.Controls.Add(CreateKpiCard("Recalled Batches", out lblRecallsVal, Color.FromArgb(185, 28, 28)), 3, 0);

            // Tabs
            tabReports = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(12, 6)
            };

            tabSales = new TabPage("Sales & Revenue");
            tabInventory = new TabPage("Inventory Summary");
            tabRecall = new TabPage("Batch Recall Report");

            dgvSales = CreateGrid();
            dgvInventory = CreateGrid();
            dgvRecall = CreateGrid();

            tabSales.Controls.Add(dgvSales);
            tabInventory.Controls.Add(dgvInventory);
            tabRecall.Controls.Add(dgvRecall);

            tabReports.TabPages.AddRange(new[] { tabSales, tabInventory, tabRecall });

            var pnlTabsWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16, 4, 16, 8)
            };
            pnlTabsWrapper.Controls.Add(tabReports);

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                Padding = new Padding(18, 7, 18, 0),
                Text = "Ready",
                BackColor = Color.White,
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            Controls.Add(pnlTabsWrapper);
            Controls.Add(tlpKpis);
            Controls.Add(pnlHeader);
            Controls.Add(lblStatus);
        }

        private static Button CreateActionButton(string text, int width, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                Margin = new Padding(8, 0, 0, 0),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Panel CreateKpiCard(string title, out Label valueLabel, Color accent)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = accent
            };

            var lbl = new Label
            {
                Text = title,
                Location = new Point(14, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            valueLabel = new Label
            {
                Text = "0",
                Location = new Point(14, 46),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accent
            };

            card.Controls.AddRange(new Control[] { stripe, lbl, valueLabel });
            return card;
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 36;
            grid.RowTemplate.Height = 29;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            return grid;
        }
    }
}