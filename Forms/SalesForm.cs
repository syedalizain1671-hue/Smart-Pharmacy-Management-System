using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace SmartPharmacySystem.Forms
{
    public partial class SalesForm : Form
    {
        private readonly List<CartItem> cart = new();
        private readonly PrintDocument printDocument = new();

        private int printItemIndex;
        private string currentInvoiceNumber = "";

        public SalesForm()
        {
            InitializeComponent();

            printDocument.DocumentName = "SAHA Care Pharmacy Invoice";
            printDocument.PrintPage += PrintDocument_PrintPage;

            LoadCustomers();
            LoadMedicines();
            UpdateBill();
        }

        // LOAD CUSTOMERS

        private void LoadCustomers(int? selectedCustomerID = null)
        {
            try
            {
                using SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = @"
                    SELECT CustomerID, FullName
                    FROM Customers
                    ORDER BY FullName";

                using SqlDataAdapter adapter = new(query, con);

                DataTable table = new();
                adapter.Fill(table);

                cmbCustomer.DataSource = null;
                cmbCustomer.DataSource = table;
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "CustomerID";
                cmbCustomer.SelectedIndex = -1;

                if (selectedCustomerID.HasValue)
                    cmbCustomer.SelectedValue = selectedCustomerID.Value;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load customers.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // LOAD MEDICINES

        private void LoadMedicines()
        {
            try
            {
                using SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = @"
                    SELECT
                        b.BatchID,
                        m.MedicineName,
                        b.BatchNumber,
                        b.CurrentQuantity,
                        b.SellingPrice,
                        b.ExpiryDate
                    FROM MedicineBatches b
                    INNER JOIN Medicines m
                        ON b.MedicineID = m.MedicineID
                    WHERE
                        m.IsActive = 1
                        AND b.CurrentQuantity > 0
                        AND b.IsRecalled = 0
                        AND b.ExpiryDate > CAST(GETDATE() AS DATE)
                    ORDER BY m.MedicineName";

                using SqlCommand cmd = new(query, con);
                using SqlDataReader reader = cmd.ExecuteReader();

                List<MedicineBatchItem> medicines = new();

                while (reader.Read())
                {
                    medicines.Add(new MedicineBatchItem
                    {
                        BatchID = Convert.ToInt32(reader["BatchID"]),
                        MedicineName = reader["MedicineName"]?.ToString() ?? "",
                        BatchNumber = reader["BatchNumber"]?.ToString() ?? "",
                        AvailableQuantity = Convert.ToInt32(reader["CurrentQuantity"]),
                        SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                        ExpiryDate = Convert.ToDateTime(reader["ExpiryDate"])
                    });
                }

                cmbMedicine.DataSource = null;
                cmbMedicine.DataSource = medicines;
                cmbMedicine.DisplayMember = "DisplayText";
                cmbMedicine.ValueMember = "BatchID";
                cmbMedicine.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load medicines.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ADD CUSTOMER

        private void BtnAddCustomer_Click(object? sender, EventArgs e)
        {
            using AddCustomerForm form = new();

            if (form.ShowDialog() == DialogResult.OK)
                LoadCustomers(form.SavedCustomerID);
        }

        // ADD TO CART

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cmbMedicine.SelectedItem is not MedicineBatchItem medicine)
            {
                MessageBox.Show("Please select a medicine first.");
                return;
            }

            int quantity = Convert.ToInt32(numQuantity.Value);

            CartItem? existingItem =
                cart.FirstOrDefault(x => x.BatchID == medicine.BatchID);

            int alreadyInCart = existingItem?.Quantity ?? 0;

            if (alreadyInCart + quantity > medicine.AvailableQuantity)
            {
                MessageBox.Show(
                    $"Only {medicine.AvailableQuantity} units are available.\n" +
                    $"Already in cart: {alreadyInCart}",
                    "Insufficient Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    BatchID = medicine.BatchID,
                    MedicineName = medicine.MedicineName,
                    BatchNumber = medicine.BatchNumber,
                    Quantity = quantity,
                    UnitPrice = medicine.SellingPrice
                });
            }

            RefreshCart();
            UpdateBill();
            numQuantity.Value = 1;
        }

        // REMOVE ITEM

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to remove.");
                return;
            }

            int batchID = Convert.ToInt32(
                dgvCart.SelectedRows[0].Cells["BatchID"].Value);

            CartItem? item = cart.FirstOrDefault(x => x.BatchID == batchID);

            if (item != null)
                cart.Remove(item);

            RefreshCart();
            UpdateBill();
        }

        // REFRESH GRID

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();

            foreach (CartItem item in cart)
            {
                dgvCart.Rows.Add(
                    item.BatchID,
                    item.MedicineName,
                    item.BatchNumber,
                    item.Quantity,
                    item.UnitPrice.ToString("N2"),
                    item.LineTotal.ToString("N2"));
            }
        }

        // BILL CALCULATIONS

        private decimal CalculateSubtotal()
        {
            return cart.Sum(x => x.LineTotal);
        }

        private decimal CalculateDiscount()
        {
            return CalculateSubtotal() * numDiscount.Value / 100m;
        }

        private decimal CalculateGrandTotal()
        {
            return CalculateSubtotal() - CalculateDiscount();
        }

        private void NumDiscount_ValueChanged(object? sender, EventArgs e)
        {
            UpdateBill();
        }

        private void UpdateBill()
        {
            lblSubtotal.Text = $"PKR {CalculateSubtotal():N2}";
            lblTotal.Text = $"PKR {CalculateGrandTotal():N2}";
        }

        // VALIDATE

        private bool ValidateInvoice()
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Your cart is empty.");
                return false;
            }

            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer.");
                return false;
            }

            if (cmbPayment.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment method.");
                return false;
            }

            return true;
        }

        private CustomerItem GetSelectedCustomer()
        {
            DataRowView row = (DataRowView)cmbCustomer.SelectedItem!;

            return new CustomerItem
            {
                CustomerID = Convert.ToInt32(row["CustomerID"]),
                FullName = row["FullName"]?.ToString() ?? ""
            };
        }

        private string GetPaymentMethod()
        {
            return cmbPayment.SelectedItem?.ToString() ?? "Cash";
        }

        private void StartNewInvoice()
        {
            currentInvoiceNumber =
                "SAHA-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
        }

        // PRINT INVOICE

        private void BtnPrintInvoice_Click(object? sender, EventArgs e)
        {
            if (!ValidateInvoice())
                return;

            try
            {
                StartNewInvoice();

                using PrintDialog dialog = new();
                dialog.Document = printDocument;
                dialog.UseEXDialog = true;

                printDocument.DefaultPageSettings.Margins =
                    new Margins(45, 45, 45, 45);

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                printItemIndex = 0;
                printDocument.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Printing could not be started.\n\n" + ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(
            object? sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;
            float right = e.MarginBounds.Right;

            using Font titleFont = new("Arial", 20, FontStyle.Bold);
            using Font headingFont = new("Arial", 10, FontStyle.Bold);
            using Font normalFont = new("Arial", 9);
            using Font boldFont = new("Arial", 9, FontStyle.Bold);

            using Pen pen = new(Color.Black);

            using StringFormat rightAlign = new()
            {
                Alignment = StringAlignment.Far
            };

            CustomerItem customer = GetSelectedCustomer();

            g.DrawString("SAHA Care Pharmacy", titleFont,
                Brushes.DarkGreen, left, y);
            y += 38;

            g.DrawString("SALES INVOICE", headingFont,
                Brushes.Black, left, y);
            y += 25;

            g.DrawString($"Invoice: {currentInvoiceNumber}",
                normalFont, Brushes.Black, left, y);

            g.DrawString($"Date: {DateTime.Now:dd-MMM-yyyy hh:mm tt}",
                normalFont, Brushes.Black, left + 280, y);
            y += 22;

            g.DrawString($"Customer: {customer.FullName}",
                normalFont, Brushes.Black, left, y);
            y += 20;

            g.DrawString($"Payment: {GetPaymentMethod()}",
                normalFont, Brushes.Black, left, y);
            y += 25;

            g.DrawLine(pen, left, y, right, y);
            y += 10;

            g.DrawString("Medicine", boldFont, Brushes.Black, left, y);
            g.DrawString("Qty", boldFont, Brushes.Black, left + 245, y);
            g.DrawString("Price", boldFont, Brushes.Black, left + 305, y);
            g.DrawString("Total", boldFont, Brushes.Black,
                right - 65, y, rightAlign);

            y += 22;

            while (printItemIndex < cart.Count)
            {
                if (y + 25 > e.MarginBounds.Bottom - 115)
                {
                    e.HasMorePages = true;
                    return;
                }

                CartItem item = cart[printItemIndex];

                g.DrawString(item.MedicineName, normalFont,
                    Brushes.Black, new RectangleF(left, y, 230, 20));

                g.DrawString(item.Quantity.ToString(),
                    normalFont, Brushes.Black, left + 245, y);

                g.DrawString(item.UnitPrice.ToString("N2"),
                    normalFont, Brushes.Black, left + 305, y);

                g.DrawString(item.LineTotal.ToString("N2"),
                    normalFont, Brushes.Black, right - 65, y, rightAlign);

                y += 23;
                printItemIndex++;
            }

            y += 15;
            g.DrawLine(pen, left, y, right, y);
            y += 18;

            g.DrawString($"Subtotal: PKR {CalculateSubtotal():N2}",
                boldFont, Brushes.Black, right - 220, y);
            y += 22;

            g.DrawString($"Discount: PKR {CalculateDiscount():N2}",
                normalFont, Brushes.Black, right - 220, y);
            y += 25;

            g.DrawString($"Grand Total: PKR {CalculateGrandTotal():N2}",
                new Font("Arial", 13, FontStyle.Bold),
                Brushes.DarkGreen, right - 220, y);

            y += 45;

            g.DrawString("Thank you for choosing SAHA Care Pharmacy!",
                normalFont, Brushes.Black, left, y);

            e.HasMorePages = false;
        }

        // SAVE PDF

        private void BtnSavePDF_Click(object? sender, EventArgs e)
        {
            if (!ValidateInvoice())
                return;

            using SaveFileDialog dialog = new();

            dialog.Title = "Save SAHA Care Pharmacy Invoice";
            dialog.Filter = "PDF Files (*.pdf)|*.pdf";
            dialog.DefaultExt = "pdf";
            dialog.AddExtension = true;
            dialog.FileName =
                $"SAHA_Care_Invoice_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                StartNewInvoice();

                GenerateInvoicePDF(dialog.FileName);

                MessageBox.Show(
                    "Invoice PDF saved successfully!",
                    "PDF Saved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                Process.Start(new ProcessStartInfo
                {
                    FileName = dialog.FileName,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "PDF could not be saved.\n\n" + ex.Message,
                    "PDF Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GenerateInvoicePDF(string filePath)
        {
            using PdfDocument document = new();

            document.Info.Title = "SAHA Care Pharmacy Invoice";
            document.Info.Author = "SAHA Care Pharmacy";

            CustomerItem customer = GetSelectedCustomer();

            const double pageWidth = 595;
            const double margin = 40;
            const double bottomLimit = 740;

            XFont titleFont = new("Arial", 21, XFontStyleEx.Bold);
            XFont headingFont = new("Arial", 11, XFontStyleEx.Bold);
            XFont normalFont = new("Arial", 9, XFontStyleEx.Regular);
            XFont boldFont = new("Arial", 9, XFontStyleEx.Bold);
            XFont totalFont = new("Arial", 13, XFontStyleEx.Bold);

            PdfPage page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;

            XGraphics gfx = XGraphics.FromPdfPage(page);

            double y = 45;
            int itemIndex = 0;

            void DrawHeader()
            {
                gfx.DrawString(
                    "SAHA Care Pharmacy",
                    titleFont,
                    XBrushes.DarkGreen,
                    new XRect(margin, y, pageWidth - 2 * margin, 30),
                    XStringFormats.TopLeft);

                y += 38;

                gfx.DrawString("SALES INVOICE",
                    headingFont, XBrushes.Black,
                    new XPoint(margin, y));

                y += 22;

                gfx.DrawString($"Invoice: {currentInvoiceNumber}",
                    normalFont, XBrushes.Black,
                    new XPoint(margin, y));

                gfx.DrawString($"Date: {DateTime.Now:dd-MMM-yyyy hh:mm tt}",
                    normalFont, XBrushes.Black,
                    new XPoint(350, y));

                y += 20;

                gfx.DrawString($"Customer: {customer.FullName}",
                    normalFont, XBrushes.Black,
                    new XPoint(margin, y));

                y += 18;

                gfx.DrawString($"Payment: {GetPaymentMethod()}",
                    normalFont, XBrushes.Black,
                    new XPoint(margin, y));

                y += 25;

                gfx.DrawLine(XPens.DarkGray, margin, y,
                    pageWidth - margin, y);

                y += 18;

                gfx.DrawString("Medicine", boldFont, XBrushes.Black,
                    new XPoint(margin, y));

                gfx.DrawString("Batch", boldFont, XBrushes.Black,
                    new XPoint(250, y));

                gfx.DrawString("Qty", boldFont, XBrushes.Black,
                    new XPoint(355, y));

                gfx.DrawString("Price", boldFont, XBrushes.Black,
                    new XPoint(405, y));

                gfx.DrawString("Total", boldFont, XBrushes.Black,
                    new XPoint(490, y));

                y += 15;

                gfx.DrawLine(XPens.DarkGray, margin, y,
                    pageWidth - margin, y);

                y += 15;
            }

            DrawHeader();

            while (itemIndex < cart.Count)
            {
                if (y > bottomLimit)
                {
                    page = document.AddPage();
                    page.Size = PdfSharp.PageSize.A4;

                    gfx = XGraphics.FromPdfPage(page);
                    y = 45;

                    DrawHeader();
                }

                CartItem item = cart[itemIndex];

                gfx.DrawString(item.MedicineName,
                    normalFont, XBrushes.Black,
                    new XRect(margin, y, 200, 20),
                    XStringFormats.TopLeft);

                gfx.DrawString(item.BatchNumber,
                    normalFont, XBrushes.Black,
                    new XPoint(250, y));

                gfx.DrawString(item.Quantity.ToString(),
                    normalFont, XBrushes.Black,
                    new XPoint(355, y));

                gfx.DrawString(item.UnitPrice.ToString("N2"),
                    normalFont, XBrushes.Black,
                    new XPoint(405, y));

                gfx.DrawString(item.LineTotal.ToString("N2"),
                    normalFont, XBrushes.Black,
                    new XPoint(490, y));

                y += 23;
                itemIndex++;
            }

            if (y > 650)
            {
                page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;

                gfx = XGraphics.FromPdfPage(page);
                y = 60;
            }

            y += 15;

            gfx.DrawLine(XPens.DarkGray, margin, y,
                pageWidth - margin, y);

            y += 25;

            gfx.DrawString($"Subtotal: PKR {CalculateSubtotal():N2}",
                headingFont, XBrushes.Black,
                new XPoint(390, y));

            y += 23;

            gfx.DrawString(
                $"Discount ({numDiscount.Value:N2}%): PKR {CalculateDiscount():N2}",
                normalFont, XBrushes.Black,
                new XPoint(390, y));

            y += 30;

            gfx.DrawString($"Grand Total: PKR {CalculateGrandTotal():N2}",
                totalFont, XBrushes.DarkGreen,
                new XPoint(350, y));

            y += 55;

            gfx.DrawString(
                "Thank you for choosing SAHA Care Pharmacy!",
                normalFont, XBrushes.Black,
                new XRect(margin, y, pageWidth - 2 * margin, 20),
                XStringFormats.TopCenter);

            document.Save(filePath);
        }

        // DATA CLASSES

        private class CustomerItem
        {
            public int CustomerID { get; set; }
            public string FullName { get; set; } = "";
        }

        private class MedicineBatchItem
        {
            public int BatchID { get; set; }
            public string MedicineName { get; set; } = "";
            public string BatchNumber { get; set; } = "";
            public int AvailableQuantity { get; set; }
            public decimal SellingPrice { get; set; }
            public DateTime ExpiryDate { get; set; }

            public string DisplayText =>
                $"{MedicineName} | Batch: {BatchNumber} | " +
                $"Stock: {AvailableQuantity} | PKR {SellingPrice:N2}";
        }

        private class CartItem
        {
            public int BatchID { get; set; }
            public string MedicineName { get; set; } = "";
            public string BatchNumber { get; set; } = "";
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }

            public decimal LineTotal => Quantity * UnitPrice;
        }
    }
}