namespace SmartPharmacySystem.Forms;

partial class PurchaseManagementForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblBrandTitle = null!;
    private Label lblSubTitle = null!;
    private Button btnClearPurchase = null!;

    private Panel pnlPurchaseMeta = null!;
    private Label lblSupplier = null!;
    private ComboBox cmbSupplier = null!;
    private Label lblInvoice = null!;
    private TextBox txtInvoiceNo = null!;
    private Label lblPurchaseDate = null!;
    private DateTimePicker dtpPurchaseDate = null!;
    private Label lblStatus = null!;
    private ComboBox cmbStatus = null!;

    private Panel pnlAddLine = null!;
    private Label lblMedicine = null!;
    private ComboBox cmbMedicine = null!;
    private Label lblBatchNo = null!;
    private TextBox txtBatchNo = null!;
    private Label lblExpiry = null!;
    private DateTimePicker dtpExpiryDate = null!;
    private Label lblQuantity = null!;
    private NumericUpDown numQuantity = null!;
    private Label lblUnitCost = null!;
    private NumericUpDown numUnitCost = null!;
    private Label lblSellingPrice = null!;
    private NumericUpDown numSellingPrice = null!;
    private Button btnAddItem = null!;
    private Button btnRemoveItem = null!;

    private Panel pnlGridCard = null!;
    private DataGridView gridPurchaseItems = null!;

    private Panel pnlFooter = null!;
    private Label lblDiscount = null!;
    private NumericUpDown numDiscount = null!;
    private Label lblSubtotal = null!;
    private Label lblTotalAmount = null!;
    private Button btnSavePurchase = null!;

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
        btnClearPurchase = new Button();

        pnlPurchaseMeta = new Panel();
        lblSupplier = new Label();
        cmbSupplier = new ComboBox();
        lblInvoice = new Label();
        txtInvoiceNo = new TextBox();
        lblPurchaseDate = new Label();
        dtpPurchaseDate = new DateTimePicker();
        lblStatus = new Label();
        cmbStatus = new ComboBox();

        pnlAddLine = new Panel();
        lblMedicine = new Label();
        cmbMedicine = new ComboBox();
        lblBatchNo = new Label();
        txtBatchNo = new TextBox();
        lblExpiry = new Label();
        dtpExpiryDate = new DateTimePicker();
        lblQuantity = new Label();
        numQuantity = new NumericUpDown();
        lblUnitCost = new Label();
        numUnitCost = new NumericUpDown();
        lblSellingPrice = new Label();
        numSellingPrice = new NumericUpDown();
        btnAddItem = new Button();
        btnRemoveItem = new Button();

        pnlGridCard = new Panel();
        gridPurchaseItems = new DataGridView();

        pnlFooter = new Panel();
        lblDiscount = new Label();
        numDiscount = new NumericUpDown();
        lblSubtotal = new Label();
        lblTotalAmount = new Label();
        btnSavePurchase = new Button();

        pnlHeader.SuspendLayout();
        pnlPurchaseMeta.SuspendLayout();
        pnlAddLine.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numUnitCost).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numSellingPrice).BeginInit();
        pnlGridCard.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridPurchaseItems).BeginInit();
        pnlFooter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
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
        lblBrandTitle.Text = "Purchase Management";

        lblSubTitle.AutoSize = true;
        lblSubTitle.Font = new Font("Segoe UI", 9.5F);
        lblSubTitle.ForeColor = Color.FromArgb(215, 244, 232);
        lblSubTitle.Location = new Point(250, 18);
        lblSubTitle.UseMnemonic = false;
        lblSubTitle.Text = "Medicine Purchases & Auto Stock Update";

        btnClearPurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnClearPurchase.BackColor = navyDark;
        btnClearPurchase.FlatAppearance.BorderSize = 0;
        btnClearPurchase.FlatStyle = FlatStyle.Flat;
        btnClearPurchase.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnClearPurchase.ForeColor = Color.White;
        btnClearPurchase.Location = new Point(920, 12);
        btnClearPurchase.Size = new Size(115, 32);
        btnClearPurchase.Text = "Clear Form";
        btnClearPurchase.UseVisualStyleBackColor = false;

        pnlHeader.Controls.Add(lblBrandTitle);
        pnlHeader.Controls.Add(lblSubTitle);
        pnlHeader.Controls.Add(btnClearPurchase);

        // pnlPurchaseMeta
        pnlPurchaseMeta.BackColor = Color.White;
        pnlPurchaseMeta.Dock = DockStyle.Top;
        pnlPurchaseMeta.Height = 64;
        pnlPurchaseMeta.Padding = new Padding(12, 8, 12, 8);

        StyleMetaLabel(lblSupplier, "Supplier *", 12, 12, navyDark);
        cmbSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSupplier.Font = new Font("Segoe UI", 9.5F);
        cmbSupplier.Location = new Point(12, 30);
        cmbSupplier.Size = new Size(240, 25);

        StyleMetaLabel(lblInvoice, "Invoice No. *", 268, 12, navyDark);
        txtInvoiceNo.Font = new Font("Segoe UI", 9.5F);
        txtInvoiceNo.Location = new Point(268, 30);
        txtInvoiceNo.PlaceholderText = "Enter invoice no.";
        txtInvoiceNo.Size = new Size(165, 25);

        StyleMetaLabel(lblPurchaseDate, "Purchase Date", 449, 12, navyDark);
        dtpPurchaseDate.Font = new Font("Segoe UI", 9.5F);
        dtpPurchaseDate.Format = DateTimePickerFormat.Short;
        dtpPurchaseDate.Location = new Point(449, 30);
        dtpPurchaseDate.Size = new Size(140, 25);

        StyleMetaLabel(lblStatus, "Status", 605, 12, navyDark);
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Font = new Font("Segoe UI", 9.5F);
        cmbStatus.Location = new Point(605, 30);
        cmbStatus.Size = new Size(145, 25);

        pnlPurchaseMeta.Controls.AddRange([
            lblSupplier, cmbSupplier,
            lblInvoice, txtInvoiceNo,
            lblPurchaseDate, dtpPurchaseDate,
            lblStatus, cmbStatus
        ]);

        // pnlAddLine
        pnlAddLine.BackColor = Color.White;
        pnlAddLine.Dock = DockStyle.Top;
        pnlAddLine.Height = 72;
        pnlAddLine.Padding = new Padding(12, 6, 12, 8);

        StyleMetaLabel(lblMedicine, "Medicine *", 12, 8, navyDark);
        cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbMedicine.Font = new Font("Segoe UI", 9.5F);
        cmbMedicine.Location = new Point(12, 28);
        cmbMedicine.Size = new Size(210, 25);

        StyleMetaLabel(lblBatchNo, "Batch No. *", 232, 8, navyDark);
        txtBatchNo.Font = new Font("Segoe UI", 9.5F);
        txtBatchNo.Location = new Point(232, 28);
        txtBatchNo.PlaceholderText = "Enter batch no.";
        txtBatchNo.Size = new Size(140, 25);

        StyleMetaLabel(lblExpiry, "Expiry Date", 382, 8, navyDark);
        dtpExpiryDate.Font = new Font("Segoe UI", 9.5F);
        dtpExpiryDate.Format = DateTimePickerFormat.Short;
        dtpExpiryDate.Location = new Point(382, 28);
        dtpExpiryDate.Size = new Size(125, 25);

        StyleMetaLabel(lblQuantity, "Quantity *", 517, 8, navyDark);
        numQuantity.Font = new Font("Segoe UI", 9.5F);
        numQuantity.Location = new Point(517, 28);
        numQuantity.Maximum = 1000000;
        numQuantity.Minimum = 1;
        numQuantity.Size = new Size(85, 25);
        numQuantity.Value = 10;

        StyleMetaLabel(lblUnitCost, "Unit Cost *", 612, 8, navyDark);
        numUnitCost.DecimalPlaces = 2;
        numUnitCost.Font = new Font("Segoe UI", 9.5F);
        numUnitCost.Location = new Point(612, 28);
        numUnitCost.Maximum = 10000000;
        numUnitCost.Minimum = 0;
        numUnitCost.Size = new Size(105, 25);

        StyleMetaLabel(lblSellingPrice, "Sell Price", 727, 8, navyDark);
        numSellingPrice.DecimalPlaces = 2;
        numSellingPrice.Font = new Font("Segoe UI", 9.5F);
        numSellingPrice.Location = new Point(727, 28);
        numSellingPrice.Maximum = 10000000;
        numSellingPrice.Minimum = 0;
        numSellingPrice.Size = new Size(105, 25);

        btnAddItem.BackColor = greenHeader;
        btnAddItem.FlatAppearance.BorderSize = 0;
        btnAddItem.FlatStyle = FlatStyle.Flat;
        btnAddItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddItem.ForeColor = Color.White;
        btnAddItem.Location = new Point(844, 27);
        btnAddItem.Size = new Size(95, 27);
        btnAddItem.Text = "Add Item";
        btnAddItem.UseVisualStyleBackColor = false;

        btnRemoveItem.BackColor = navyDark;
        btnRemoveItem.FlatAppearance.BorderSize = 0;
        btnRemoveItem.FlatStyle = FlatStyle.Flat;
        btnRemoveItem.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRemoveItem.ForeColor = Color.White;
        btnRemoveItem.Location = new Point(947, 27);
        btnRemoveItem.Size = new Size(90, 27);
        btnRemoveItem.Text = "Remove";
        btnRemoveItem.UseVisualStyleBackColor = false;

        pnlAddLine.Controls.AddRange([
            lblMedicine, cmbMedicine,
            lblBatchNo, txtBatchNo,
            lblExpiry, dtpExpiryDate,
            lblQuantity, numQuantity,
            lblUnitCost, numUnitCost,
            lblSellingPrice, numSellingPrice,
            btnAddItem, btnRemoveItem
        ]);

        // pnlGridCard
        pnlGridCard.BackColor = bgLight;
        pnlGridCard.Dock = DockStyle.Fill;
        pnlGridCard.Padding = new Padding(12, 6, 12, 6);

        gridPurchaseItems.BackgroundColor = Color.White;
        gridPurchaseItems.BorderStyle = BorderStyle.FixedSingle;
        gridPurchaseItems.GridColor = borderGray;
        gridPurchaseItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridPurchaseItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridPurchaseItems.EnableHeadersVisualStyles = false;
        gridPurchaseItems.ColumnHeadersHeight = 36;
        gridPurchaseItems.ColumnHeadersDefaultCellStyle.BackColor = navyDark;
        gridPurchaseItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridPurchaseItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gridPurchaseItems.ColumnHeadersDefaultCellStyle.SelectionBackColor = navyDark;
        gridPurchaseItems.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        gridPurchaseItems.DefaultCellStyle.BackColor = Color.White;
        gridPurchaseItems.DefaultCellStyle.ForeColor = navyDark;
        gridPurchaseItems.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        gridPurchaseItems.DefaultCellStyle.SelectionBackColor = navyAccent;
        gridPurchaseItems.DefaultCellStyle.SelectionForeColor = Color.White;
        gridPurchaseItems.RowTemplate.Height = 30;
        gridPurchaseItems.AllowUserToAddRows = false;
        gridPurchaseItems.AllowUserToResizeRows = false;
        gridPurchaseItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridPurchaseItems.Dock = DockStyle.Fill;
        gridPurchaseItems.MultiSelect = false;
        gridPurchaseItems.ReadOnly = true;
        gridPurchaseItems.RowHeadersVisible = false;
        gridPurchaseItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        pnlGridCard.Controls.Add(gridPurchaseItems);

        // pnlFooter
        pnlFooter.BackColor = Color.White;
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Height = 56;
        pnlFooter.Padding = new Padding(16, 10, 16, 10);

        lblDiscount.AutoSize = true;
        lblDiscount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblDiscount.ForeColor = navyDark;
        lblDiscount.Location = new Point(16, 18);
        lblDiscount.Text = "Discount:";

        numDiscount.DecimalPlaces = 2;
        numDiscount.Font = new Font("Segoe UI", 9.5F);
        numDiscount.Location = new Point(88, 15);
        numDiscount.Maximum = 10000000;
        numDiscount.Minimum = 0;
        numDiscount.Size = new Size(125, 25);

        lblSubtotal.AutoSize = true;
        lblSubtotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSubtotal.ForeColor = navyDark;
        lblSubtotal.Location = new Point(245, 17);
        lblSubtotal.Text = "Subtotal: 0.00";

        lblTotalAmount.AutoSize = true;
        lblTotalAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblTotalAmount.ForeColor = greenHeader;
        lblTotalAmount.Location = new Point(430, 16);
        lblTotalAmount.Text = "Total: 0.00";

        btnSavePurchase.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSavePurchase.BackColor = greenHeader;
        btnSavePurchase.FlatAppearance.BorderSize = 0;
        btnSavePurchase.FlatStyle = FlatStyle.Flat;
        btnSavePurchase.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSavePurchase.ForeColor = Color.White;
        btnSavePurchase.Location = new Point(875, 11);
        btnSavePurchase.Size = new Size(165, 34);
        btnSavePurchase.Text = "Save Purchase";
        btnSavePurchase.UseVisualStyleBackColor = false;

        pnlFooter.Controls.AddRange([
            lblDiscount, numDiscount,
            lblSubtotal, lblTotalAmount,
            btnSavePurchase
        ]);

        // PurchaseManagementForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = bgLight;
        ClientSize = new Size(1060, 620);
        Controls.Add(pnlGridCard);
        Controls.Add(pnlAddLine);
        Controls.Add(pnlPurchaseMeta);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(920, 520);
        Name = "PurchaseManagementForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Purchase Management";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlPurchaseMeta.ResumeLayout(false);
        pnlPurchaseMeta.PerformLayout();
        pnlAddLine.ResumeLayout(false);
        pnlAddLine.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numUnitCost).EndInit();
        ((System.ComponentModel.ISupportInitialize)numSellingPrice).EndInit();
        pnlGridCard.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridPurchaseItems).EndInit();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
        ResumeLayout(false);
    }

    private static void StyleMetaLabel(Label lbl, string text, int x, int y, Color foreColor)
    {
        lbl.AutoSize = true;
        lbl.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lbl.ForeColor = foreColor;
        lbl.Location = new Point(x, y);
        lbl.Text = text;
    }
}