using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms;

public partial class PurchaseManagementForm : Form
{
    private readonly string _connectionString;
    private readonly DataTable _itemsTable;

    private sealed class LookupItem
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public decimal DefaultSellingPrice { get; init; }
    }

    public PurchaseManagementForm() : this(DatabaseHelper.ConnectionString)
    {
    }

    public PurchaseManagementForm(string connectionString)
    {
        _connectionString = connectionString;
        _itemsTable = CreateItemsTable();
        InitializeComponent();
        ConfigureGrid();
        WireEvents();
        LoadLookups();
        ResetForm();
    }

    private static DataTable CreateItemsTable()
    {
        var dt = new DataTable();
        dt.Columns.Add("MedicineID", typeof(int));
        dt.Columns.Add("MedicineName", typeof(string));
        dt.Columns.Add("BatchNumber", typeof(string));
        dt.Columns.Add("ExpiryDate", typeof(DateTime));
        dt.Columns.Add("Quantity", typeof(int));
        dt.Columns.Add("UnitCost", typeof(decimal));
        dt.Columns.Add("SellingPrice", typeof(decimal));
        dt.Columns.Add("LineTotal", typeof(decimal));
        return dt;
    }

    private void ConfigureGrid()
    {
        gridPurchaseItems.DataSource = _itemsTable;

        if (gridPurchaseItems.Columns["MedicineID"] is { } medIdCol)
            medIdCol.Visible = false;
        if (gridPurchaseItems.Columns["MedicineName"] is { } medNameCol)
            medNameCol.HeaderText = "Medicine";
        if (gridPurchaseItems.Columns["BatchNumber"] is { } batchCol)
            batchCol.HeaderText = "Batch No.";
        if (gridPurchaseItems.Columns["ExpiryDate"] is { } expCol)
        {
            expCol.HeaderText = "Expiry Date";
            expCol.DefaultCellStyle.Format = "yyyy-MM-dd";
        }
        if (gridPurchaseItems.Columns["Quantity"] is { } qtyCol)
            qtyCol.HeaderText = "Qty";
        if (gridPurchaseItems.Columns["UnitCost"] is { } costCol)
        {
            costCol.HeaderText = "Unit Cost";
            costCol.DefaultCellStyle.Format = "N2";
        }
        if (gridPurchaseItems.Columns["SellingPrice"] is { } sellCol)
        {
            sellCol.HeaderText = "Sell Price";
            sellCol.DefaultCellStyle.Format = "N2";
        }
        if (gridPurchaseItems.Columns["LineTotal"] is { } totalCol)
        {
            totalCol.HeaderText = "Line Total";
            totalCol.DefaultCellStyle.Format = "N2";
        }
    }

    private void WireEvents()
    {
        btnClearPurchase.Click += (_, _) => ResetForm();
        btnAddItem.Click += (_, _) => AddLineItem();
        btnRemoveItem.Click += (_, _) => RemoveSelectedLineItem();
        numDiscount.ValueChanged += (_, _) => RecalculateTotals();
        btnSavePurchase.Click += (_, _) => SavePurchase();

        cmbMedicine.SelectedIndexChanged += (_, _) =>
        {
            if (cmbMedicine.SelectedItem is LookupItem med && med.DefaultSellingPrice > 0)
            {
                decimal clamped = Math.Min(numSellingPrice.Maximum, Math.Max(numSellingPrice.Minimum, med.DefaultSellingPrice));
                numSellingPrice.Value = clamped;
            }
        };
    }

    private void LoadLookups()
    {
        cmbStatus.Items.Clear();
        cmbStatus.Items.Add("Completed");
        cmbStatus.Items.Add("Pending");
        cmbStatus.SelectedIndex = 0;

        LoadSuppliersCombo();
        LoadMedicinesCombo();
    }

    private void LoadSuppliersCombo()
    {
        var suppliers = new List<LookupItem>();
        const string sql = @"
            SELECT SupplierID, SupplierName
            FROM dbo.Suppliers
            WHERE IsActive = 1
            ORDER BY SupplierName;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            suppliers.Add(new LookupItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        cmbSupplier.DataSource = suppliers;
        cmbSupplier.DisplayMember = nameof(LookupItem.Name);
        cmbSupplier.ValueMember = nameof(LookupItem.Id);
        cmbSupplier.SelectedIndex = suppliers.Count > 0 ? 0 : -1;
    }

    private void LoadMedicinesCombo()
    {
        var medicines = new List<LookupItem>();
        const string sql = @"
            SELECT MedicineID, MedicineName
            FROM dbo.Medicines
            WHERE IsActive = 1
            ORDER BY MedicineName;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            medicines.Add(new LookupItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                DefaultSellingPrice = 0m
            });
        }

        cmbMedicine.DataSource = medicines;
        cmbMedicine.DisplayMember = nameof(LookupItem.Name);
        cmbMedicine.ValueMember = nameof(LookupItem.Id);
        cmbMedicine.SelectedIndex = medicines.Count > 0 ? 0 : -1;
    }

    private void AddLineItem()
    {
        if (cmbMedicine.SelectedItem is not LookupItem med)
        {
            MessageBox.Show("Please select a medicine.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string batchNo = txtBatchNo.Text.Trim();
        if (string.IsNullOrWhiteSpace(batchNo))
        {
            MessageBox.Show("Batch No. is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtBatchNo.Focus();
            return;
        }

        int qty = (int)numQuantity.Value;
        decimal unitCost = numUnitCost.Value;
        decimal sellingPrice = numSellingPrice.Value > 0 ? numSellingPrice.Value : unitCost;
        decimal lineTotal = qty * unitCost;

        DataRow? existing = null;
        foreach (DataRow row in _itemsTable.Rows)
        {
            int rowMedId = Convert.ToInt32(row["MedicineID"]);
            string rowBatch = row["BatchNumber"]?.ToString() ?? string.Empty;
            if (rowMedId == med.Id && string.Equals(rowBatch, batchNo, StringComparison.OrdinalIgnoreCase))
            {
                existing = row;
                break;
            }
        }

        if (existing != null)
        {
            int newQty = Convert.ToInt32(existing["Quantity"]) + qty;
            existing["Quantity"] = newQty;
            existing["UnitCost"] = unitCost;
            existing["SellingPrice"] = sellingPrice;
            existing["ExpiryDate"] = dtpExpiryDate.Value.Date;
            existing["LineTotal"] = newQty * unitCost;
        }
        else
        {
            _itemsTable.Rows.Add(
                med.Id,
                med.Name,
                batchNo,
                dtpExpiryDate.Value.Date,
                qty,
                unitCost,
                sellingPrice,
                lineTotal);
        }

        txtBatchNo.Clear();
        numQuantity.Value = 10;
        numUnitCost.Value = 0;
        RecalculateTotals();
    }

    private void RemoveSelectedLineItem()
    {
        if (gridPurchaseItems.CurrentRow?.DataBoundItem is not DataRowView rowView)
            return;

        _itemsTable.Rows.Remove(rowView.Row);
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        decimal subtotal = 0m;
        foreach (DataRow row in _itemsTable.Rows)
        {
            subtotal += Convert.ToDecimal(row["LineTotal"]);
        }

        decimal discount = numDiscount.Value;
        if (discount > subtotal)
        {
            discount = subtotal;
            numDiscount.Value = discount;
        }

        decimal total = subtotal - discount;
        lblSubtotal.Text = $"Subtotal: {subtotal:N2}";
        lblTotalAmount.Text = $"Total: {total:N2}";
    }

    private decimal CalculateSubtotal()
    {
        decimal subtotal = 0m;
        foreach (DataRow row in _itemsTable.Rows)
        {
            subtotal += Convert.ToDecimal(row["LineTotal"]);
        }
        return subtotal;
    }

    private void SavePurchase()
    {
        if (cmbSupplier.SelectedItem is not LookupItem supplier)
        {
            MessageBox.Show("Please select a supplier.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string invoiceNo = txtInvoiceNo.Text.Trim();
        if (string.IsNullOrWhiteSpace(invoiceNo))
        {
            MessageBox.Show("Invoice No. is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtInvoiceNo.Focus();
            return;
        }

        if (_itemsTable.Rows.Count == 0)
        {
            MessageBox.Show("Please add at least one medicine item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal subtotal = CalculateSubtotal();
        decimal discount = Math.Min(numDiscount.Value, subtotal);
        decimal totalAmount = subtotal - discount;
        string status = cmbStatus.SelectedItem?.ToString() ?? "Completed";

        using var conn = new SqlConnection(_connectionString);
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            const string insertPurchaseSql = @"
                INSERT INTO dbo.Purchases (SupplierID, InvoiceNo, PurchaseDate, TotalAmount, Status)
                VALUES (@SupplierID, @InvoiceNo, @PurchaseDate, @TotalAmount, @Status);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int purchaseId;
            using (var cmdPurchase = new SqlCommand(insertPurchaseSql, conn, tx))
            {
                cmdPurchase.Parameters.AddWithValue("@SupplierID", supplier.Id);
                cmdPurchase.Parameters.AddWithValue("@InvoiceNo", invoiceNo);
                cmdPurchase.Parameters.AddWithValue("@PurchaseDate", dtpPurchaseDate.Value.Date);
                cmdPurchase.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmdPurchase.Parameters.AddWithValue("@Status", status);
                purchaseId = Convert.ToInt32(cmdPurchase.ExecuteScalar());
            }

            const string insertDetailSql = @"
                INSERT INTO dbo.PurchaseDetails (PurchaseID, MedicineID, BatchNumber, ExpiryDate, Quantity, UnitCost, LineTotal)
                VALUES (@PurchaseID, @MedicineID, @BatchNumber, @ExpiryDate, @Quantity, @UnitCost, @LineTotal);";

            const string updateBatchSql = @"
                IF EXISTS (SELECT 1 FROM dbo.MedicineBatches WHERE MedicineID = @MedicineID AND BatchNumber = @BatchNumber)
                BEGIN
                    UPDATE dbo.MedicineBatches
                    SET Quantity = Quantity + @Quantity,
                        PurchasePrice = @UnitCost,
                        SellingPrice = CASE WHEN @SellingPrice > 0 THEN @SellingPrice ELSE SellingPrice END,
                        ExpiryDate = @ExpiryDate
                    WHERE MedicineID = @MedicineID AND BatchNumber = @BatchNumber;
                END
                ELSE
                BEGIN
                    INSERT INTO dbo.MedicineBatches (MedicineID, BatchNumber, ExpiryDate, Quantity, PurchasePrice, SellingPrice)
                    VALUES (@MedicineID, @BatchNumber, @ExpiryDate, @Quantity, @UnitCost, @SellingPrice);
                END;";

            foreach (DataRow item in _itemsTable.Rows)
            {
                int medId = Convert.ToInt32(item["MedicineID"]);
                string batchNo = item["BatchNumber"]?.ToString() ?? string.Empty;
                DateTime expiry = Convert.ToDateTime(item["ExpiryDate"]).Date;
                int qty = Convert.ToInt32(item["Quantity"]);
                decimal unitCost = Convert.ToDecimal(item["UnitCost"]);
                decimal sellPrice = Convert.ToDecimal(item["SellingPrice"]);
                decimal lineTotal = Convert.ToDecimal(item["LineTotal"]);

                using (var cmdDetail = new SqlCommand(insertDetailSql, conn, tx))
                {
                    cmdDetail.Parameters.AddWithValue("@PurchaseID", purchaseId);
                    cmdDetail.Parameters.AddWithValue("@MedicineID", medId);
                    cmdDetail.Parameters.AddWithValue("@BatchNumber", batchNo);
                    cmdDetail.Parameters.AddWithValue("@ExpiryDate", expiry);
                    cmdDetail.Parameters.AddWithValue("@Quantity", qty);
                    cmdDetail.Parameters.AddWithValue("@UnitCost", unitCost);
                    cmdDetail.Parameters.AddWithValue("@LineTotal", lineTotal);
                    cmdDetail.ExecuteNonQuery();
                }

                if (string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    using var cmdBatch = new SqlCommand(updateBatchSql, conn, tx);
                    cmdBatch.Parameters.AddWithValue("@MedicineID", medId);
                    cmdBatch.Parameters.AddWithValue("@BatchNumber", batchNo);
                    cmdBatch.Parameters.AddWithValue("@ExpiryDate", expiry);
                    cmdBatch.Parameters.AddWithValue("@Quantity", qty);
                    cmdBatch.Parameters.AddWithValue("@UnitCost", unitCost);
                    cmdBatch.Parameters.AddWithValue("@SellingPrice", sellPrice);
                    cmdBatch.ExecuteNonQuery();
                }
            }

            tx.Commit();
            MessageBox.Show(
                string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)
                    ? "Purchase saved and stock updated successfully."
                    : "Purchase saved successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ResetForm();
        }
        catch (Exception ex)
        {
            tx.Rollback();
            MessageBox.Show($"Error saving purchase: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ResetForm()
    {
        if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
        if (cmbMedicine.Items.Count > 0) cmbMedicine.SelectedIndex = 0;
        if (cmbStatus.Items.Count > 0) cmbStatus.SelectedIndex = 0;

        txtInvoiceNo.Clear();
        txtBatchNo.Clear();
        dtpPurchaseDate.Value = DateTime.Today;
        dtpExpiryDate.Value = DateTime.Today.AddMonths(12);
        numQuantity.Value = 10;
        numUnitCost.Value = 0;
        numSellingPrice.Value = 0;
        numDiscount.Value = 0;

        _itemsTable.Rows.Clear();
        RecalculateTotals();
    }
}