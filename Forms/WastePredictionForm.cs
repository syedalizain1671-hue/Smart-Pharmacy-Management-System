
using SmartPharmacySystem.Services;

namespace SmartPharmacySystem.Forms
{
    public partial class WastePredictionForm : Form
    {
        private readonly WastePredictionService service = new();

        private List<WastePredictionService.PredictionResult>
            predictions = new();

        private bool showingHistory = false;

        public WastePredictionForm()
        {
            InitializeComponent();
            LoadPredictions();
        }

        // ==========================================
        // LOAD CURRENT PREDICTIONS
        // ==========================================

        private void LoadPredictions()
        {
            try
            {
                showingHistory = false;

                predictions = service.GeneratePredictions();

                dgvPredictions.DataSource = null;
                dgvPredictions.DataSource = predictions;

                lblHeading.Text = "SMART MEDICINE WASTE PREDICTION";

                btnSave.Enabled = true;
                btnHistory.Text = "Prediction History";

                UpdateSummary();
                FormatGrid();

                if (predictions.Count == 0)
                {
                    MessageBox.Show(
                        "No eligible medicine batches found.",
                        "SAHA Care Pharmacy",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Prediction loading failed:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // UPDATE SUMMARY
        // ==========================================

        private void UpdateSummary()
        {
            lblTotalBatches.Text = predictions.Count.ToString();

            lblTotalWaste.Text = predictions
                .Sum(x => x.ExpectedWastage)
                .ToString("N2");

            lblEstimatedLoss.Text = predictions
                .Sum(x => x.EstimatedLoss)
                .ToString("N2");
        }

        // ==========================================
        // GRID FORMATTING
        // ==========================================

        private void FormatGrid()
        {
            if (dgvPredictions.Columns.Count == 0)
                return;

            dgvPredictions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgvPredictions.Columns["BatchID"].Visible = false;

            dgvPredictions.Columns["PredictionID"].Visible =
                showingHistory;

            dgvPredictions.Columns["PredictionDate"].Visible =
                showingHistory;

            dgvPredictions.Columns["AvgDailySales"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["ExpectedSales"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["ExpectedWastage"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["EstimatedLoss"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["ExpiryDate"]
                .DefaultCellStyle.Format = "dd-MMM-yyyy";

            dgvPredictions.Columns["PredictionDate"]
                .DefaultCellStyle.Format = "dd-MMM-yyyy hh:mm tt";
        }

        // ==========================================
        // REFRESH CURRENT PREDICTIONS
        // ==========================================

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPredictions();
        }

        // ==========================================
        // SAVE PREDICTIONS
        // ==========================================

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (showingHistory)
                {
                    MessageBox.Show(
                        "Return to current predictions before saving."
                    );

                    return;
                }

                if (predictions.Count == 0)
                {
                    MessageBox.Show(
                        "No predictions available to save."
                    );

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Do you want to save these predictions to the database?",
                    "Confirm Save",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                service.SavePredictions(predictions);

                MessageBox.Show(
                    "Predictions saved successfully!",
                    "SAHA Care Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Saving failed:\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // PREDICTION HISTORY
        // ==========================================

        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (showingHistory)
            {
                LoadPredictions();
                return;
            }

            try
            {
                predictions = service.GetPredictionHistory();

                showingHistory = true;

                dgvPredictions.DataSource = null;
                dgvPredictions.DataSource = predictions;

                lblHeading.Text = "PREVIOUS WASTE PREDICTIONS";

                btnSave.Enabled = false;
                btnHistory.Text = "Current Predictions";

                UpdateSummary();
                FormatGrid();

                if (predictions.Count == 0)
                {
                    MessageBox.Show(
                        "No previous prediction records found.",
                        "Prediction History",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load prediction history:\n" + ex.Message,
                    "History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}