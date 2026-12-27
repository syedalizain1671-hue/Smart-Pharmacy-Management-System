using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class MedicineInventoryForm : Form
    {
        private int? _selectedMedicineId = null;
        private int? _selectedBatchId = null;
        private int? _selectedAlertId = null;

        private bool _isLoadingMedicines = false;
        private bool _isLoadingBatches = false;
        private bool _isLoadingAlerts = false;
        private bool _isInitializing = false;

        private const int NearExpiryDays = 30;

        public MedicineInventoryForm()
        {
            InitializeComponent();
            WireEvents();
            Load += MedicineInventoryForm_Load;
        }

        private static void HideColumns(DataGridView grid, params string[] columnNames)
        {
            foreach (string name in columnNames)
            {
                if (grid.Columns[name] is DataGridViewColumn col)
                    col.Visible = false;
            }
        }

        private void WireEvents()
        {
            btnSearch.Click += (_, __) => LoadAllData();
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    LoadAllData();
                }
            };

            cmbCategoryFilter.SelectedIndexChanged += (_, __) =>
            {
                if (!_isInitializing) LoadMedicines();
            };

            cmbStatusFilter.SelectedIndexChanged += (_, __) =>
            {
                if (!_isInitializing) LoadMedicines();
            };

            btnSyncAlerts.Click += (_, __) => SyncSmartAlerts();
            btnExportCsv.Click += (_, __) => ExportStockReportCsv();

            dgvMedicines.SelectionChanged += DgvMedicines_SelectionChanged;
            dgvBatches.SelectionChanged += DgvBatches_SelectionChanged;
            dgvAlerts.SelectionChanged += DgvAlerts_SelectionChanged;

            btnAddMed.Click += (_, __) => AddMedicine();
            btnUpdateMed.Click += (_, __) => UpdateMedicine();
            btnDeleteMed.Click += (_, __) => DeleteMedicine();
            btnClearMed.Click += (_, __) => ClearMedicineForm();

            btnSaveBatch.Click += (_, __) => SaveBatch();
            btnResolveAlert.Click += (_, __) => ResolveSelectedAlert();
        }

        private void MedicineInventoryForm_Load(object? sender, EventArgs e)
        {
            _isInitializing = true;
            try
            {
                cmbStatusFilter.Items.Clear();
                cmbStatusFilter.Items.AddRange(new object[] { "All", "Active Only", "Inactive Only" });
                cmbStatusFilter.SelectedIndex = 1;

                LoadCategories();
                LoadAllData();
            }
            finally
            {
                _isInitializing = false;
            }
        }

        private int GetSelectedCategoryFilterId()
        {
            if (cmbCategoryFilter.SelectedValue is int id)
                return id;

            if (cmbCategoryFilter.SelectedItem is DataRowView drv &&
                int.TryParse(drv["CategoryID"]?.ToString(), out int parsed))
                return parsed;

            return 0;
        }

        private void LoadCategories()
        {
            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName", conn);
                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                var editorDt = dt.Copy();
                cmbMedCategory.DisplayMember = "CategoryName";
                cmbMedCategory.ValueMember = "CategoryID";
                cmbMedCategory.DataSource = editorDt;

                var filterDt = dt.Clone();
                var allRow = filterDt.NewRow();
                allRow["CategoryID"] = 0;
                allRow["CategoryName"] = "All Categories";
                filterDt.Rows.Add(allRow);
                filterDt.Merge(dt);

                cmbCategoryFilter.DisplayMember = "CategoryName";
                cmbCategoryFilter.ValueMember = "CategoryID";
                cmbCategoryFilter.DataSource = filterDt;
                cmbCategoryFilter.SelectedValue = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load categories: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAllData()
        {
            LoadKpis();
            LoadMedicines();
            LoadBatches();
            LoadAlerts();
        }

        private void LoadKpis()
        {
            const string sql = @"
                SELECT
                    (SELECT COUNT(*) FROM Medicines WHERE IsActive = 1) AS ActiveMeds,
                    (SELECT COUNT(*) FROM StockAlerts WHERE IsResolved = 0 AND AlertType = 'LowStock') AS LowStockAlerts,
                    (SELECT COUNT(*) FROM StockAlerts WHERE IsResolved = 0 AND AlertType IN ('NearExpiry', 'Expired')) AS ExpiryAlerts,
                    (SELECT COUNT(*) FROM MedicineBatches WHERE IsRecalled = 1) AS RecalledBatches;";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                conn.Open();
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    lblTotalMedsVal.Text = r["ActiveMeds"].ToString();
                    lblLowStockVal.Text = r["LowStockAlerts"].ToString();
                    lblNearExpiryVal.Text = r["ExpiryAlerts"].ToString();
                    lblRecalledVal.Text = r["RecalledBatches"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"KPI load error: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMedicines()
        {
            if (_isLoadingMedicines) return;
            _isLoadingMedicines = true;

            string search = $"%{txtSearch.Text.Trim()}%";
            int catFilter = GetSelectedCategoryFilterId();
            string statusFilter = cmbStatusFilter.SelectedItem?.ToString() ?? "Active Only";

            const string sql = @"
                SELECT
                    m.MedicineID,
                    m.CategoryID,
                    c.CategoryName,
                    m.MedicineName,
                    m.GenericName,
                    m.Manufacturer,
                    m.Strength,
                    m.DosageForm,
                    m.Unit,
                    m.ReorderLevel,
                    ISNULL(SUM(CASE WHEN b.IsRecalled = 0 AND b.ExpiryDate >= CAST(GETDATE() AS DATE) THEN b.CurrentQuantity ELSE 0 END), 0) AS UsableStock,
                    m.IsActive
                FROM Medicines m
                INNER JOIN Categories c ON m.CategoryID = c.CategoryID
                LEFT JOIN MedicineBatches b ON m.MedicineID = b.MedicineID
                WHERE (@CatId = 0 OR m.CategoryID = @CatId)
                  AND (
                        @Status = 'All'
                        OR (@Status = 'Active Only' AND m.IsActive = 1)
                        OR (@Status = 'Inactive Only' AND m.IsActive = 0)
                      )
                  AND (
                        @Search = '%%'
                        OR m.MedicineName LIKE @Search
                        OR m.GenericName LIKE @Search
                        OR m.Manufacturer LIKE @Search
                        OR EXISTS (SELECT 1 FROM MedicineBatches bx WHERE bx.MedicineID = m.MedicineID AND bx.BatchNumber LIKE @Search)
                      )
                GROUP BY
                    m.MedicineID, m.CategoryID, c.CategoryName, m.MedicineName, m.GenericName,
                    m.Manufacturer, m.Strength, m.DosageForm, m.Unit, m.ReorderLevel, m.IsActive
                ORDER BY m.MedicineName;";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@CatId", SqlDbType.Int).Value = catFilter;
                cmd.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = statusFilter;
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 160).Value = search;

                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvMedicines.DataSource = dt;
                HideColumns(dgvMedicines, "MedicineID", "CategoryID");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load medicines: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingMedicines = false;
            }
        }

        private void LoadBatches()
        {
            if (_isLoadingBatches) return;
            _isLoadingBatches = true;

            const string sql = @"
                SELECT
                    b.BatchID,
                    b.MedicineID,
                    m.MedicineName,
                    b.BatchNumber,
                    b.ExpiryDate,
                    DATEDIFF(DAY, CAST(GETDATE() AS DATE), b.ExpiryDate) AS DaysToExpiry,
                    b.CurrentQuantity,
                    b.SellingPrice,
                    b.IsRecalled
                FROM MedicineBatches b
                INNER JOIN Medicines m ON b.MedicineID = m.MedicineID
                WHERE (@MedId IS NULL OR b.MedicineID = @MedId)
                ORDER BY b.ExpiryDate ASC;";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MedId", SqlDbType.Int).Value = (object?)_selectedMedicineId ?? DBNull.Value;

                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvBatches.DataSource = dt;
                HideColumns(dgvBatches, "BatchID", "MedicineID");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load batches: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingBatches = false;
            }
        }

        private void LoadAlerts()
        {
            if (_isLoadingAlerts) return;
            _isLoadingAlerts = true;

            const string sql = @"
                SELECT
                    a.AlertID,
                    a.MedicineID,
                    m.MedicineName,
                    a.BatchID,
                    b.BatchNumber,
                    a.AlertType,
                    a.Message,
                    a.CreatedAt,
                    a.IsResolved
                FROM StockAlerts a
                INNER JOIN Medicines m ON a.MedicineID = m.MedicineID
                LEFT JOIN MedicineBatches b ON a.BatchID = b.BatchID
                WHERE a.IsResolved = 0
                ORDER BY a.CreatedAt DESC;";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                using var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);

                dgvAlerts.DataSource = dt;
                HideColumns(dgvAlerts, "AlertID", "MedicineID", "BatchID");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load alerts: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingAlerts = false;
            }
        }

        private void DgvMedicines_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingMedicines || dgvMedicines.CurrentRow == null) return;
            var row = dgvMedicines.CurrentRow;

            if (row.Cells["MedicineID"].Value == null || row.Cells["MedicineID"].Value == DBNull.Value) return;

            _selectedMedicineId = Convert.ToInt32(row.Cells["MedicineID"].Value);
            if (row.Cells["CategoryID"].Value != DBNull.Value)
                cmbMedCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryID"].Value);

            txtMedName.Text = row.Cells["MedicineName"].Value?.ToString() ?? string.Empty;
            txtGeneric.Text = row.Cells["GenericName"].Value?.ToString() ?? string.Empty;
            txtManufacturer.Text = row.Cells["Manufacturer"].Value?.ToString() ?? string.Empty;
            txtStrength.Text = row.Cells["Strength"].Value?.ToString() ?? string.Empty;
            txtDosageForm.Text = row.Cells["DosageForm"].Value?.ToString() ?? string.Empty;
            txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? string.Empty;

            decimal reorder = row.Cells["ReorderLevel"].Value == DBNull.Value
                ? 0m
                : Convert.ToDecimal(row.Cells["ReorderLevel"].Value);
            numReorderLevel.Value = Math.Clamp(reorder, numReorderLevel.Minimum, numReorderLevel.Maximum);

            chkMedActive.Checked = row.Cells["IsActive"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsActive"].Value);
            lblSelectedInfo.Text = $"Selected Medicine: {txtMedName.Text} (ID: {_selectedMedicineId})";

            LoadBatches();
        }

        private void DgvBatches_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingBatches || dgvBatches.CurrentRow == null) return;
            var row = dgvBatches.CurrentRow;

            if (row.Cells["BatchID"].Value == null || row.Cells["BatchID"].Value == DBNull.Value) return;

            _selectedBatchId = Convert.ToInt32(row.Cells["BatchID"].Value);
            txtBatchNumber.Text = row.Cells["BatchNumber"].Value?.ToString() ?? string.Empty;

            if (row.Cells["ExpiryDate"].Value != DBNull.Value)
            {
                DateTime exp = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
                dtpExpiry.Value = exp < dtpExpiry.MinDate ? dtpExpiry.MinDate : (exp > dtpExpiry.MaxDate ? dtpExpiry.MaxDate : exp);
            }

            decimal qty = row.Cells["CurrentQuantity"].Value == DBNull.Value ? 0m : Convert.ToDecimal(row.Cells["CurrentQuantity"].Value);
            decimal price = row.Cells["SellingPrice"].Value == DBNull.Value ? 0m : Convert.ToDecimal(row.Cells["SellingPrice"].Value);

            numBatchQty.Value = Math.Clamp(qty, numBatchQty.Minimum, numBatchQty.Maximum);
            numSellingPrice.Value = Math.Clamp(price, numSellingPrice.Minimum, numSellingPrice.Maximum);
            chkRecalled.Checked = row.Cells["IsRecalled"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["IsRecalled"].Value);
        }

        private void DgvAlerts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingAlerts || dgvAlerts.CurrentRow == null) return;
            var val = dgvAlerts.CurrentRow.Cells["AlertID"].Value;
            _selectedAlertId = (val == null || val == DBNull.Value) ? null : Convert.ToInt32(val);
        }

        private bool ValidateMedicineInputs()
        {
            if (cmbMedCategory.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtMedName.Text) ||
                string.IsNullOrWhiteSpace(txtDosageForm.Text) ||
                string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Category, Medicine Name, Dosage Form, and Unit are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void AddMedicine()
        {
            if (!ValidateMedicineInputs()) return;

            const string sql = @"
                INSERT INTO Medicines (CategoryID, MedicineName, GenericName, Manufacturer, Strength, DosageForm, Unit, ReorderLevel, IsActive)
                VALUES (@CategoryID, @Name, @Generic, @Manufacturer, @Strength, @DosageForm, @Unit, @ReorderLevel, @IsActive);";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                BindMedicineParams(cmd);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Medicine added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Add failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateMedicine()
        {
            if (_selectedMedicineId == null || !ValidateMedicineInputs()) return;

            const string sql = @"
                UPDATE Medicines
                SET CategoryID = @CategoryID,
                    MedicineName = @Name,
                    GenericName = @Generic,
                    Manufacturer = @Manufacturer,
                    Strength = @Strength,
                    DosageForm = @DosageForm,
                    Unit = @Unit,
                    ReorderLevel = @ReorderLevel,
                    IsActive = @IsActive
                WHERE MedicineID = @MedicineID;";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MedicineID", SqlDbType.Int).Value = _selectedMedicineId.Value;
                BindMedicineParams(cmd);
                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Medicine updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteMedicine()
        {
            if (_selectedMedicineId == null) return;

            var confirm = MessageBox.Show(
                "Delete selected medicine? If linked to sales/purchases/recalls, it will be deactivated safely instead.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                using var checkCmd = new SqlCommand(@"
                    SELECT
                        (SELECT COUNT(*) FROM PurchaseDetails pd INNER JOIN MedicineBatches b ON pd.BatchID = b.BatchID WHERE b.MedicineID = @Id) +
                        (SELECT COUNT(*) FROM SaleDetails sd INNER JOIN MedicineBatches b ON sd.BatchID = b.BatchID WHERE b.MedicineID = @Id) +
                        (SELECT COUNT(*) FROM Recalls r INNER JOIN MedicineBatches b ON r.BatchID = b.BatchID WHERE b.MedicineID = @Id) +
                        (SELECT COUNT(*) FROM WastePredictions wp INNER JOIN MedicineBatches b ON wp.BatchID = b.BatchID WHERE b.MedicineID = @Id)", conn);
                checkCmd.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedMedicineId.Value;
                int refsCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (refsCount > 0)
                {
                    using var softCmd = new SqlCommand("UPDATE Medicines SET IsActive = 0 WHERE MedicineID = @Id", conn);
                    softCmd.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedMedicineId.Value;
                    softCmd.ExecuteNonQuery();
                    MessageBox.Show("Medicine has historical records; marked as Inactive (IsActive = 0).", "Safe Deactivate", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    using var tx = conn.BeginTransaction();
                    try
                    {
                        using var delAlerts = new SqlCommand("DELETE FROM StockAlerts WHERE MedicineID = @Id", conn, tx);
                        delAlerts.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedMedicineId.Value;
                        delAlerts.ExecuteNonQuery();

                        using var delBatches = new SqlCommand("DELETE FROM MedicineBatches WHERE MedicineID = @Id", conn, tx);
                        delBatches.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedMedicineId.Value;
                        delBatches.ExecuteNonQuery();

                        using var delMed = new SqlCommand("DELETE FROM Medicines WHERE MedicineID = @Id", conn, tx);
                        delMed.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedMedicineId.Value;
                        delMed.ExecuteNonQuery();

                        tx.Commit();
                        MessageBox.Show("Medicine deleted permanently.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }

                ClearMedicineForm();
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveBatch()
        {
            if (_selectedMedicineId == null)
            {
                MessageBox.Show("Please select a medicine first.", "Select Medicine", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBatchNumber.Text))
            {
                MessageBox.Show("Batch number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            const string sql = @"
                IF EXISTS (SELECT 1 FROM MedicineBatches WHERE MedicineID = @MedicineID AND BatchNumber = @BatchNumber)
                BEGIN
                    UPDATE MedicineBatches
                    SET ExpiryDate = @ExpiryDate,
                        CurrentQuantity = @Quantity,
                        SellingPrice = @SellingPrice
                    WHERE MedicineID = @MedicineID AND BatchNumber = @BatchNumber;
                END
                ELSE
                BEGIN
                    INSERT INTO MedicineBatches (MedicineID, BatchNumber, ExpiryDate, CurrentQuantity, SellingPrice, IsRecalled)
                    VALUES (@MedicineID, @BatchNumber, @ExpiryDate, @Quantity, @SellingPrice, 0);
                END";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MedicineID", SqlDbType.Int).Value = _selectedMedicineId.Value;
                cmd.Parameters.Add("@BatchNumber", SqlDbType.NVarChar, 60).Value = txtBatchNumber.Text.Trim();
                cmd.Parameters.Add("@ExpiryDate", SqlDbType.Date).Value = dtpExpiry.Value.Date;
                cmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = Convert.ToInt32(numBatchQty.Value);
                cmd.Parameters.Add("@SellingPrice", SqlDbType.Decimal).Value = numSellingPrice.Value;

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Batch saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Batch save failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SyncSmartAlerts()
        {
            const string sql = @"
                INSERT INTO StockAlerts (MedicineID, BatchID, AlertType, Message)
                SELECT
                    m.MedicineID,
                    NULL,
                    'LowStock',
                    CONCAT('Low stock for ', m.MedicineName, ' (Usable: ', ISNULL(s.Qty, 0), ', Reorder: ', m.ReorderLevel, ')')
                FROM Medicines m
                OUTER APPLY (
                    SELECT SUM(CurrentQuantity) AS Qty
                    FROM MedicineBatches b
                    WHERE b.MedicineID = m.MedicineID AND b.IsRecalled = 0 AND b.ExpiryDate >= CAST(GETDATE() AS DATE)
                ) s
                WHERE m.IsActive = 1
                  AND ISNULL(s.Qty, 0) <= m.ReorderLevel
                  AND NOT EXISTS (
                      SELECT 1 FROM StockAlerts a
                      WHERE a.MedicineID = m.MedicineID AND a.AlertType = 'LowStock' AND a.IsResolved = 0
                  );

                INSERT INTO StockAlerts (MedicineID, BatchID, AlertType, Message)
                SELECT
                    b.MedicineID,
                    b.BatchID,
                    'Expired',
                    CONCAT('Batch ', b.BatchNumber, ' expired on ', CONVERT(VARCHAR(10), b.ExpiryDate, 120))
                FROM MedicineBatches b
                WHERE b.CurrentQuantity > 0
                  AND b.ExpiryDate < CAST(GETDATE() AS DATE)
                  AND NOT EXISTS (
                      SELECT 1 FROM StockAlerts a
                      WHERE a.BatchID = b.BatchID AND a.AlertType = 'Expired' AND a.IsResolved = 0
                  );

                INSERT INTO StockAlerts (MedicineID, BatchID, AlertType, Message)
                SELECT
                    b.MedicineID,
                    b.BatchID,
                    'NearExpiry',
                    CONCAT('Batch ', b.BatchNumber, ' expires in ', DATEDIFF(DAY, CAST(GETDATE() AS DATE), b.ExpiryDate), ' days')
                FROM MedicineBatches b
                WHERE b.CurrentQuantity > 0
                  AND b.ExpiryDate >= CAST(GETDATE() AS DATE)
                  AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), b.ExpiryDate) <= @NearDays
                  AND NOT EXISTS (
                      SELECT 1 FROM StockAlerts a
                      WHERE a.BatchID = b.BatchID AND a.AlertType = 'NearExpiry' AND a.IsResolved = 0
                  );";

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@NearDays", SqlDbType.Int).Value = NearExpiryDays;
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show($"Smart alerts synced ({rows} new alert record(s)).", "Alerts Synced", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Alert sync failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResolveSelectedAlert()
        {
            if (_selectedAlertId == null) return;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                using var cmd = new SqlCommand("UPDATE StockAlerts SET IsResolved = 1 WHERE AlertID = @Id", conn);
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = _selectedAlertId.Value;
                conn.Open();
                cmd.ExecuteNonQuery();
                _selectedAlertId = null;
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Resolve failed: {ex.Message}", "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportStockReportCsv()
        {
            if (dgvMedicines.DataSource is not DataTable dt || dt.Rows.Count == 0)
            {
                MessageBox.Show("No inventory data to export.", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"StockReport_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            var sb = new StringBuilder();
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append($"\"{dt.Columns[i].ColumnName}\"");
            }
            sb.AppendLine();

            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    string val = row[i]?.ToString()?.Replace("\"", "\"\"") ?? string.Empty;
                    sb.Append($"\"{val}\"");
                }
                sb.AppendLine();
            }

            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Stock report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BindMedicineParams(SqlCommand cmd)
        {
            int catId = cmbMedCategory.SelectedValue is int id
                ? id
                : (cmbMedCategory.SelectedItem is DataRowView drv
                    ? Convert.ToInt32(drv["CategoryID"])
                    : 0);

            cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = catId;
            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = txtMedName.Text.Trim();
            cmd.Parameters.Add("@Generic", SqlDbType.NVarChar, 150).Value =
                string.IsNullOrWhiteSpace(txtGeneric.Text) ? DBNull.Value : txtGeneric.Text.Trim();
            cmd.Parameters.Add("@Manufacturer", SqlDbType.NVarChar, 120).Value =
                string.IsNullOrWhiteSpace(txtManufacturer.Text) ? DBNull.Value : txtManufacturer.Text.Trim();
            cmd.Parameters.Add("@Strength", SqlDbType.NVarChar, 50).Value =
                string.IsNullOrWhiteSpace(txtStrength.Text) ? DBNull.Value : txtStrength.Text.Trim();
            cmd.Parameters.Add("@DosageForm", SqlDbType.NVarChar, 40).Value = txtDosageForm.Text.Trim();
            cmd.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = txtUnit.Text.Trim();
            cmd.Parameters.Add("@ReorderLevel", SqlDbType.Int).Value = Convert.ToInt32(numReorderLevel.Value);
            cmd.Parameters.Add("@IsActive", SqlDbType.Bit).Value = chkMedActive.Checked;
        }

        private void ClearMedicineForm()
        {
            _selectedMedicineId = null;
            _selectedBatchId = null;
            txtMedName.Clear();
            txtGeneric.Clear();
            txtManufacturer.Clear();
            txtStrength.Clear();
            txtDosageForm.Clear();
            txtUnit.Clear();
            numReorderLevel.Value = 0;
            chkMedActive.Checked = true;
            txtBatchNumber.Clear();
            numBatchQty.Value = 0;
            numSellingPrice.Value = 0;
            chkRecalled.Checked = false;
            lblSelectedInfo.Text = "Selected Medicine: None";
        }
    }
}