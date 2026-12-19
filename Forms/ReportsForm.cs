using System.Data;
using System.Drawing.Printing;
using System.Text;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly PrintDocument _printDoc = new();
        private int _printRowIndex;

        public ReportsForm()
        {
            InitializeComponent();

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;

            _printDoc.DocumentName = "SAHA Care Pharmacy Report";
            _printDoc.PrintPage += PrintDoc_PrintPage;

            btnRefresh.Click += async (_, _) => await LoadAllReportsAsync();
            btnExportCsv.Click += (_, _) => ExportActiveTabCsv();
            btnPrint.Click += (_, _) => PrintActiveTab();

            Shown += async (_, _) => await LoadAllReportsAsync();
        }

        private async Task LoadAllReportsAsync()
        {
            btnRefresh.Enabled = false;
            lblStatus.Text = "Loading reports...";

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                await conn.OpenAsync();

                DataTable dtSales = await TryLoadTableAsync(conn, @"
                    SELECT
                        SaleID,
                        SaleDate,
                        TotalAmount,
                        ISNULL(PaymentMethod, 'Cash') AS PaymentMethod
                    FROM Sales
                    WHERE SaleDate BETWEEN @FromDate AND @ToDate
                    ORDER BY SaleDate DESC;",
                    new SqlParameter("@FromDate", fromDate),
                    new SqlParameter("@ToDate", toDate));

                dgvSales.DataSource = dtSales;

                decimal revenue = 0m;
                if (dtSales.Columns.Contains("TotalAmount"))
                {
                    foreach (DataRow r in dtSales.Rows)
                        if (r["TotalAmount"] != DBNull.Value)
                            revenue += Convert.ToDecimal(r["TotalAmount"]);
                }

                lblRevenueVal.Text = revenue.ToString("N2");
                lblOrdersVal.Text = dtSales.Rows.Count.ToString();

                DataTable dtInventory = await TryLoadTableAsync(conn, @"
                    SELECT
                        m.MedicineID,
                        m.MedicineName,
                        b.BatchNumber,
                        b.CurrentQuantity AS RemainingQty,
                        m.ReorderLevel,
                        b.ExpiryDate,
                        CASE
                            WHEN b.IsRecalled = 1 THEN 'Recalled'
                            WHEN b.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'Expired'
                            WHEN b.ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE)) THEN 'Near Expiry'
                            WHEN b.CurrentQuantity <= m.ReorderLevel THEN 'Low Stock'
                            ELSE 'Healthy'
                        END AS Status
                    FROM MedicineBatches b
                    LEFT JOIN Medicines m ON m.MedicineID = b.MedicineID
                    ORDER BY Status, b.ExpiryDate ASC;");

                dgvInventory.DataSource = dtInventory;

                int alertCount = 0;
                if (dtInventory.Columns.Contains("Status"))
                {
                    foreach (DataRow r in dtInventory.Rows)
                    {
                        string s = r["Status"]?.ToString() ?? "";
                        if (s is "Low Stock" or "Near Expiry" or "Expired")
                            alertCount++;
                    }
                }
                lblAlertsVal.Text = alertCount.ToString();

                DataTable dtRecall = await TryLoadTableAsync(conn, @"
                    SELECT
                        b.BatchID,
                        m.MedicineName,
                        b.BatchNumber,
                        b.CurrentQuantity AS RemainingQty,
                        b.ExpiryDate
                    FROM MedicineBatches b
                    LEFT JOIN Medicines m ON m.MedicineID = b.MedicineID
                    WHERE b.IsRecalled = 1
                    ORDER BY b.ExpiryDate ASC;");

                dgvRecall.DataSource = dtRecall;
                lblRecallsVal.Text = dtRecall.Rows.Count.ToString();

                lblStatus.Text = $"Reports updated ({dtpFrom.Value:dd-MMM-yyyy} to {dtpTo.Value:dd-MMM-yyyy})";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Report load warning: {ex.Message}";
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private static async Task<DataTable> TryLoadTableAsync(
            SqlConnection conn,
            string sql,
            params SqlParameter[] parameters)
        {
            var dt = new DataTable();
            try
            {
                using var cmd = new SqlCommand(sql, conn);
                if (parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                using var reader = await cmd.ExecuteReaderAsync();
                dt.Load(reader);
            }
            catch (SqlException ex)
            {
                dt.Columns.Add("Info", typeof(string));
                dt.Rows.Add($"Query fallback: {ex.Message}");
            }
            return dt;
        }

        private DataGridView GetActiveGrid()
        {
            if (tabReports.SelectedTab == tabInventory) return dgvInventory;
            if (tabReports.SelectedTab == tabRecall) return dgvRecall;
            return dgvSales;
        }

        private void ExportActiveTabCsv()
        {
            var grid = GetActiveGrid();
            if (grid.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("No rows to export in the selected report tab.", "Export CSV");
                return;
            }

            string tabSlug = tabReports.SelectedTab?.Text.Replace(" ", "_").Replace("&", "and") ?? "Report";
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"SAHA_{tabSlug}_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", dt.Columns.Cast<DataColumn>().Select(c => EscapeCsv(c.ColumnName))));

            foreach (DataRow row in dt.Rows)
            {
                sb.AppendLine(string.Join(",", row.ItemArray.Select(EscapeCsv)));
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            lblStatus.Text = $"Exported {Path.GetFileName(sfd.FileName)}";
        }

        private void PrintActiveTab()
        {
            try
            {
                using var dialog = new PrintDialog
                {
                    Document = _printDoc,
                    UseEXDialog = true
                };

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                _printRowIndex = 0;
                _printDoc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Print failed: {ex.Message}", "Print Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDoc_PrintPage(object? sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            using var titleFont = new Font("Segoe UI", 16, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 9.5f);

            string tabName = tabReports.SelectedTab?.Text ?? "Report";
            g.DrawString($"SAHA Care Pharmacy - {tabName}", titleFont, Brushes.DarkGreen, left, y);
            y += 30;
            g.DrawString($"Range: {dtpFrom.Value:dd-MMM-yyyy} to {dtpTo.Value:dd-MMM-yyyy}", subFont, Brushes.Black, left, y);
            y += 28;

            var grid = GetActiveGrid();
            while (_printRowIndex < grid.Rows.Count)
            {
                if (y + 22 > e.MarginBounds.Bottom)
                {
                    e.HasMorePages = true;
                    return;
                }

                var cells = grid.Rows[_printRowIndex].Cells
                    .Cast<DataGridViewCell>()
                    .Select(c => c.Value?.ToString() ?? "");

                g.DrawString(string.Join("  |  ", cells), subFont, Brushes.Black, left, y);
                y += 22;
                _printRowIndex++;
            }

            e.HasMorePages = false;
        }

        private static string EscapeCsv(object? val)
        {
            string s = val?.ToString() ?? "";
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}