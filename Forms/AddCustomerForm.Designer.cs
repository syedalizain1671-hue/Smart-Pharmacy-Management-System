
namespace SmartPharmacySystem.Forms
{
    partial class AddCustomerForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblHeading = new();
        private Label lblName = new();
        private Label lblPhone = new();
        private Label lblEmail = new();
        private Label lblAddress = new();

        private TextBox txtName = new();
        private TextBox txtPhone = new();
        private TextBox txtEmail = new();
        private TextBox txtAddress = new();

        private Button btnSave = new();
        private Button btnCancel = new();

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Text = "Add New Customer";
            Size = new Size(440, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            lblHeading.Text = "ADD NEW CUSTOMER";
            lblHeading.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lblHeading.ForeColor = Color.DarkBlue;
            lblHeading.Location = new Point(75, 20);
            lblHeading.AutoSize = true;

            lblName.Text = "Full Name *";
            lblName.Location = new Point(35, 85);
            lblName.AutoSize = true;

            txtName.Location = new Point(35, 110);
            txtName.Size = new Size(350, 30);
            txtName.MaxLength = 255;

            lblPhone.Text = "Phone";
            lblPhone.Location = new Point(35, 155);
            lblPhone.AutoSize = true;

            txtPhone.Location = new Point(35, 180);
            txtPhone.Size = new Size(350, 30);
            txtPhone.MaxLength = 50;

            lblEmail.Text = "Email";
            lblEmail.Location = new Point(35, 225);
            lblEmail.AutoSize = true;

            txtEmail.Location = new Point(35, 250);
            txtEmail.Size = new Size(350, 30);
            txtEmail.MaxLength = 255;

            lblAddress.Text = "Address";
            lblAddress.Location = new Point(35, 295);
            lblAddress.AutoSize = true;

            txtAddress.Location = new Point(35, 320);
            txtAddress.Size = new Size(350, 30);
            txtAddress.MaxLength = 500;

            btnSave.Text = "Save Customer";
            btnSave.Location = new Point(35, 380);
            btnSave.Size = new Size(165, 38);
            btnSave.BackColor = Color.LightGreen;
            btnSave.Click += BtnSave_Click;

            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(220, 380);
            btnCancel.Size = new Size(165, 38);
            btnCancel.DialogResult = DialogResult.Cancel;

            Controls.AddRange(new Control[]
            {
                lblHeading,
                lblName, txtName,
                lblPhone, txtPhone,
                lblEmail, txtEmail,
                lblAddress, txtAddress,
                btnSave, btnCancel
            });

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }
    }
}
