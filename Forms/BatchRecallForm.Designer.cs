namespace SmartPharmacySystem.Forms
{
    partial class BatchRecallForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlTop = null!;
        private Label lblHeading = null!;
        private Button btnRefresh = null!;
        private Button btnMarkRecalled = null!;
        private Button btnExportReport = null!;

        private SplitContainer splitMain = null!;
        private Panel pnlLeft = null!;
        private Label lblBatches = null!;
        private DataGridView dgvBatches = null!;

        private Panel pnlRight = null!;
        private Panel pnlSummary = null!;
        private TableLayoutPanel tlpMetrics = null!;
        private Label lblRemainingVal = null!;
        private Label lblSoldVal = null!;
        private Label lblCustomersVal = null!;
        private TextBox txtSearch = null!;
        private TextBox txtReason = null!;
        private Label lblCustomers = null!;
        private DataGridView dgvCustomers = null!;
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
            Text = "SAHA Care Pharmacy - Batch Recall & Customer Tracking";
            Size = new Size(1240, 700);
            MinimumSize = new Size(1020, 600);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            // Top Header (FlowLayoutPanel so buttons never clip)
            pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(16, 0, 16, 0)
            };

            lblHeading = new Label
            {
                Text = "Batch Recall & Tracking",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 17)
            };

            var flowActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 425,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 14, 0, 0),
                BackColor = Color.Transparent
            };

            btnExportReport = CreateTopButton("Export Recall CSV", 150, Color.FromArgb(13, 106, 86));
            btnMarkRecalled = CreateTopButton("Mark Recalled", 135, Color.FromArgb(185, 28, 28));
            btnRefresh = CreateTopButton("Refresh", 95, Color.FromArgb(51, 65, 85));

            flowActions.Controls.AddRange(new Control[] { btnExportReport, btnMarkRecalled, btnRefresh });
            pnlTop.Controls.AddRange(new Control[] { lblHeading, flowActions });

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 30,
                Padding = new Padding(16, 7, 16, 0),
                Text = "Ready",
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.White
            };

            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Panel1MinSize = 0,
                Panel2MinSize = 0,
                SplitterWidth = 6,
                BackColor = Color.FromArgb(226, 232, 240)
            };

            // Left: Medicine Batches (compact, responsive)
            pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            lblBatches = new Label
            {
                Text = "Medicine Batches",
                Dock = DockStyle.Top,
                Height = 32,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            dgvBatches = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlLeft.Controls.Add(dgvBatches);
            pnlLeft.Controls.Add(lblBatches);

            // Right: Summary + Search + Reason + Affected Customers
            pnlRight = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            pnlSummary = new Panel
            {
                Dock = DockStyle.Top,
                Height = 205,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12)
            };

            tlpMetrics = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 38,
                ColumnCount = 3,
                RowCount = 1
            };
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40f));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28f));
            tlpMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

            lblRemainingVal = CreateMetricLabel("Remaining: 0", Color.FromArgb(13, 106, 86));
            lblSoldVal = CreateMetricLabel("Sold: 0", Color.FromArgb(217, 119, 6));
            lblCustomersVal = CreateMetricLabel("Customers: 0", Color.FromArgb(185, 28, 28));

            tlpMetrics.Controls.Add(lblRemainingVal, 0, 0);
            tlpMetrics.Controls.Add(lblSoldVal, 1, 0);
            tlpMetrics.Controls.Add(lblCustomersVal, 2, 0);

            var lblSearch = new Label
            {
                Text = "Search medicine or batch:",
                Location = new Point(12, 54),
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtSearch = new TextBox
            {
                Location = new Point(12, 74),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Size = new Size(pnlSummary.Width - 40, 30),
                PlaceholderText = "Type medicine name or batch number..."
            };

            var lblReason = new Label
            {
                Text = "Recall Reason (for audit / report):",
                Location = new Point(12, 114),
                AutoSize = true,
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            txtReason = new TextBox
            {
                Location = new Point(12, 136),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Size = new Size(pnlSummary.Width - 40, 34),
                PlaceholderText = "e.g., Manufacturer quality alert / storage temperature breach"
            };

            pnlSummary.Controls.AddRange(new Control[]
            {
                tlpMetrics, lblSearch, txtSearch, lblReason, txtReason
            });

            lblCustomers = new Label
            {
                Text = "Affected Customers (Purchased Selected Batch)",
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(0, 12, 0, 0),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42)
            };

            dgvCustomers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlRight.Controls.Add(dgvCustomers);
            pnlRight.Controls.Add(lblCustomers);
            pnlRight.Controls.Add(pnlSummary);

            splitMain.Panel1.Controls.Add(pnlLeft);
            splitMain.Panel2.Controls.Add(pnlRight);

            Controls.Add(splitMain);
            Controls.Add(lblStatus);
            Controls.Add(pnlTop);

            Shown += (_, _) =>
            {
                ApplySplitRatio();
                Resize += (_, _) => ApplySplitRatio();
            };
        }

        private void ApplySplitRatio()
        {
            if (!IsHandleCreated || splitMain.Width <= 0)
                return;

            int minLeft = 300;
            int minRight = 360;
            int available = splitMain.Width - splitMain.SplitterWidth;

            if (available < minLeft + minRight)
            {
                splitMain.Panel1MinSize = 0;
                splitMain.Panel2MinSize = 0;
                splitMain.SplitterDistance = Math.Max(0, available / 2);
                return;
            }

            splitMain.Panel1MinSize = minLeft;
            splitMain.Panel2MinSize = minRight;

            int desired = (int)(splitMain.Width * 0.54);
            splitMain.SplitterDistance = Math.Clamp(desired, minLeft, available - minRight);
        }

        private static Button CreateTopButton(string text, int width, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                Margin = new Padding(8, 0, 0, 0),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private static Label CreateMetricLabel(string text, Color color)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = color
            };
        }
    }
}