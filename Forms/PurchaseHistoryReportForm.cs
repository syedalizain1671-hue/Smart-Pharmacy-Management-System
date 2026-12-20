using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms;

public partial class PurchaseHistoryReportForm : Form
{
    private readonly string _connectionString;

    private sealed class SupplierFilterItem
    {
        public int Id { get; init; }
        public string Name { get; init; } = string.Empty;
    }

    public PurchaseHistoryReportForm() : this(DatabaseHelper.ConnectionString)
    {
    }

    public PurchaseHistoryReportForm(string connectionString)
    {
        _connectionString = connectionString;
        InitializeComponent();
        WireEvents();
        SetDefaultDates();
        LoadSupplierFilter();
        LoadAllReports();
    }

    private void WireEvents()
    {
        btnRefresh.Click += (_, _) => LoadAllReports();
        btnFilter.Click += (_, _) => LoadAllReports();
        btnResetFilters.Click += (_, _) =>
        {
            SetDefaultDates();
            txtSearchInvoice.Clear();
            if (cmbFilterSupplier.Items.Count > 0)
                cmbFilterSupplier.SelectedIndex = 0;
            LoadAllReports();
        };

        gridPurchases.SelectionChanged += (_, _) => LoadSelectedPurchaseDetails();
    }

    private void SetDefaultDates()
    {
        dtpFromDate.Value = DateTime.Today.AddMonths(-1);
        dtpToDate.Value = DateTime.Today;
    }

