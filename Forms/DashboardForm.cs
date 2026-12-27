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
            ApplyRolePermissions();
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

        private void ApplyRolePermissions()
        {
            // Admin-only module (Sohail Ameen) hidden for Pharmacist
            btnNavUsers.Visible = UserSession.IsAdmin;
            btnNavUsers.Enabled = UserSession.IsAdmin;
        }

        private void WireEvents()
        {
            btnRefresh.Click += async (_, _) => await LoadDashboardDataAsync();

            btnNavDashboard.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavDashboard);
                await LoadDashboardDataAsync();
            };

            btnNavInventory.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavInventory);
                try
                {
                    using var f = new MedicineInventoryForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Medicines & Inventory form open error:\n{ex.Message}",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavSales.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavSales);
                try
                {
                    using var f = new SalesForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Sales form open error: {ex.Message}", "Sales & Billing",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavWastePrediction.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavWastePrediction);
                try
                {
                    using var f = new WastePredictionForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Waste Prediction form open error:\n{ex.Message}",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavSuppliers.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavSuppliers);
                try
                {
                    using var f = new SupplierManagementForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Suppliers & Purchases form open error:\n{ex.Message}",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavManagePurchases.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavManagePurchases);
                try
                {
                    using var f = new PurchaseManagementForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Manage Purchases form open error:\n{ex.Message}",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavPurchaseHistory.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavPurchaseHistory);
                try
                {
                    using var f = new PurchaseHistoryReportForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Purchase History Report form open error:\n{ex.Message}",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnBatchRecall.Click += async (_, _) => await OpenBatchRecallAsync();
            btnNavBatchRecall.Click += async (_, _) => await OpenBatchRecallAsync();

            btnNavReports.Click += async (_, _) =>
            {
                SetActiveNavButton(btnNavReports);
                try
                {
                    using var f = new ReportsForm();
                    f.StartPosition = FormStartPosition.CenterParent;
                    f.ShowDialog(this);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Reports form open error: {ex.Message}", "Reports",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetActiveNavButton(btnNavDashboard);
                    await LoadDashboardDataAsync();
                }
            };

            btnNavUsers.Click += async (_, _) =>
            {
                if (!UserSession.IsAdmin)
                {
                    MessageBox.Show("Only Admin can access User Management.", "Access Denied",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: using var f = new UserManagementForm(); f.ShowDialog(this);
                ShowModulePlaceholder("User Management", "Sohail Ameen");
                await LoadDashboardDataAsync();
            };

            btnLogout.Click += (_, _) =>
            {
                UserSession.Clear();
                Close();
            };
        }

        private async Task OpenBatchRecallAsync()
        {
            SetActiveNavButton(btnNavBatchRecall);
            try
            {
                using var recallForm = new BatchRecallForm();
                recallForm.StartPosition = FormStartPosition.CenterParent;
                recallForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Batch Recall form open error: {ex.Message}", "Batch Recall",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetActiveNavButton(btnNavDashboard);
                await LoadDashboardDataAsync();
            }
        }

        private void SetActiveNavButton(Button activeButton)
        {
            Button[] navButtons =
            {
                btnNavDashboard,
                btnNavInventory,
                btnNavSales,
                btnNavWastePrediction,
                btnNavSuppliers,
                btnNavManagePurchases,
                btnNavPurchaseHistory,
                btnNavBatchRecall,
                btnNavReports,
                btnNavUsers
            };

            foreach (var btn in navButtons)
            {
                bool active = btn == activeButton;
                btn.BackColor = active ? Color.FromArgb(13, 106, 86) : Color.FromArgb(30, 41, 59);
                btn.Font = new Font("Segoe UI", 9.5f, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private static void ShowModulePlaceholder(string moduleName, string owner)
        {
            MessageBox.Show(
                $"{moduleName} module ({owner}) yahan connect hoga.",
                moduleName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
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

                lblTotalStockVal.Text = (await TryScalarAsync(conn,
                    "SELECT ISNULL(SUM(CurrentQuantity), 0) FROM MedicineBatches WHERE IsRecalled = 0;")).ToString();

                lblLowStockVal.Text = (await TryScalarAsync(conn, @"
                    SELECT COUNT(*)
                    FROM MedicineBatches b
                    JOIN Medicines m ON m.MedicineID = b.MedicineID
                    WHERE b.IsRecalled = 0
                      AND b.CurrentQuantity <= m.ReorderLevel;")).ToString();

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