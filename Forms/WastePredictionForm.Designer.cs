
namespace SmartPharmacySystem.Forms
{
    partial class WastePredictionForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblHeading = null!;
        private Label lblTotalBatches = null!;
        private Label lblTotalWaste = null!;
        private Label lblEstimatedLoss = null!;

        private Label lblBatchesTitle = null!;
        private Label lblWasteTitle = null!;
        private Label lblLossTitle = null!;

        private DataGridView dgvPredictions = null!;

        private Button btnRefresh = null!;
        private Button btnSave = null!;
        private Button btnHistory = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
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
            btnHistory = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvPredictions)
                .BeginInit();

            SuspendLayout();

            // ==========================================
            // HEADING
            // ==========================================

            lblHeading.Text = "SMART MEDICINE WASTE PREDICTION";
            lblHeading.Font = new Font(
                "Segoe UI", 20, FontStyle.Bold
            );
            lblHeading.ForeColor = Color.FromArgb(25, 55, 85);
            lblHeading.Location = new Point(25, 20);
            lblHeading.Size = new Size(900, 45);

            // ==========================================
            // SUMMARY - TOTAL BATCHES
            // ==========================================

            lblBatchesTitle.Text = "TOTAL BATCHES";
            lblBatchesTitle.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );
            lblBatchesTitle.ForeColor = Color.DimGray;
            lblBatchesTitle.Location = new Point(35, 95);
            lblBatchesTitle.Size = new Size(220, 25);

            lblTotalBatches.Text = "0";
            lblTotalBatches.Font = new Font(
                "Segoe UI", 23, FontStyle.Bold
            );
            lblTotalBatches.ForeColor = Color.FromArgb(35, 115, 170);
            lblTotalBatches.Location = new Point(35, 125);
            lblTotalBatches.Size = new Size(220, 45);

            // ==========================================
            // SUMMARY - EXPECTED WASTAGE
            // ==========================================

            lblWasteTitle.Text = "EXPECTED WASTAGE (UNITS)";
            lblWasteTitle.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );
            lblWasteTitle.ForeColor = Color.DimGray;
            lblWasteTitle.Location = new Point(310, 95);
            lblWasteTitle.Size = new Size(250, 25);

            lblTotalWaste.Text = "0";
            lblTotalWaste.Font = new Font(
                "Segoe UI", 23, FontStyle.Bold
            );
            lblTotalWaste.ForeColor = Color.DarkOrange;
            lblTotalWaste.Location = new Point(310, 125);
            lblTotalWaste.Size = new Size(220, 45);

            // ==========================================
            // SUMMARY - ESTIMATED LOSS
            // ==========================================

            lblLossTitle.Text = "ESTIMATED LOSS (PKR)";
            lblLossTitle.Font = new Font(
                "Segoe UI", 10, FontStyle.Bold
            );
            lblLossTitle.ForeColor = Color.DimGray;
            lblLossTitle.Location = new Point(590, 95);
            lblLossTitle.Size = new Size(250, 25);

            lblEstimatedLoss.Text = "0";
            lblEstimatedLoss.Font = new Font(
                "Segoe UI", 23, FontStyle.Bold
            );
            lblEstimatedLoss.ForeColor = Color.Firebrick;
            lblEstimatedLoss.Location = new Point(590, 125);
            lblEstimatedLoss.Size = new Size(250, 45);

            // ==========================================
            // REFRESH BUTTON
            // ==========================================

            btnRefresh.Text = "Refresh Predictions";
            btnRefresh.Location = new Point(250, 195);
            btnRefresh.Size = new Size(180, 40);
            btnRefresh.BackColor = Color.FromArgb(35, 115, 170);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold
            );
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.Click += btnRefresh_Click;

            // ==========================================
            // SAVE BUTTON
            // ==========================================

            btnSave.Text = "Save Predictions";
            btnSave.Location = new Point(445, 195);
            btnSave.Size = new Size(165, 40);
            btnSave.BackColor = Color.FromArgb(25, 135, 90);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold
            );
            btnSave.Cursor = Cursors.Hand;
            btnSave.Click += btnSave_Click;

            // ==========================================
            // HISTORY BUTTON
            // ==========================================

            btnHistory.Text = "Prediction History";
            btnHistory.Location = new Point(625, 195);
            btnHistory.Size = new Size(180, 40);
            btnHistory.BackColor = Color.FromArgb(115, 75, 160);
            btnHistory.ForeColor = Color.White;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.Font = new Font(
                "Segoe UI", 9, FontStyle.Bold
            );
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.Click += btnHistory_Click;

            // ==========================================
            // DATA GRID VIEW
            // ==========================================

            dgvPredictions.Location = new Point(25, 255);
            dgvPredictions.Size = new Size(920, 390);

            dgvPredictions.ReadOnly = true;
            dgvPredictions.AllowUserToAddRows = false;
            dgvPredictions.AllowUserToDeleteRows = false;
            dgvPredictions.AllowUserToResizeRows = false;

            dgvPredictions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPredictions.MultiSelect = false;

            dgvPredictions.BackgroundColor = Color.White;
            dgvPredictions.BorderStyle = BorderStyle.None;

            dgvPredictions.RowHeadersVisible = false;
            dgvPredictions.AutoGenerateColumns = true;

            dgvPredictions.EnableHeadersVisualStyles = false;

            dgvPredictions.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 55, 85);

            dgvPredictions.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvPredictions.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dgvPredictions.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dgvPredictions.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 245);

            dgvPredictions.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgvPredictions.RowTemplate.Height = 32;
            dgvPredictions.ColumnHeadersHeight = 40;

            // ==========================================
            // FORM SETTINGS
            // ==========================================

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
            Controls.Add(btnHistory);

            Controls.Add(dgvPredictions);

            StartPosition = FormStartPosition.CenterScreen;

            Text = "SAHA Care Pharmacy - Waste Prediction";

            MinimumSize = new Size(1000, 720);

            ((System.ComponentModel.ISupportInitialize)dgvPredictions)
                .EndInit();

            ResumeLayout(false);
        }
    }
}