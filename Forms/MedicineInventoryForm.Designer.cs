using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartPharmacySystem.Forms
{
    partial class MedicineInventoryForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel panelHeader = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;

        private TableLayoutPanel layoutRoot = null!;
        private TableLayoutPanel layoutKpis = null!;
        private Panel cardTotalMeds = null!, cardLowStock = null!, cardNearExpiry = null!, cardRecalled = null!;
        private Label lblTotalMedsVal = null!, lblLowStockVal = null!, lblNearExpiryVal = null!, lblRecalledVal = null!;

        private Panel panelToolbar = null!;
        private TextBox txtSearch = null!;
        private ComboBox cmbCategoryFilter = null!;
        private ComboBox cmbStatusFilter = null!;
        private Button btnSearch = null!;
        private Button btnSyncAlerts = null!;
        private Button btnExportCsv = null!;

        private SplitContainer splitMain = null!;
        private TabControl tabGrids = null!;
        private TabPage tabMedicines = null!;
        private TabPage tabBatches = null!;
        private TabPage tabAlerts = null!;
        private DataGridView dgvMedicines = null!;
        private DataGridView dgvBatches = null!;
        private DataGridView dgvAlerts = null!;

        private Panel panelEditor = null!;
        private GroupBox grpMedicine = null!;
        private TextBox txtMedName = null!, txtGeneric = null!, txtManufacturer = null!, txtStrength = null!, txtDosageForm = null!, txtUnit = null!;
        private ComboBox cmbMedCategory = null!;
        private NumericUpDown numReorderLevel = null!;
        private CheckBox chkMedActive = null!;
        private Button btnAddMed = null!, btnUpdateMed = null!, btnDeleteMed = null!, btnClearMed = null!;

        private GroupBox grpBatch = null!;
        private TextBox txtBatchNumber = null!;
        private DateTimePicker dtpExpiry = null!;
        private NumericUpDown numBatchQty = null!;
        private NumericUpDown numSellingPrice = null!;
        private CheckBox chkRecalled = null!;
        private Button btnSaveBatch = null!, btnResolveAlert = null!;

        private Label lblSelectedInfo = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1280, 760);
            this.MinimumSize = new Size(1024, 640);
            this.Text = "Medicine & Smart Inventory Management - Haseeb Sheikh";
            this.BackColor = Color.FromArgb(244, 246, 250);

            layoutRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            panelHeader = new Panel
{
    Dock = DockStyle.Fill,
    BackColor = Color.FromArgb(20, 83, 136),
    Padding = new Padding(16, 6, 16, 6)
};
            lblTitle = new Label
            {
                Text = "Medicine Inventory & Batch Control",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
               Dock = DockStyle.Top,
Height = 32,
TextAlign = ContentAlignment.MiddleLeft
            };
            lblSubtitle = new Label
            {
                Text = "CRUD Medicines • Batches & Expiry • Low-Stock / Near-Expiry Alerts • Stock Reports",
                ForeColor = Color.FromArgb(215, 232, 248),
                Font = new Font("Segoe UI", 9.5F),
                Dock = DockStyle.Bottom,
                Height = 20
            };
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);

            layoutKpis = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            for (int i = 0; i < 4; i++)
                layoutKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            cardTotalMeds = CreateKpiCard("Active Medicines", out lblTotalMedsVal, Color.FromArgb(20, 83, 136));
            cardLowStock = CreateKpiCard("Low-Stock Alerts", out lblLowStockVal, Color.FromArgb(180, 83, 9));
            cardNearExpiry = CreateKpiCard("Near-Expiry / Expired", out lblNearExpiryVal, Color.FromArgb(185, 28, 28));
            cardRecalled = CreateKpiCard("Recalled Batches", out lblRecalledVal, Color.FromArgb(107, 33, 168));

            layoutKpis.Controls.Add(cardTotalMeds, 0, 0);
            layoutKpis.Controls.Add(cardLowStock, 1, 0);
            layoutKpis.Controls.Add(cardNearExpiry, 2, 0);
            layoutKpis.Controls.Add(cardRecalled, 3, 0);

            panelToolbar = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(8) };
            var flowToolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true };

            txtSearch = new TextBox { Width = 240, Font = new Font("Segoe UI", 10F), PlaceholderText = "Search name, generic, batch..." };
            cmbCategoryFilter = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            cmbStatusFilter = new ComboBox { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            btnSearch = CreateActionButton("Search / Filter", Color.FromArgb(20, 83, 136), 125);
            btnSyncAlerts = CreateActionButton("Sync Smart Alerts", Color.FromArgb(15, 118, 110), 145);
            btnExportCsv = CreateActionButton("Export Stock CSV", Color.FromArgb(55, 65, 81), 135);

            flowToolbar.Controls.AddRange(new Control[]
            {
                txtSearch, cmbCategoryFilter, cmbStatusFilter, btnSearch, btnSyncAlerts, btnExportCsv
            });
            panelToolbar.Controls.Add(flowToolbar);

            splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill
            };

            tabGrids = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            tabMedicines = new TabPage("Medicines");
            tabBatches = new TabPage("Batches & Expiry");
            tabAlerts = new TabPage("Stock Alerts");

            dgvMedicines = CreateGrid();
            dgvBatches = CreateGrid();
            dgvAlerts = CreateGrid();

            tabMedicines.Controls.Add(dgvMedicines);
            tabBatches.Controls.Add(dgvBatches);
            tabAlerts.Controls.Add(dgvAlerts);

            tabGrids.TabPages.AddRange(new[] { tabMedicines, tabBatches, tabAlerts });
            splitMain.Panel1.Controls.Add(tabGrids);

            panelEditor = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White, Padding = new Padding(10) };

            lblSelectedInfo = new Label
            {
                Text = "Selected Medicine: None",
                Dock = DockStyle.Top,
                Height = 24,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 83, 136)
            };

            grpMedicine = new GroupBox { Text = "Medicine Details (Add / Edit / Delete)", Dock = DockStyle.Top, Height = 365, Padding = new Padding(8) };
            var tblMed = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 10 };
            tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tblMed.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            cmbMedCategory = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            txtMedName = new TextBox { Dock = DockStyle.Fill };
            txtGeneric = new TextBox { Dock = DockStyle.Fill };
            txtManufacturer = new TextBox { Dock = DockStyle.Fill };
            txtStrength = new TextBox { Dock = DockStyle.Fill };
            txtDosageForm = new TextBox { Dock = DockStyle.Fill };
            txtUnit = new TextBox { Dock = DockStyle.Fill };
            numReorderLevel = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 100000 };
            chkMedActive = new CheckBox { Text = "Active Medicine", Checked = true, Dock = DockStyle.Fill };

            AddFormRow(tblMed, 0, "Category *", cmbMedCategory);
            AddFormRow(tblMed, 1, "Name *", txtMedName);
            AddFormRow(tblMed, 2, "Generic", txtGeneric);
            AddFormRow(tblMed, 3, "Manufacturer", txtManufacturer);
            AddFormRow(tblMed, 4, "Strength", txtStrength);
            AddFormRow(tblMed, 5, "Dosage Form *", txtDosageForm);
            AddFormRow(tblMed, 6, "Unit *", txtUnit);
            AddFormRow(tblMed, 7, "Reorder Level", numReorderLevel);
            AddFormRow(tblMed, 8, "Status", chkMedActive);

            var flowMedBtns = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true };
            btnAddMed = CreateActionButton("Add", Color.FromArgb(22, 163, 74), 72);
            btnUpdateMed = CreateActionButton("Update", Color.FromArgb(37, 99, 235), 78);
            btnDeleteMed = CreateActionButton("Delete", Color.FromArgb(220, 38, 38), 76);
            btnClearMed = CreateActionButton("Clear", Color.FromArgb(107, 114, 128), 70);
            flowMedBtns.Controls.AddRange(new Control[] { btnAddMed, btnUpdateMed, btnDeleteMed, btnClearMed });
            tblMed.SetRow(flowMedBtns, 9);
            tblMed.SetColumnSpan(flowMedBtns, 2);
            tblMed.Controls.Add(flowMedBtns);
            grpMedicine.Controls.Add(tblMed);

            grpBatch = new GroupBox { Text = "Batch & Expiry Stock", Dock = DockStyle.Top, Height = 235, Padding = new Padding(8) };
            var tblBatch = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
            tblBatch.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tblBatch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            txtBatchNumber = new TextBox { Dock = DockStyle.Fill };
            dtpExpiry = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short };
            numBatchQty = new NumericUpDown { Dock = DockStyle.Fill, Maximum = 1000000 };
            numSellingPrice = new NumericUpDown { Dock = DockStyle.Fill, DecimalPlaces = 2, Maximum = 1000000 };
            chkRecalled = new CheckBox { Text = "Recalled Batch", Enabled = false, Dock = DockStyle.Fill };

            AddFormRow(tblBatch, 0, "Batch No *", txtBatchNumber);
            AddFormRow(tblBatch, 1, "Expiry Date *", dtpExpiry);
            AddFormRow(tblBatch, 2, "Quantity *", numBatchQty);
            AddFormRow(tblBatch, 3, "Selling Price *", numSellingPrice);
            AddFormRow(tblBatch, 4, "Recall Flag", chkRecalled);

            var flowBatchBtns = new FlowLayoutPanel { Dock = DockStyle.Fill };
            btnSaveBatch = CreateActionButton("Save Batch", Color.FromArgb(20, 83, 136), 115);
            btnResolveAlert = CreateActionButton("Resolve Alert", Color.FromArgb(15, 118, 110), 120);
            flowBatchBtns.Controls.AddRange(new Control[] { btnSaveBatch, btnResolveAlert });
            tblBatch.SetRow(flowBatchBtns, 5);
            tblBatch.SetColumnSpan(flowBatchBtns, 2);
            tblBatch.Controls.Add(flowBatchBtns);
            grpBatch.Controls.Add(tblBatch);

            panelEditor.Controls.Add(grpBatch);
            panelEditor.Controls.Add(grpMedicine);
            panelEditor.Controls.Add(lblSelectedInfo);
            splitMain.Panel2.Controls.Add(panelEditor);

            layoutRoot.Controls.Add(panelHeader, 0, 0);
            layoutRoot.Controls.Add(layoutKpis, 0, 1);
            layoutRoot.Controls.Add(panelToolbar, 0, 2);
            layoutRoot.Controls.Add(splitMain, 0, 3);
            this.Controls.Add(layoutRoot);

            this.ResumeLayout(false);
        }

        private Panel CreateKpiCard(string title, out Label valueLabel, Color accent)
        {
            var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(4), Padding = new Padding(12, 8, 12, 8) };
            var strip = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
            var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Height = 22, ForeColor = Color.FromArgb(75, 85, 99), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            valueLabel = new Label { Text = "0", Dock = DockStyle.Fill, ForeColor = accent, Font = new Font("Segoe UI", 20F, FontStyle.Bold) };
            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            card.Controls.Add(strip);
            return card;
        }

        private Button CreateActionButton(string text, Color bg, int width)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 34,
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Margin = new Padding(4, 2, 4, 2),
                Cursor = Cursors.Hand
            };
        }

        private DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
        }

        private void AddFormRow(TableLayoutPanel tbl, int row, string labelText, Control input)
        {
            var lbl = new Label { Text = labelText, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9F) };
            tbl.Controls.Add(lbl, 0, row);
            tbl.Controls.Add(input, 1, row);
        }
    }
    }