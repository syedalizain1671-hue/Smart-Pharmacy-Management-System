using System.Data;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms;

public partial class SupplierManagementForm : Form
{
    private readonly string _connectionString;
    private int? _selectedSupplierId;
    private bool _suppressSelectionEvent;

    public SupplierManagementForm() : this(DatabaseHelper.ConnectionString)
    {
    }

    public SupplierManagementForm(string connectionString)
    {
        _connectionString = connectionString;
        InitializeComponent();
        WireEvents();
        StartNewSupplier(reloadGrid: true);
    }

    private void WireEvents()
    {
        btnSearch.Click += (_, _) => LoadSuppliers(txtSearch.Text, clearSelection: true);
        txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoadSuppliers(txtSearch.Text, clearSelection: true);
            }
        };

        gridSuppliers.CellClick += (_, e) =>
        {
            if (!_suppressSelectionEvent && e.RowIndex >= 0)
                PopulateFormFromRow(gridSuppliers.Rows[e.RowIndex]);
        };

        btnSave.Click += (_, _) => SaveSupplier();
        btnNew.Click += (_, _) => StartNewSupplier(reloadGrid: false);
    }

    private void LoadSuppliers(string search = "", bool clearSelection = false, int? highlightSupplierId = null)
    {
        const string sql = @"
            SELECT SupplierID, SupplierName, ContactPerson, Phone, Email, Address, IsActive
            FROM dbo.Suppliers
            WHERE @Search = ''
               OR SupplierName LIKE '%' + @Search + '%'
               OR ContactPerson LIKE '%' + @Search + '%'
               OR Phone LIKE '%' + @Search + '%'
            ORDER BY SupplierName;";

        _suppressSelectionEvent = true;
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Search", search.Trim());

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);

            gridSuppliers.DataSource = dt;
            if (gridSuppliers.Columns["SupplierID"] is { } idCol)
                idCol.Visible = false;

            if (clearSelection)
            {
                gridSuppliers.ClearSelection();
                gridSuppliers.CurrentCell = null;
            }
            else if (highlightSupplierId.HasValue)
            {
                gridSuppliers.ClearSelection();
                foreach (DataGridViewRow row in gridSuppliers.Rows)
                {
                    if (row.DataBoundItem is DataRowView drv &&
                        Convert.ToInt32(drv["SupplierID"]) == highlightSupplierId.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }
        }
        finally
        {
            _suppressSelectionEvent = false;
        }
    }

    private void PopulateFormFromRow(DataGridViewRow gridRow)
    {
        if (gridRow.DataBoundItem is not DataRowView row)
            return;

        _selectedSupplierId = Convert.ToInt32(row["SupplierID"]);
        txtName.Text = row["SupplierName"]?.ToString() ?? string.Empty;
        txtContact.Text = row["ContactPerson"]?.ToString() ?? string.Empty;
        txtPhone.Text = row["Phone"]?.ToString() ?? string.Empty;
        txtEmail.Text = row["Email"]?.ToString() ?? string.Empty;
        txtAddress.Text = row["Address"]?.ToString() ?? string.Empty;
        chkActive.Checked = row["IsActive"] != DBNull.Value && Convert.ToBoolean(row["IsActive"]);
    }

    private void SaveSupplier()
    {
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            MessageBox.Show("Supplier Name and Phone No. are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool isInsert = !_selectedSupplierId.HasValue;

        const string insertSql = @"
            INSERT INTO dbo.Suppliers (SupplierName, ContactPerson, Phone, Email, Address, IsActive)
            VALUES (@Name, @Contact, @Phone, @Email, @Address, @IsActive);";

        const string updateSql = @"
            UPDATE dbo.Suppliers
            SET SupplierName = @Name,
                ContactPerson = @Contact,
                Phone = @Phone,
                Email = @Email,
                Address = @Address,
                IsActive = @IsActive
            WHERE SupplierID = @SupplierID;";

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand(isInsert ? insertSql : updateSql, conn);

        if (!isInsert)
            cmd.Parameters.AddWithValue("@SupplierID", _selectedSupplierId!.Value);

        cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
        cmd.Parameters.AddWithValue("@Contact", string.IsNullOrWhiteSpace(txtContact.Text) ? DBNull.Value : txtContact.Text.Trim());
        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
        cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? DBNull.Value : txtEmail.Text.Trim());
        cmd.Parameters.AddWithValue("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? DBNull.Value : txtAddress.Text.Trim());
        cmd.Parameters.AddWithValue("@IsActive", chkActive.Checked);

        conn.Open();
        cmd.ExecuteNonQuery();

        MessageBox.Show(
            isInsert ? "New supplier added successfully." : "Supplier updated successfully.",
            "Success",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        StartNewSupplier(reloadGrid: true);
    }

    private void StartNewSupplier(bool reloadGrid)
    {
        _selectedSupplierId = null;
        txtName.Clear();
        txtContact.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        chkActive.Checked = true;

        if (reloadGrid)
        {
            LoadSuppliers(txtSearch.Text, clearSelection: true);
        }
        else
        {
            _suppressSelectionEvent = true;
            gridSuppliers.ClearSelection();
            gridSuppliers.CurrentCell = null;
            _suppressSelectionEvent = false;
        }

        txtName.Focus();
    }
}