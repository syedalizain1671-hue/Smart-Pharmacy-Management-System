
using SmartPharmacySystem.Services;

namespace SmartPharmacySystem.Forms
{
    public partial class WastePredictionForm : Form
    {
        private readonly WastePredictionService service = new();
        private List<WastePredictionService.PredictionResult> predictions = new();

        public WastePredictionForm()
        {
            InitializeComponent();
            LoadPredictions();
        }

        private void LoadPredictions()
        {
            try
            {
                predictions = service.GeneratePredictions();

                dgvPredictions.DataSource = null;
                dgvPredictions.DataSource = predictions;

                lblTotalBatches.Text = predictions.Count.ToString();

                lblTotalWaste.Text = predictions
                    .Sum(x => x.ExpectedWastage).ToString("N2");

                lblEstimatedLoss.Text = predictions
                    .Sum(x => x.EstimatedLoss).ToString("N2");

                FormatGrid();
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

        private void FormatGrid()
        {
            if (dgvPredictions.Columns.Count == 0)
                return;

            dgvPredictions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.DisplayedCells;

            dgvPredictions.Columns["BatchID"].Visible = false;

            dgvPredictions.Columns["EstimatedLoss"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["AvgDailySales"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["ExpectedSales"]
                .DefaultCellStyle.Format = "N2";

            dgvPredictions.Columns["ExpectedWastage"]
                .DefaultCellStyle.Format = "N2";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPredictions();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (predictions.Count == 0)
                {
                    MessageBox.Show("No predictions available to save.");
                    return;
                }

                service.SavePredictions(predictions);

                MessageBox.Show(
                    "Waste predictions saved successfully!",
                    "SAHA Care Pharmacy",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Saving failed:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}