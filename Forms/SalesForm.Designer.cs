using System.Drawing;
using System.Windows.Forms;

namespace SmartPharmacySystem.Forms
{
    partial class SalesForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblHeading = null!;
        private Label lblCustomer = null!;
        private Label lblMedicine = null!;
        private Label lblQuantity = null!;
        private Label lblDiscount = null!;
        private Label lblPayment = null!;
        private Label lblSubtotalTitle = null!;
        private Label lblSubtotal = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotal = null!;

        private ComboBox cmbCustomer = null!;
        private ComboBox cmbMedicine = null!;
        private ComboBox cmbPayment = null!;

        private NumericUpDown numQuantity = null!;
        private NumericUpDown numDiscount = null!;

        private Button btnAddCustomer = null!;
        private Button btnAdd = null!;
        private Button btnRemove = null!;
        private Button btnPrintInvoice = null!;
        private Button btnSavePDF = null!;

        private DataGridView dgvCart = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblCustomer = new Label();
            lblMedicine = new Label();
            lblQuantity = new Label();
            lblDiscount = new Label();
            lblPayment = new Label();
            lblSubtotalTitle = new Label();
            lblSubtotal = new Label();
            lblTotalTitle = new Label();
            lblTotal = new Label();

            cmbCustomer = new ComboBox();
            cmbMedicine = new ComboBox();
            cmbPayment = new ComboBox();

            numQuantity = new NumericUpDown();
            numDiscount = new NumericUpDown();

            btnAddCustomer = new Button();
            btnAdd = new Button();
            btnRemove = new Button();
            btnPrintInvoice = new Button();
            btnSavePDF = new Button();

            dgvCart = new DataGridView();

            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();

