using System.Data;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class DashboardForm : Form
    {
        private string? _lastError;

        public DashboardForm()
        {
            InitializeComponent();
            BindUserSession();
            WireEvents();
            Shown += async (_, _) => await LoadDashboardDataAsync();
        }

        private void BindUserSession()
        {
            string displayUser = string.IsNullOrWhiteSpace(UserSession.FullName)
                ? "Pharmacist"
                : $"{UserSession.FullName} ({UserSession.Role})";

            lblUserInfo.Text = $"Logged in: {displayUser}";
        }

        private void WireEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadDashboardDataAsync();

            btnBatchRecall.Click += (_, _) =>
            {
                // Jab BatchRecallForm ban jaye to yahan khol lena:
                // using var recallForm = new BatchRecallForm();
                // recallForm.ShowDialog();
                MessageBox.Show("Batch Recall form yahan connect hoga.", "Batch Recall");
            };

            btnLogout.Click += (_, _) =>
            {
                UserSession.Clear();
                Close();
            };
        }

        private async Task LoadDashboardDataAsync()
        {
            btnRefresh.Enabled = false;
            lblStatus.Text = "Loading live dashboard metrics...";
            _lastError = null;

            try
            {
                using SqlConnection conn = DatabaseHelper.GetConnection();
                await conn.OpenAsync();

                // Total stock (recalled batches shamil nahi)
                lblTotalStockVal.Text = (await TryScalarAsync(conn,
                    "SELECT ISNULL(SUM(CurrentQuantity), 0) FROM MedicineBatches WHERE IsRecalled = 0;")).ToString();

                // Low stock (batch quantity <= medicine ReorderLevel)
                lblLowStockVal.Text = (await TryScalarAsync(conn, @"
                    SELECT COUNT(*)
                    FROM MedicineBatches b
                    JOIN Medicines m ON m.MedicineID = b.MedicineID
                    WHERE b.IsRecalled = 0
                      AND b.CurrentQuantity <= m.ReorderLevel;")).ToString();

                // Expiring within 30 days (expired bhi shamil)
                lblExpiringVal.Text = (await TryScalarAsync(conn, @"
                    SELECT COUNT(*)
                    FROM MedicineBatches
                    WHERE IsRecalled = 0
                      AND ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE));")).ToString();

                decimal totalSales = await TryDecimalScalarAsync(conn,
                    "SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales;");
                lblTotalSalesVal.Text = totalSales.ToString("N2");

                DataTable dtAlerts = await TryTableAsync(conn, @"
                    SELECT TOP 50
                        m.MedicineID,
                        m.MedicineName,
                        b.BatchNumber,
                        b.CurrentQuantity AS Quantity,
                        m.ReorderLevel,
                        b.ExpiryDate,
                        CASE
                            WHEN b.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'Expired'
                            WHEN b.ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE)) THEN 'Near Expiry'
                            ELSE 'Low Stock'
                        END AS AlertType
                    FROM MedicineBatches b
                    JOIN Medicines m ON m.MedicineID = b.MedicineID
                    WHERE b.IsRecalled = 0
                      AND (b.CurrentQuantity <= m.ReorderLevel
                           OR b.ExpiryDate <= DATEADD(DAY, 30, CAST(GETDATE() AS DATE)))
                    ORDER BY b.ExpiryDate ASC;");

                dgvAlerts.DataSource = dtAlerts;

                lblStatus.Text = _lastError == null
                    ? $"Last updated: {DateTime.Now:hh:mm:ss tt}"
                    : $"Query error: {_lastError}";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Dashboard load warning: {ex.Message}";
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private async Task<long> TryScalarAsync(SqlConnection conn, string sql)
        {
            try
            {
                using var cmd = new SqlCommand(sql, conn);
                object? res = await cmd.ExecuteScalarAsync();
                return res == null || res == DBNull.Value ? 0 : Convert.ToInt64(res);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return 0;
            }
        }

        private async Task<decimal> TryDecimalScalarAsync(SqlConnection conn, string sql)
        {
            try
            {
                using var cmd = new SqlCommand(sql, conn);
                object? res = await cmd.ExecuteScalarAsync();
                return res == null || res == DBNull.Value ? 0m : Convert.ToDecimal(res);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return 0m;
            }
        }

        private async Task<DataTable> TryTableAsync(SqlConnection conn, string sql)
        {
            var dt = new DataTable();
            try
            {
                using var cmd = new SqlCommand(sql, conn);
                using var reader = await cmd.ExecuteReaderAsync();
                dt.Load(reader);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
            }
            return dt;
        }
    }
}