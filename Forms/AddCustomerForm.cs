
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Forms
{
    public partial class AddCustomerForm : Form
    {
        public int SavedCustomerID { get; private set; }

        public AddCustomerForm()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string fullName = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show(
                    "Please enter customer full name.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtName.Focus();
                return;
            }

            try
            {
                using SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string query = @"
                    INSERT INTO Customers
                    (
                        FullName,
                        Phone,
                        Email,
                        Address,
                        CreatedAt
                    )
                    OUTPUT INSERTED.CustomerID
                    VALUES
                    (
                        @FullName,
                        @Phone,
                        @Email,
                        @Address,
                        SYSDATETIME()
                    )";

                using SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.Add("@FullName", System.Data.SqlDbType.NVarChar, 255)
                    .Value = fullName;

                cmd.Parameters.Add("@Phone", System.Data.SqlDbType.NVarChar, 50)
                    .Value = string.IsNullOrWhiteSpace(phone)
                        ? DBNull.Value : phone;

                cmd.Parameters.Add("@Email", System.Data.SqlDbType.NVarChar, 255)
                    .Value = string.IsNullOrWhiteSpace(email)
                        ? DBNull.Value : email;

                cmd.Parameters.Add("@Address", System.Data.SqlDbType.NVarChar, 500)
                    .Value = string.IsNullOrWhiteSpace(address)
                        ? DBNull.Value : address;

                SavedCustomerID = Convert.ToInt32(cmd.ExecuteScalar());

                MessageBox.Show(
                    "Customer added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save customer.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