            SuspendLayout();

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1050, 730);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAHA Care Pharmacy - Sales & Billing";

            lblHeading.Text = "SAHA Care Pharmacy";
            lblHeading.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(20, 90, 75);
            lblHeading.Location = new Point(25, 18);
            lblHeading.Size = new Size(600, 45);

            lblCustomer.Text = "Select Customer";
            lblCustomer.Location = new Point(30, 90);
            lblCustomer.Size = new Size(130, 25);

            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.Location = new Point(30, 118);
            cmbCustomer.Size = new Size(300, 30);
            cmbCustomer.Font = new Font("Segoe UI", 10);

            btnAddCustomer.Text = "+ Add Customer";
            btnAddCustomer.Location = new Point(345, 116);
            btnAddCustomer.Size = new Size(145, 34);
            btnAddCustomer.BackColor = Color.FromArgb(20, 110, 90);
            btnAddCustomer.ForeColor = Color.White;
            btnAddCustomer.FlatStyle = FlatStyle.Flat;
            btnAddCustomer.Click += BtnAddCustomer_Click;

            lblMedicine.Text = "Select Medicine / Batch";
            lblMedicine.Location = new Point(30, 175);
            lblMedicine.Size = new Size(200, 25);

            cmbMedicine.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMedicine.Location = new Point(30, 203);
            cmbMedicine.Size = new Size(430, 30);
            cmbMedicine.Font = new Font("Segoe UI", 10);

            lblQuantity.Text = "Quantity";
            lblQuantity.Location = new Point(490, 175);
            lblQuantity.Size = new Size(100, 25);

            numQuantity.Location = new Point(490, 203);
            numQuantity.Size = new Size(100, 30);
            numQuantity.Minimum = 1;
            numQuantity.Maximum = 9999;
            numQuantity.Value = 1;

            btnAdd.Text = "Add to Cart";
            btnAdd.Location = new Point(615, 200);
            btnAdd.Size = new Size(130, 36);
            btnAdd.BackColor = Color.FromArgb(20, 110, 90);
            btnAdd.ForeColor = Color.White;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Click += BtnAdd_Click;

            dgvCart.Location = new Point(30, 265);
            dgvCart.Size = new Size(980, 270);
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.MultiSelect = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.RowHeadersVisible = false;
            dgvCart.BackgroundColor = Color.White;
            dgvCart.BorderStyle = BorderStyle.FixedSingle;

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "BatchID",
                HeaderText = "Batch ID",
                Visible = false
            });

            dgvCart.Columns.Add("MedicineName", "Medicine");
            dgvCart.Columns.Add("BatchNumber", "Batch Number");
            dgvCart.Columns.Add("Quantity", "Quantity");
            dgvCart.Columns.Add("UnitPrice", "Unit Price (PKR)");
            dgvCart.Columns.Add("LineTotal", "Total (PKR)");

            btnRemove.Text = "Remove Selected";
            btnRemove.Location = new Point(30, 550);
            btnRemove.Size = new Size(150, 35);
            btnRemove.BackColor = Color.FromArgb(190, 55, 55);
            btnRemove.ForeColor = Color.White;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Click += BtnRemove_Click;

            lblDiscount.Text = "Discount (%)";
            lblDiscount.Location = new Point(550, 550);
            lblDiscount.Size = new Size(100, 25);

            numDiscount.Location = new Point(650, 548);
            numDiscount.Size = new Size(80, 30);
            numDiscount.Minimum = 0;
            numDiscount.Maximum = 100;
            numDiscount.DecimalPlaces = 2;
            numDiscount.ValueChanged += NumDiscount_ValueChanged;

            lblPayment.Text = "Payment Method";
            lblPayment.Location = new Point(755, 550);
            lblPayment.Size = new Size(120, 25);

            cmbPayment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPayment.Location = new Point(875, 548);
            cmbPayment.Size = new Size(135, 30);
            cmbPayment.Items.AddRange(new object[] { "Cash", "Card", "Online" });
            cmbPayment.SelectedIndex = 0;

            lblSubtotalTitle.Text = "Subtotal:";
            lblSubtotalTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblSubtotalTitle.Location = new Point(690, 600);
            lblSubtotalTitle.Size = new Size(110, 28);

            lblSubtotal.Text = "PKR 0.00";
            lblSubtotal.Font = new Font("Segoe UI", 11);
            lblSubtotal.Location = new Point(810, 600);
            lblSubtotal.Size = new Size(200, 28);

            lblTotalTitle.Text = "Grand Total:";
            lblTotalTitle.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblTotalTitle.Location = new Point(690, 635);
            lblTotalTitle.Size = new Size(120, 30);

            lblTotal.Text = "PKR 0.00";
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(20, 110, 90);
            lblTotal.Location = new Point(810, 635);
            lblTotal.Size = new Size(200, 30);

            btnPrintInvoice.Text = "Print Invoice";
            btnPrintInvoice.Location = new Point(30, 640);
            btnPrintInvoice.Size = new Size(170, 42);
            btnPrintInvoice.BackColor = Color.FromArgb(45, 85, 145);
            btnPrintInvoice.ForeColor = Color.White;
            btnPrintInvoice.FlatStyle = FlatStyle.Flat;
            btnPrintInvoice.Click += BtnPrintInvoice_Click;

            btnSavePDF.Text = "Save Invoice PDF";
            btnSavePDF.Location = new Point(215, 640);
            btnSavePDF.Size = new Size(190, 42);
            btnSavePDF.BackColor = Color.FromArgb(20, 110, 90);
            btnSavePDF.ForeColor = Color.White;
            btnSavePDF.FlatStyle = FlatStyle.Flat;
            btnSavePDF.Click += BtnSavePDF_Click;

            Controls.AddRange(new Control[]
            {
                lblHeading,
                lblCustomer, cmbCustomer, btnAddCustomer,
                lblMedicine, cmbMedicine, lblQuantity, numQuantity, btnAdd,
                dgvCart, btnRemove,
                lblDiscount, numDiscount, lblPayment, cmbPayment,
                lblSubtotalTitle, lblSubtotal, lblTotalTitle, lblTotal,
                btnPrintInvoice, btnSavePDF
            });

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDiscount).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();

            ResumeLayout(false);
        }
    }
}