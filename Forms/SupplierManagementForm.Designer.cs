namespace SmartPharmacySystem.Forms;

partial class SupplierManagementForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeader = null!;
    private Label lblBrandTitle = null!;
    private Label lblSubTitle = null!;
    private Button btnNew = null!;

    private SplitContainer splitMain = null!;
    private Panel pnlLeftCard = null!;
    private FlowLayoutPanel pnlSearch = null!;
    private TextBox txtSearch = null!;
    private Button btnSearch = null!;
    private DataGridView gridSuppliers = null!;

    private Panel pnlRightCard = null!;
    private TableLayoutPanel tblForm = null!;
    private Label lblFormHeading = null!;
    private Label lblName = null!;
    private TextBox txtName = null!;
    private Label lblContact = null!;
    private TextBox txtContact = null!;
    private Label lblPhone = null!;
    private TextBox txtPhone = null!;
    private Label lblEmail = null!;
    private TextBox txtEmail = null!;
    private Label lblAddress = null!;
    private TextBox txtAddress = null!;
    private CheckBox chkActive = null!;
    private Button btnSave = null!;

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
        btnNew = new Button();

        splitMain = new SplitContainer();
        pnlLeftCard = new Panel();
        pnlSearch = new FlowLayoutPanel();
        txtSearch = new TextBox();
        btnSearch = new Button();
        gridSuppliers = new DataGridView();

        pnlRightCard = new Panel();
        tblForm = new TableLayoutPanel();
        lblFormHeading = new Label();
        lblName = new Label();
        txtName = new TextBox();
        lblContact = new Label();
        txtContact = new TextBox();
        lblPhone = new Label();
        txtPhone = new TextBox();
        lblEmail = new Label();
        txtEmail = new TextBox();
        lblAddress = new Label();
        txtAddress = new TextBox();
        chkActive = new CheckBox();
        btnSave = new Button();

        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlLeftCard.SuspendLayout();
        pnlSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridSuppliers).BeginInit();
        pnlRightCard.SuspendLayout();
        tblForm.SuspendLayout();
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
        lblBrandTitle.Text = "Supplier Management";

        lblSubTitle.AutoSize = true;
        lblSubTitle.Font = new Font("Segoe UI", 9.5F);
        lblSubTitle.ForeColor = Color.FromArgb(215, 244, 232);
        lblSubTitle.Location = new Point(215, 18);
        lblSubTitle.Text = "Suppliers & Purchases";

        btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnNew.BackColor = navyDark;
        btnNew.FlatAppearance.BorderSize = 0;
        btnNew.FlatStyle = FlatStyle.Flat;
        btnNew.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnNew.ForeColor = Color.White;
        btnNew.Location = new Point(850, 12);
        btnNew.Size = new Size(110, 32);
        btnNew.Text = "Clear / New";
        btnNew.UseVisualStyleBackColor = false;

        pnlHeader.Controls.Add(lblBrandTitle);
        pnlHeader.Controls.Add(lblSubTitle);
        pnlHeader.Controls.Add(btnNew);

        // splitMain (Safe initial size & bounds so SplitterDistance never throws)
        splitMain.BackColor = bgLight;
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel2;
        splitMain.IsSplitterFixed = true;
        splitMain.Padding = new Padding(12);
        splitMain.Size = new Size(956, 544);
        splitMain.Panel1MinSize = 240;
        splitMain.Panel2MinSize = 310;
        splitMain.SplitterDistance = 620;

        // pnlLeftCard
        pnlLeftCard.BackColor = Color.White;
        pnlLeftCard.Dock = DockStyle.Fill;
        pnlLeftCard.Padding = new Padding(10);

        // pnlSearch
        pnlSearch.BackColor = Color.White;
        pnlSearch.Dock = DockStyle.Top;
        pnlSearch.Height = 46;
        pnlSearch.Padding = new Padding(0, 4, 0, 6);

        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.PlaceholderText = "Enter name or phone no.";
        txtSearch.Size = new Size(240, 28);

        btnSearch.BackColor = navyDark;
        btnSearch.FlatAppearance.BorderSize = 0;
        btnSearch.FlatStyle = FlatStyle.Flat;
        btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSearch.ForeColor = Color.White;
        btnSearch.Size = new Size(90, 28);
        btnSearch.Text = "Search";
        btnSearch.UseVisualStyleBackColor = false;

        pnlSearch.Controls.Add(txtSearch);
        pnlSearch.Controls.Add(btnSearch);

        // gridSuppliers
        gridSuppliers.BackgroundColor = Color.White;
        gridSuppliers.BorderStyle = BorderStyle.FixedSingle;
        gridSuppliers.GridColor = borderGray;
        gridSuppliers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridSuppliers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridSuppliers.EnableHeadersVisualStyles = false;
        gridSuppliers.ColumnHeadersHeight = 36;
        gridSuppliers.ColumnHeadersDefaultCellStyle.BackColor = navyDark;
        gridSuppliers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        gridSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gridSuppliers.ColumnHeadersDefaultCellStyle.SelectionBackColor = navyDark;
        gridSuppliers.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        gridSuppliers.DefaultCellStyle.BackColor = Color.White;
        gridSuppliers.DefaultCellStyle.ForeColor = navyDark;
        gridSuppliers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        gridSuppliers.DefaultCellStyle.SelectionBackColor = navyAccent;
        gridSuppliers.DefaultCellStyle.SelectionForeColor = Color.White;
        gridSuppliers.RowTemplate.Height = 30;
        gridSuppliers.AllowUserToAddRows = false;
        gridSuppliers.AllowUserToResizeRows = false;
        gridSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridSuppliers.Dock = DockStyle.Fill;
        gridSuppliers.MultiSelect = false;
        gridSuppliers.ReadOnly = true;
        gridSuppliers.RowHeadersVisible = false;
        gridSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        pnlLeftCard.Controls.Add(gridSuppliers);
        pnlLeftCard.Controls.Add(pnlSearch);
        splitMain.Panel1.Controls.Add(pnlLeftCard);

        // pnlRightCard
        pnlRightCard.AutoScroll = true;
        pnlRightCard.BackColor = Color.White;
        pnlRightCard.Dock = DockStyle.Fill;
        pnlRightCard.Padding = new Padding(14);

        // tblForm
        tblForm.AutoSize = true;
        tblForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        tblForm.BackColor = Color.White;
        tblForm.ColumnCount = 1;
        tblForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblForm.Dock = DockStyle.Top;
        tblForm.RowCount = 13;

        lblFormHeading.AutoSize = true;
        lblFormHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        lblFormHeading.ForeColor = navyDark;
        lblFormHeading.Margin = new Padding(0, 0, 0, 8);
        lblFormHeading.Text = "Supplier Details";

        StyleLabel(lblName, "Name *", navyDark);
        StyleResponsiveTextBox(txtName, "Enter name", 28);

        StyleLabel(lblContact, "Contact Person", navyDark);
        StyleResponsiveTextBox(txtContact, "Enter contact person", 28);

        StyleLabel(lblPhone, "Phone No. *", navyDark);
        StyleResponsiveTextBox(txtPhone, "Enter phone no.", 28);

        StyleLabel(lblEmail, "Email", navyDark);
        StyleResponsiveTextBox(txtEmail, "Enter email", 28);

        StyleLabel(lblAddress, "Address", navyDark);
        StyleResponsiveTextBox(txtAddress, "Enter address", 54);
        txtAddress.Multiline = true;

        chkActive.AutoSize = true;
        chkActive.Checked = true;
        chkActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkActive.ForeColor = navyDark;
        chkActive.Margin = new Padding(0, 8, 0, 10);
        chkActive.Text = "Active Supplier";

        btnSave.Anchor = AnchorStyles.None;
        btnSave.BackColor = greenHeader;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Margin = new Padding(0, 6, 0, 6);
        btnSave.Size = new Size(180, 36);
        btnSave.Text = "Save Supplier";
        btnSave.UseVisualStyleBackColor = false;

        tblForm.Controls.Add(lblFormHeading, 0, 0);
        tblForm.Controls.Add(lblName, 0, 1);
        tblForm.Controls.Add(txtName, 0, 2);
        tblForm.Controls.Add(lblContact, 0, 3);
        tblForm.Controls.Add(txtContact, 0, 4);
        tblForm.Controls.Add(lblPhone, 0, 5);
        tblForm.Controls.Add(txtPhone, 0, 6);
        tblForm.Controls.Add(lblEmail, 0, 7);
        tblForm.Controls.Add(txtEmail, 0, 8);
        tblForm.Controls.Add(lblAddress, 0, 9);
        tblForm.Controls.Add(txtAddress, 0, 10);
        tblForm.Controls.Add(chkActive, 0, 11);
        tblForm.Controls.Add(btnSave, 0, 12);

        pnlRightCard.Controls.Add(tblForm);
        splitMain.Panel2.Controls.Add(pnlRightCard);

        // SupplierManagementForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = bgLight;
        ClientSize = new Size(980, 600);
        Controls.Add(splitMain);
        Controls.Add(pnlHeader);
        MinimumSize = new Size(720, 460);
        Name = "SupplierManagementForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Supplier Management";

        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlLeftCard.ResumeLayout(false);
        pnlSearch.ResumeLayout(false);
        pnlSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)gridSuppliers).EndInit();
        pnlRightCard.ResumeLayout(false);
        pnlRightCard.PerformLayout();
        tblForm.ResumeLayout(false);
        tblForm.PerformLayout();
        ResumeLayout(false);
    }

    private static void StyleLabel(Label lbl, string text, Color foreColor)
    {
        lbl.AutoSize = true;
        lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lbl.ForeColor = foreColor;
        lbl.Margin = new Padding(0, 5, 0, 2);
        lbl.Text = text;
    }

    private static void StyleResponsiveTextBox(TextBox tb, string placeholder, int height)
    {
        tb.Dock = DockStyle.Fill;
        tb.Font = new Font("Segoe UI", 9.5F);
        tb.Height = height;
        tb.Margin = new Padding(0, 0, 0, 2);
        tb.PlaceholderText = placeholder;
    }
}