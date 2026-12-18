using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class BatchRecallForm : Form
    {
        private DataTable _batchesTable = new();

        public BatchRecallForm()
        {
            InitializeComponent();
            WireEvents();
            Shown += async (_, _) => await LoadBatchesAsync();
        }

        private void WireEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadBatchesAsync();
            txtSearch.TextChanged += (_, _) => ApplySearchFilter();
            dgvBatches.SelectionChanged += async (_, _) => await LoadBatchTrackingAsync();
            btnMarkRecalled.Click += async (_, _) => await MarkSelectedBatchRecalledAsync();
            btnExportReport.Click += (_, _) => ExportRecallCsv();
        }

        private async Task LoadBatchesAsync()
        {
            lblStatus.Text = "Loading medicine batches...";
            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                await conn.OpenAsync();

                const string sql = @"
                    SELECT
                        b.BatchID,
                        m.MedicineName,
                        b.BatchNumber,
                        b.CurrentQuantity AS RemainingQty,
                        b.ExpiryDate,
                        CAST(CASE WHEN b.IsRecalled = 1 THEN 1 ELSE 0 END AS BIT) AS IsRecalled
                    FROM MedicineBatches b
                    LEFT JOIN Medicines m ON m.MedicineID = b.MedicineID
                    ORDER BY b.IsRecalled DESC, b.ExpiryDate ASC;";

                using var adapter = new SqlDataAdapter(sql, conn);
                _batchesTable = new DataTable();
                adapter.Fill(_batchesTable);

                dgvBatches.DataSource = _batchesTable;
                ApplySearchFilter();
                lblStatus.Text = $"Loaded {_batchesTable.Rows.Count} batch(es).";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Batch load error: {ex.Message}";
            }
        }

        private void ApplySearchFilter()
        {
            if (dgvBatches.DataSource is not DataTable dt)
                return;

            string q = txtSearch.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = string.IsNullOrWhiteSpace(q)
                ? string.Empty
                : $"MedicineName LIKE '%{q}%' OR BatchNumber LIKE '%{q}%'";
        }

        private async Task LoadBatchTrackingAsync()
        {
            if (dgvBatches.CurrentRow?.DataBoundItem is not DataRowView row)
                return;

            int batchId = Convert.ToInt32(row["BatchID"]);
            int remaining = row["RemainingQty"] == DBNull.Value ? 0 : Convert.ToInt32(row["RemainingQty"]);
            bool isRecalled = row["IsRecalled"] != DBNull.Value && Convert.ToBoolean(row["IsRecalled"]);

            lblRemainingVal.Text = $"Remaining: {remaining}";
            btnMarkRecalled.Enabled = !isRecalled;
            btnMarkRecalled.Text = isRecalled ? "Already Recalled" : "Mark Recalled";

            long soldQty = 0;
            DataTable customersDt = new();

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                await conn.OpenAsync();

                // Defensive lookup: works if SaleItems/SaleDetails has BatchID
                soldQty = await TryGetSoldQuantityAsync(conn, batchId);
                customersDt = await TryGetAffectedCustomersAsync(conn, batchId);
            }
            catch
            {
                // Keep UI safe if optional tracking columns differ
            }

            lblSoldVal.Text = $"Sold: {soldQty}";
            dgvCustomers.DataSource = customersDt;
            lblCustomersVal.Text = $"Customers: {customersDt.Rows.Count}";
        }

        private static async Task<long> TryGetSoldQuantityAsync(SqlConnection conn, int batchId)
        {
            string[] candidateQueries =
            {
                "SELECT ISNULL(SUM(Quantity), 0) FROM SaleItems WHERE BatchID = @BatchID;",
                "SELECT ISNULL(SUM(Quantity), 0) FROM SaleDetails WHERE BatchID = @BatchID;"
            };

            foreach (string sql in candidateQueries)
            {
                try
                {
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@BatchID", batchId);
                    object? res = await cmd.ExecuteScalarAsync();
                    if (res != null && res != DBNull.Value)
                        return Convert.ToInt64(res);
                }
                catch (SqlException)
                {
                    // Try next candidate table name
                }
            }
            return 0;
        }

        private static async Task<DataTable> TryGetAffectedCustomersAsync(SqlConnection conn, int batchId)
        {
            var dt = new DataTable();
            string[] candidateQueries =
            {
                @"SELECT DISTINCT
                    c.CustomerID,
                    c.FullName AS CustomerName,
                    c.Phone,
                    s.SaleID,
                    s.SaleDate,
                    si.Quantity AS QtyPurchased
                  FROM SaleItems si
                  JOIN Sales s ON s.SaleID = si.SaleID
                  LEFT JOIN Customers c ON c.CustomerID = s.CustomerID
                  WHERE si.BatchID = @BatchID
                  ORDER BY s.SaleDate DESC;",
                @"SELECT DISTINCT
                    c.CustomerID,
                    c.FullName AS CustomerName,
                    c.Phone,
                    s.SaleID,
                    s.SaleDate,
                    sd.Quantity AS QtyPurchased
                  FROM SaleDetails sd
                  JOIN Sales s ON s.SaleID = sd.SaleID
                  LEFT JOIN Customers c ON c.CustomerID = s.CustomerID
                  WHERE sd.BatchID = @BatchID
                  ORDER BY s.SaleDate DESC;"
            };

            foreach (string sql in candidateQueries)
            {
                try
                {
                    using var cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@BatchID", batchId);
                    using var adapter = new SqlDataAdapter(cmd);
                    dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
                catch (SqlException)
                {
                    // Try next candidate table name
                }
            }

            dt.Columns.Add("Info", typeof(string));
            dt.Rows.Add("Customer tracking table/column not matched in DB yet.");
            return dt;
        }

        private async Task MarkSelectedBatchRecalledAsync()
        {
            if (dgvBatches.CurrentRow?.DataBoundItem is not DataRowView row)
                return;

            int batchId = Convert.ToInt32(row["BatchID"]);
            string batchNo = row["BatchNumber"]?.ToString() ?? "";
            string medName = row["MedicineName"]?.ToString() ?? "";
            string reason = string.IsNullOrWhiteSpace(txtReason.Text)
                ? "Recalled by pharmacist/admin"
                : txtReason.Text.Trim();

            var confirm = MessageBox.Show(
                $"Mark batch '{batchNo}' ({medName}) as RECALLED?\nSales of this batch will be blocked.",
                "Confirm Batch Recall",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                await conn.OpenAsync();

                const string sql = @"
                    UPDATE MedicineBatches
                    SET IsRecalled = 1
                    WHERE BatchID = @BatchID;";

                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@BatchID", batchId);
                await cmd.ExecuteNonQueryAsync();

                // Optional audit log if RecallLogs table exists
                try
                {
                    const string logSql = @"
                        IF OBJECT_ID('RecallLogs', 'U') IS NOT NULL
                        INSERT INTO RecallLogs (BatchID, Reason, RecalledBy, RecalledAt)
                        VALUES (@BatchID, @Reason, @UserName, GETDATE());";
                    using var logCmd = new SqlCommand(logSql, conn);
                    logCmd.Parameters.AddWithValue("@BatchID", batchId);
                    logCmd.Parameters.AddWithValue("@Reason", reason);
                    logCmd.Parameters.AddWithValue("@UserName",
                        string.IsNullOrWhiteSpace(UserSession.Username) ? "System" : UserSession.Username);
                    await logCmd.ExecuteNonQueryAsync();
                }
                catch { /* Optional audit table */ }

                MessageBox.Show($"Batch '{batchNo}' marked as recalled.", "Recall Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadBatchesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to recall batch: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportRecallCsv()
        {
            if (_batchesTable.Rows.Count == 0)
            {
                MessageBox.Show("No batch data to export.", "Export Recall Report");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"SAHA_Recall_Report_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK)
                return;

            var sb = new StringBuilder();
            sb.AppendLine("BatchID,MedicineName,BatchNumber,RemainingQty,ExpiryDate,IsRecalled");

            foreach (DataRow r in _batchesTable.Rows)
            {
                string line = string.Join(",",
                    EscapeCsv(r["BatchID"]),
                    EscapeCsv(r["MedicineName"]),
                    EscapeCsv(r["BatchNumber"]),
                    EscapeCsv(r["RemainingQty"]),
                    EscapeCsv(r["ExpiryDate"]),
                    EscapeCsv(r["IsRecalled"]));
                sb.AppendLine(line);
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            lblStatus.Text = $"Exported recall report to {Path.GetFileName(sfd.FileName)}";
        }

        private static string EscapeCsv(object? val)
        {
            string s = val?.ToString() ?? string.Empty;
            if (s.Contains(',') || s.Contains('"') || s.Contains('\n'))
                return $"\"{s.Replace("\"", "\"\"")}\"";
            return s;
        }
    }
}