
namespace SmartPharmacySystem.Forms
{
    partial class WastePredictionForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblHeading;
        private Label lblTotalBatches;
        private Label lblTotalWaste;
        private Label lblEstimatedLoss;
        private Label lblBatchesTitle;
        private Label lblWasteTitle;
        private Label lblLossTitle;
        private DataGridView dgvPredictions;
        private Button btnRefresh;
        private Button btnSave;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblHeading = new Label();
            lblTotalBatches = new Label();
            lblTotalWaste = new Label();
            lblEstimatedLoss = new Label();
            lblBatchesTitle = new Label();
            lblWasteTitle = new Label();
            lblLossTitle = new Label();
            dgvPredictions = new DataGridView();
            btnRefresh = new Button();
            btnSave = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvPredictions).BeginInit();
            SuspendLayout();

            // Heading
            lblHeading.Text = "SMART MEDICINE WASTE PREDICTION";
            lblHeading.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblHeading.ForeColor = Color.FromArgb(25, 55, 85);
            lblHeading.Location = new Point(25, 20);
            lblHeading.Size = new Size(850, 45);

            // Summary cards
            lblBatchesTitle.Text = "TOTAL BATCHES";
            lblBatchesTitle.Location = new Point(35, 95);
            lblBatchesTitle.Size = new Size(220, 25);

            lblTotalBatches.Text = "0";
            lblTotalBatches.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTotalBatches.Location = new Point(35, 125);
            lblTotalBatches.Size = new Size(220, 45);

            lblWasteTitle.Text = "EXPECTED WASTAGE (UNITS)";
            lblWasteTitle.Location = new Point(310, 95);
            lblWasteTitle.Size = new Size(250, 25);

            lblTotalWaste.Text = "0";
            lblTotalWaste.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTotalWaste.Location = new Point(310, 125);
            lblTotalWaste.Size = new Size(220, 45);

            lblLossTitle.Text = "ESTIMATED LOSS (PKR)";
            lblLossTitle.Location = new Point(590, 95);
            lblLossTitle.Size = new Size(250, 25);

            lblEstimatedLoss.Text = "0";
            lblEstimatedLoss.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblEstimatedLoss.ForeColor = Color.Firebrick;
            lblEstimatedLoss.Location = new Point(590, 125);
            lblEstimatedLoss.Size = new Size(250, 45);

            // Refresh button
            btnRefresh.Text = "Refresh Predictions";
            btnRefresh.Location = new Point(600, 195);
            btnRefresh.Size = new Size(170, 38);
            btnRefresh.BackColor = Color.FromArgb(35, 115, 170);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Click += btnRefresh_Click;

            // Save button
            btnSave.Text = "Save Predictions";
            btnSave.Location = new Point(780, 195);
            btnSave.Size = new Size(150, 38);
            btnSave.BackColor = Color.FromArgb(25, 135, 90);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += btnSave_Click;

            // Grid
            dgvPredictions.Location = new Point(25, 250);
            dgvPredictions.Size = new Size(920, 390);
            dgvPredictions.ReadOnly = true;
            dgvPredictions.AllowUserToAddRows = false;
            dgvPredictions.AllowUserToDeleteRows = false;
            dgvPredictions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPredictions.MultiSelect = false;
            dgvPredictions.BackgroundColor = Color.White;
            dgvPredictions.BorderStyle = BorderStyle.None;
            dgvPredictions.RowHeadersVisible = false;

            // Form
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(980, 680);
            Controls.Add(lblHeading);
            Controls.Add(lblBatchesTitle);
            Controls.Add(lblTotalBatches);
            Controls.Add(lblWasteTitle);
            Controls.Add(lblTotalWaste);
            Controls.Add(lblLossTitle);
            Controls.Add(lblEstimatedLoss);
            Controls.Add(btnRefresh);
            Controls.Add(btnSave);
            Controls.Add(dgvPredictions);

            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAHA Care Pharmacy - Waste Prediction";
            MinimumSize = new Size(1000, 720);

            ((System.ComponentModel.ISupportInitialize)dgvPredictions).EndInit();
            ResumeLayout(false);
        }
    }
}