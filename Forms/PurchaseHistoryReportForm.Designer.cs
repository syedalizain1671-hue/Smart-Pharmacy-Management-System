namespace SmartPharmacySystem.Forms;

partial class PurchaseHistoryReportForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblBrandTitle = null!;
    private Label lblSubTitle = null!;
    private Button btnRefresh = null!;

    private Panel pnlFilters = null!;
    private Label lblFilterSupplier = null!;
    private ComboBox cmbFilterSupplier = null!;
    private Label lblSearchInvoice = null!;
    private TextBox txtSearchInvoice = null!;
    private Label lblFromDate = null!;
    private DateTimePicker dtpFromDate = null!;
    private Label lblToDate = null!;
    private DateTimePicker dtpToDate = null!;
    private Button btnFilter = null!;
    private Button btnResetFilters = null!;

    private SplitContainer splitHistory = null!;
    private Panel pnlPurchasesCard = null!;
    private Label lblPurchasesHeading = null!;
    private DataGridView gridPurchases = null!;

    private Panel pnlDetailsCard = null!;
    private Label lblDetailsHeading = null!;
    private DataGridView gridPurchaseDetails = null!;

    private Panel pnlSupplierReportCard = null!;
    private Label lblSupplierReportHeading = null!;
    private DataGridView gridSupplierSummary = null!;

    private Panel pnlSummaryFooter = null!;
    private Label lblTotalPurchasesCount = null!;
    private Label lblTotalSpent = null!;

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
        Color greenHeader = Color.FromArgb(25, 123, 86);
        Color navyDark = Color.FromArgb(28, 37, 52);
        Color navyAccent = Color.FromArgb(42, 63, 95);
        Color bgLight = Color.FromArgb(238, 242, 246);
        Color borderGray = Color.FromArgb(208, 215, 222);

        pnlHeader = new Panel();
        lblBrandTitle = new Label();
        lblSubTitle = new Label();
        btnRefresh = new Button();

        pnlFilters = new Panel();
        lblFilterSupplier = new Label();
        cmbFilterSupplier = new ComboBox();
        lblSearchInvoice = new Label();
        txtSearchInvoice = new TextBox();
        lblFromDate = new Label();
        dtpFromDate = new DateTimePicker();
        lblToDate = new Label();
        dtpToDate = new DateTimePicker();
        btnFilter = new Button();
        btnResetFilters = new Button();

        splitHistory = new SplitContainer();
        pnlPurchasesCard = new Panel();
        lblPurchasesHeading = new Label();
        gridPurchases = new DataGridView();

        pnlDetailsCard = new Panel();
        lblDetailsHeading = new Label();
        gridPurchaseDetails = new DataGridView();

        pnlSupplierReportCard = new Panel();
        lblSupplierReportHeading = new Label();
        gridSupplierSummary = new DataGridView();

        pnlSummaryFooter = new Panel();
        lblTotalPurchasesCount = new Label();
        lblTotalSpent = new Label();

        pnlHeader.SuspendLayout();
        pnlFilters.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitHistory).BeginInit();
        splitHistory.Panel1.SuspendLayout();
        splitHistory.Panel2.SuspendLayout();
        splitHistory.SuspendLayout();
        pnlPurchasesCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPurchases).BeginInit();
        pnlDetailsCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPurchaseDetails).BeginInit();
        pnlSupplierReportCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSupplierSummary).BeginInit();
        pnlSummaryFooter.SuspendLayout();
        SuspendLayout();

        // pnlHeader
        pnlHeader.BackColor = greenHeader;
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 56;
        pnlHeader.Padding = new Padding(16, 0, 16, 0);

        lblBrandTitle.AutoSize = true;
        lblBrandTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblBrandTitle.ForeColor = Color.White;
        lblBrandTitle.Location = new Point(16, 14);
        lblBrandTitle.Text = "Purchase History & Supplier Reports";

        lblSubTitle.AutoSize = true;
        lblSubTitle.Font = new Font("Segoe UI", 9.5F);
        lblSubTitle.ForeColor = Color.FromArgb(215, 244, 232);
        lblSubTitle.Location = new Point(350, 18);
        lblSubTitle.UseMnemonic = false;
        lblSubTitle.Text = "Invoices, Line Items & Supplier Totals";

        btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefresh.BackColor = navyDark;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(950, 12);
        btnRefresh.Size = new Size(105, 32);
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;

        pnlHeader.Controls.Add(lblBrandTitle);
        pnlHeader.Controls.Add(lblSubTitle);
        pnlHeader.Controls.Add(btnRefresh);

        // pnlFilters
        pnlFilters.BackColor = Color.White;
        pnlFilters.Dock = DockStyle.Top;
        pnlFilters.Height = 66;
        pnlFilters.Padding = new Padding(12, 8, 12, 8);

        StyleFilterLabel(lblFilterSupplier, "Supplier", 12, 10, navyDark);
        cmbFilterSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFilterSupplier.Font = new Font("Segoe UI", 9.5F);
        cmbFilterSupplier.Location = new Point(12, 29);
        cmbFilterSupplier.Size = new Size(210, 25);

        StyleFilterLabel(lblSearchInvoice, "Invoice No.", 234, 10, navyDark);
        txtSearchInvoice.Font = new Font("Segoe UI", 9.5F);
        txtSearchInvoice.Location = new Point(234, 29);
        txtSearchInvoice.PlaceholderText = "Search invoice...";
        txtSearchInvoice.Size = new Size(150, 25);

        StyleFilterLabel(lblFromDate, "From Date", 396, 10, navyDark);
        dtpFromDate.Font = new Font("Segoe UI", 9.5F);
        dtpFromDate.Format = DateTimePickerFormat.Short;
        dtpFromDate.Location = new Point(396, 29);
        dtpFromDate.Size = new Size(125, 25);

        StyleFilterLabel(lblToDate, "To Date", 533, 10, navyDark);
        dtpToDate.Font = new Font("Segoe UI", 9.5F);
        dtpToDate.Format = DateTimePickerFormat.Short;
        dtpToDate.Location = new Point(533, 29);
        dtpToDate.Size = new Size(125, 25);

        btnFilter.BackColor = greenHeader;
        btnFilter.FlatAppearance.BorderSize = 0;
        btnFilter.FlatStyle = FlatStyle.Flat;
        btnFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnFilter.ForeColor = Color.White;
        btnFilter.Location = new Point(672, 28);
        btnFilter.Size = new Size(95, 27);
        btnFilter.Text = "Filter";
        btnFilter.UseVisualStyleBackColor = false;

        btnResetFilters.BackColor = navyDark;
        btnResetFilters.FlatAppearance.BorderSize = 0;
        btnResetFilters.FlatStyle = FlatStyle.Flat;
        btnResetFilters.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnResetFilters.ForeColor = Color.White;
        btnResetFilters.Location = new Point(775, 28);
        btnResetFilters.Size = new Size(95, 27);
        btnResetFilters.Text = "Reset";
        btnResetFilters.UseVisualStyleBackColor = false;

        pnlFilters.Controls.AddRange([
            lblFilterSupplier, cmbFilterSupplier,
            lblSearchInvoice, txtSearchInvoice,
            lblFromDate, dtpFromDate,
            lblToDate, dtpToDate,
            btnFilter, btnResetFilters
        ]);

        // splitHistory
        splitHistory.BackColor = bgLight;
        splitHistory.Dock = DockStyle.Fill;
        splitHistory.FixedPanel = FixedPanel.Panel2;
        splitHistory.IsSplitterFixed = true;
        splitHistory.Padding = new Padding(12, 8, 12, 8);
        splitHistory.Size = new Size(1056, 492);
        splitHistory.Panel1MinSize = 260;
        splitHistory.Panel2MinSize = 360;
        splitHistory.SplitterDistance = 670;

        // pnlPurchasesCard (Left: Purchases List + Selected Purchase Items)
        pnlPurchasesCard.BackColor = Color.White;
        pnlPurchasesCard.Dock = DockStyle.Fill;
        pnlPurchasesCard.Padding = new Padding(10);

        lblPurchasesHeading.AutoSize = true;
        lblPurchasesHeading.Dock = DockStyle.Top;
        lblPurchasesHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblPurchasesHeading.ForeColor = navyDark;
        lblPurchasesHeading.Padding = new Padding(0, 0, 0, 6);
        lblPurchasesHeading.Text = "Purchase History";

        StyleGrid(gridPurchases, navyDark, navyAccent, borderGray);
        gridPurchases.Height = 220;
        gridPurchases.Dock = DockStyle.Top;

        pnlDetailsCard.BackColor = Color.White;
        pnlDetailsCard.Dock = DockStyle.Fill;
        pnlDetailsCard.Padding = new Padding(0, 8, 0, 0);

        lblDetailsHeading.AutoSize = true;
        lblDetailsHeading.Dock = DockStyle.Top;
        lblDetailsHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblDetailsHeading.ForeColor = navyDark;
        lblDetailsHeading.Padding = new Padding(0, 0, 0, 6);
        lblDetailsHeading.Text = "Selected Purchase Items";

        StyleGrid(gridPurchaseDetails, navyDark, navyAccent, borderGray);
        gridPurchaseDetails.Dock = DockStyle.Fill;

        pnlDetailsCard.Controls.Add(gridPurchaseDetails);
        pnlDetailsCard.Controls.Add(lblDetailsHeading);

        pnlPurchasesCard.Controls.Add(pnlDetailsCard);
        pnlPurchasesCard.Controls.Add(gridPurchases);
        pnlPurchasesCard.Controls.Add(lblPurchasesHeading);
        splitHistory.Panel1.Controls.Add(pnlPurchasesCard);

        // pnlSupplierReportCard (Right: Supplier Purchase Summary Report)
        pnlSupplierReportCard.BackColor = Color.White;
        pnlSupplierReportCard.Dock = DockStyle.Fill;
        pnlSupplierReportCard.Padding = new Padding(10);

        lblSupplierReportHeading.AutoSize = true;
        lblSupplierReportHeading.Dock = DockStyle.Top;
        lblSupplierReportHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSupplierReportHeading.ForeColor = navyDark;
        lblSupplierReportHeading.Padding = new Padding(0, 0, 0, 6);
        lblSupplierReportHeading.Text = "Supplier Summary Report";

        StyleGrid(gridSupplierSummary, navyDark, navyAccent, borderGray);
        gridSupplierSummary.Dock = DockStyle.Fill;

        pnlSupplierReportCard.Controls.Add(gridSupplierSummary);
        pnlSupplierReportCard.Controls.Add(lblSupplierReportHeading);
        splitHistory.Panel2.Controls.Add(pnlSupplierReportCard);

        // pnlSummaryFooter
        pnlSummaryFooter.BackColor = Color.White;
        pnlSummaryFooter.Dock = DockStyle.Bottom;
        pnlSummaryFooter.Height = 46;
        pnlSummaryFooter.Padding = new Padding(16, 10, 16, 10);

        lblTotalPurchasesCount.AutoSize = true;
        lblTotalPurchasesCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotalPurchasesCount.ForeColor = navyDark;
        lblTotalPurchasesCount.Location = new Point(16, 13);
        lblTotalPurchasesCount.Text = "Total Invoices: 0";

        lblTotalSpent.AutoSize = true;
        lblTotalSpent.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblTotalSpent.ForeColor = greenHeader;
        lblTotalSpent.Location = new Point(220, 13);
        lblTotalSpent.Text = "Total Purchase Amount: 0.00";

        pnlSummaryFooter.Controls.Add(lblTotalPurchasesCount);
        pnlSummaryFooter.Controls.Add(lblTotalSpent);

        // PurchaseHistoryReportForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = bgLight;
        ClientSize = new Size(1080, 620);
        Controls.Add(splitHistory);
        Controls.Add(pnlFilters);
        Controls.Add(pnlSummaryFooter);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(880, 520);
        Name = "PurchaseHistoryReportForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Purchase History & Supplier Reports";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlFilters.ResumeLayout(false);
        pnlFilters.PerformLayout();
        splitHistory.Panel1.ResumeLayout(false);
        splitHistory.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitHistory).EndInit();
        splitHistory.ResumeLayout(false);
        pnlPurchasesCard.ResumeLayout(false);
        pnlPurchasesCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridPurchases).EndInit();
        pnlDetailsCard.ResumeLayout(false);
        pnlDetailsCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridPurchaseDetails).EndInit();
        pnlSupplierReportCard.ResumeLayout(false);
        pnlSupplierReportCard.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridSupplierSummary).EndInit();
        pnlSummaryFooter.ResumeLayout(false);
        pnlSummaryFooter.PerformLayout();
        ResumeLayout(false);
    }

    private static void StyleFilterLabel(Label lbl, string text, int x, int y, Color foreColor)
    {
        lbl.AutoSize = true;
        lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lbl.ForeColor = foreColor;
        lbl.Location = new Point(x, y);
        lbl.Text = text;
    }

    private static void StyleGrid(DataGridView grid, Color navyDark, Color navyAccent, Color borderGray)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.GridColor = borderGray;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeight = 34;
        grid.ColumnHeadersDefaultCellStyle.BackColor = navyDark;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = navyDark;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.BackColor = Color.White;
        grid.DefaultCellStyle.ForeColor = navyDark;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        grid.DefaultCellStyle.SelectionBackColor = navyAccent;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.RowTemplate.Height = 28;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.MultiSelect = false;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }
}