    private void LoadSupplierFilter()
    {
        var items = new List<SupplierFilterItem>
        {
            new() { Id = 0, Name = "All Suppliers" }
        };

        const string sql = @"
            SELECT SupplierID, SupplierName
            FROM dbo.Suppliers
            ORDER BY SupplierName;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        conn.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            items.Add(new SupplierFilterItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            });
        }

        cmbFilterSupplier.DataSource = items;
        cmbFilterSupplier.DisplayMember = nameof(SupplierFilterItem.Name);
        cmbFilterSupplier.ValueMember = nameof(SupplierFilterItem.Id);
        cmbFilterSupplier.SelectedIndex = 0;
    }

    private void LoadAllReports()
    {
        LoadPurchaseHistory();
        LoadSupplierSummaryReport();
        LoadSelectedPurchaseDetails();
    }

    private void LoadPurchaseHistory()
    {
        int supplierId = cmbFilterSupplier.SelectedItem is SupplierFilterItem s ? s.Id : 0;
        string invoiceSearch = txtSearchInvoice.Text.Trim();
        DateTime fromDate = dtpFromDate.Value.Date;
        DateTime toDate = dtpToDate.Value.Date;

        const string sql = @"
            SELECT
                p.PurchaseID,
                p.InvoiceNo,
                s.SupplierName,
                p.PurchaseDate,
                p.Status,
                p.TotalAmount
            FROM dbo.Purchases p
            INNER JOIN dbo.Suppliers s ON p.SupplierID = s.SupplierID
            WHERE (@SupplierID = 0 OR p.SupplierID = @SupplierID)
              AND (@InvoiceSearch = '' OR p.InvoiceNo LIKE '%' + @InvoiceSearch + '%')
              AND CAST(p.PurchaseDate AS DATE) BETWEEN @FromDate AND @ToDate
            ORDER BY p.PurchaseDate DESC, p.PurchaseID DESC;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@SupplierID", supplierId);
        cmd.Parameters.AddWithValue("@InvoiceSearch", invoiceSearch);
        cmd.Parameters.AddWithValue("@FromDate", fromDate);
        cmd.Parameters.AddWithValue("@ToDate", toDate);

        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);

        gridPurchases.DataSource = dt;
        FormatPurchaseGrid();

        decimal totalAmount = 0m;
        foreach (DataRow row in dt.Rows)
        {
            if (row["TotalAmount"] != DBNull.Value)
                totalAmount += Convert.ToDecimal(row["TotalAmount"]);
        }

        lblTotalPurchasesCount.Text = $"Total Invoices: {dt.Rows.Count}";
        lblTotalSpent.Text = $"Total Purchase Amount: {totalAmount:N2}";
    }

    private void FormatPurchaseGrid()
    {
        if (gridPurchases.Columns["PurchaseID"] is { } idCol)
            idCol.Visible = false;
        if (gridPurchases.Columns["InvoiceNo"] is { } invCol)
            invCol.HeaderText = "Invoice No.";
        if (gridPurchases.Columns["SupplierName"] is { } supCol)
            supCol.HeaderText = "Supplier";
        if (gridPurchases.Columns["PurchaseDate"] is { } dateCol)
        {
            dateCol.HeaderText = "Date";
            dateCol.DefaultCellStyle.Format = "yyyy-MM-dd";
        }
        if (gridPurchases.Columns["Status"] is { } statusCol)
            statusCol.HeaderText = "Status";
        if (gridPurchases.Columns["TotalAmount"] is { } totCol)
        {
            totCol.HeaderText = "Total";
            totCol.DefaultCellStyle.Format = "N2";
        }
    }

    private void LoadSelectedPurchaseDetails()
    {
        if (gridPurchases.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            gridPurchaseDetails.DataSource = null;
            return;
        }

        int purchaseId = Convert.ToInt32(rowView["PurchaseID"]);

        const string sql = @"
            SELECT
                m.MedicineName,
                pd.BatchNumber,
                pd.ExpiryDate,
                pd.Quantity,
                pd.UnitCost,
                pd.LineTotal
            FROM dbo.PurchaseDetails pd
            INNER JOIN dbo.Medicines m ON pd.MedicineID = m.MedicineID
            WHERE pd.PurchaseID = @PurchaseID
            ORDER BY pd.PurchaseDetailID;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@PurchaseID", purchaseId);

        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);

        gridPurchaseDetails.DataSource = dt;
        FormatDetailsGrid();
    }

    private void FormatDetailsGrid()
    {
        if (gridPurchaseDetails.Columns["MedicineName"] is { } medCol)
            medCol.HeaderText = "Medicine";
        if (gridPurchaseDetails.Columns["BatchNumber"] is { } batchCol)
            batchCol.HeaderText = "Batch No.";
        if (gridPurchaseDetails.Columns["ExpiryDate"] is { } expCol)
        {
            expCol.HeaderText = "Expiry Date";
            expCol.DefaultCellStyle.Format = "yyyy-MM-dd";
        }
        if (gridPurchaseDetails.Columns["Quantity"] is { } qtyCol)
            qtyCol.HeaderText = "Qty";
        if (gridPurchaseDetails.Columns["UnitCost"] is { } costCol)
        {
            costCol.HeaderText = "Unit Cost";
            costCol.DefaultCellStyle.Format = "N2";
        }
        if (gridPurchaseDetails.Columns["LineTotal"] is { } totCol)
        {
            totCol.HeaderText = "Line Total";
            totCol.DefaultCellStyle.Format = "N2";
        }
    }

    private void LoadSupplierSummaryReport()
    {
        DateTime fromDate = dtpFromDate.Value.Date;
        DateTime toDate = dtpToDate.Value.Date;

        const string sql = @"
            SELECT
                s.SupplierName,
                COUNT(p.PurchaseID) AS TotalOrders,
                ISNULL(SUM(p.TotalAmount), 0) AS TotalAmount
            FROM dbo.Suppliers s
            LEFT JOIN dbo.Purchases p
                ON s.SupplierID = p.SupplierID
               AND CAST(p.PurchaseDate AS DATE) BETWEEN @FromDate AND @ToDate
            GROUP BY s.SupplierID, s.SupplierName
            ORDER BY TotalAmount DESC, s.SupplierName;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@FromDate", fromDate);
        cmd.Parameters.AddWithValue("@ToDate", toDate);

        using var adapter = new SqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);

        gridSupplierSummary.DataSource = dt;
        FormatSupplierSummaryGrid();
    }

    private void FormatSupplierSummaryGrid()
    {
        if (gridSupplierSummary.Columns["SupplierName"] is { } supCol)
            supCol.HeaderText = "Supplier";
        if (gridSupplierSummary.Columns["TotalOrders"] is { } ordCol)
            ordCol.HeaderText = "Orders";
        if (gridSupplierSummary.Columns["TotalAmount"] is { } amtCol)
        {
            amtCol.HeaderText = "Total Amount";
            amtCol.DefaultCellStyle.Format = "N2";
        }
    }
}